using Ecom.Models.DTOs;

namespace Ecom.Services.Implementations
{
    public class OrderService : IOrderService
    {
        //DI
        private readonly IOrderRepository _orderRepository;
        private readonly ICartRepository _cartRepository;
        public readonly IStockRepository _stockRepository;
        private readonly ApplicationDbContext _context;
        //ApplicationDbContext context là scoped 
        public OrderService(IOrderRepository orderRepository,
            ICartRepository cartRepository,
            IStockRepository stockRepository,
            ApplicationDbContext context)
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _stockRepository = stockRepository;
            _context = context;
        }

        public async Task<OrderDTO?> GetOrderById(int id)
        {
            var order = await _orderRepository.GetOrderById(id);
            if (order == null || order.IsDeleted)
            {
                return null;
            }
            return new OrderDTO
            {
                Id = order.Id,
                ReceiverName = order.Name,
                ShippingAddress = order.Address,
                MobileNumber = order.MobileNumber,
                PaymentMethod = order.PaymentMethod,
                OrderDate = order.CreateDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.Status,

                OrderDetails = order.OrderDetails.Select(
                    x => new OrderDetailDTO
                    {
                        ProductId = x.ProductId,
                        ProductName = x.Product.Name,
                        Image = x.Product.Image,
                        UnitPrice = x.UnitPrice,
                        Quantity = x.Quantity,
                    }
                    ).ToList()
            };
        }

        public async Task<List<OrderDTO>> GetUserOrders(string userId)
        {
            var orders = await _orderRepository.GetOrderByUserId(userId);
            return orders.Select(
            order => new OrderDTO
            {
                Id = order.Id,
                ReceiverName = order.Name,
                ShippingAddress = order.Address,
                MobileNumber = order.MobileNumber,

                PaymentMethod = order.PaymentMethod,
                OrderDate = order.CreateDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.Status,

                //Data type: List<OrderDetailDTO> 
                OrderDetails = order.OrderDetails.Select(x =>
                    new OrderDetailDTO
                    {
                        ProductId = x.ProductId,
                        ProductName = x.Product.Name,
                        Image = x.Product.Image,
                        UnitPrice = x.UnitPrice,
                        Quantity = x.Quantity
                    }).ToList()
            }
            ).ToList();
                
        }

        public async Task<List<OrderDTO>> GetAllOrders()
        {
        var orders = await _orderRepository.GetAllOrders();
        return orders.Select(
        order => new OrderDTO
        {
              Id = order.Id,
              ReceiverName = order.Name,
              ShippingAddress = order.Address,
              MobileNumber = order.MobileNumber,

              PaymentMethod = order.PaymentMethod,
              OrderDate = order.CreateDate,
              TotalAmount = order.TotalAmount,
              OrderStatus = order.Status,

              OrderDetails = order.OrderDetails.Select(x =>
              new OrderDetailDTO
               {
                  ProductId = x.ProductId,
                  ProductName = x.Product.Name,
                  Image = x.Product.Image,
                  UnitPrice = x.UnitPrice,
                  Quantity = x.Quantity
              }).ToList()
        }).ToList();
        }

        //Đưa Cart => Order, sửa lại đảm bảo transaction
        public async Task<int> CreateOrder(string userId, CreateOrderDTO DTO)
        {
            if (string.IsNullOrWhiteSpace(userId)) throw new ArgumentException("Invalid user id");
            if (string.IsNullOrWhiteSpace(DTO.ReceiverName)) throw new ArgumentException("Name is required.");
            if (string.IsNullOrWhiteSpace(DTO.MobileNumber)) throw new ArgumentException("Mobile number is required.");
            if (string.IsNullOrWhiteSpace(DTO.ShippingAddress)) throw new ArgumentException("Shipping address is required.");
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var cart = await _cartRepository.GetCartByUserId(userId);
                if (cart == null || !cart.CartDetails.Any())
                {
                    throw new Exception("Cart is Empty");
                }
            if (!Enum.IsDefined(typeof(PaymentMethods), DTO.PaymentMethodId))
            {
                throw new Exception("Invalid payment method");
            }

            var orderDetails = new List<OrderDetails>();
            foreach (var product in cart.CartDetails)
            {
                if (product.Quantity <= 0) throw new Exception("Invalid quantity");
                //Lấy giá được lưu trong csdl trong trường hợp có thay đổi 
                var currentPrice = product.Product.Price;
                    if (currentPrice <= 0) throw new Exception("Invalid price");
                    //Giảm stock trong Stock trong quá trình mua 
                    var stockUpdated = await _stockRepository.DecreaseStock(
                        product.ProductId,
                        product.Quantity
                        );
                    if (!stockUpdated) throw new Exception($"Not enough stock for {product.Product.Name}");
                    orderDetails.Add(new OrderDetails
                    {
                        ProductId = product.ProductId,
                        Quantity = product.Quantity,
                        UnitPrice = currentPrice
                   
                    });
                }
            

            var Order = new Order
            {
                UserId = userId,
                Name = DTO.ReceiverName.Trim(),
                MobileNumber = DTO.MobileNumber.Trim(),
                Address = DTO.ShippingAddress.Trim(),
                Status = OrderStatus.Pending,
                IsPaid = DTO.IsPaid,
                PaymentMethod = DTO.PaymentMethodId,
                OrderDetails = orderDetails,
                CreateDate = DateTime.UtcNow,

                TotalAmount = orderDetails
                .Sum(x => x.UnitPrice * x.Quantity)
            };
            await _orderRepository.AddOrder(Order);
            await _cartRepository.ClearCart(userId);
            await transaction.CommitAsync();
            return Order.Id;
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                throw new Exception(e.Message);
            }
        }
        public async Task UpdateOrderStatus(OrderStatusUpdateDTO DTO)
        {
            if (!Enum.IsDefined(typeof(OrderStatus), DTO.OrderStatus))
            {
                throw new Exception("Invalid order Status");
            }
            var order = await _orderRepository.GetOrderById(DTO.OrderId);
            if (order == null) throw new Exception("Order not found");
            if (order.Status == OrderStatus.Cancelled ||
                order.Status == OrderStatus.Delivered)
            {
                throw new Exception("Cannot update this order");
            }
            await _orderRepository.UpdateOrderStatus(
                DTO.OrderId,
                DTO.OrderStatus
                );
        }
        public async Task CancelOrder(int orderId, string userId)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
            var order = await _orderRepository.GetOrderById(orderId);
            if (order == null) throw new Exception("Order not found");
            if (order.UserId != userId)
                throw new Exception("Invalid UserId");
            if (order.Status != OrderStatus.Pending)
                throw new Exception( "This order cannot be cancelled.");

            //Tăng lại số lượng khi hủy
            foreach (var product in order.OrderDetails)
                {
                    await _stockRepository.IncreaseStock
                        (
                        product.ProductId,
                        product.Quantity //qty của OrderDetails
                        );
                }
                await _orderRepository.UpdateOrderStatus(
                    orderId, OrderStatus.Cancelled);
                await transaction.CommitAsync();
            }
            catch (Exception e)
            {
                await transaction.RollbackAsync();
                throw new Exception(e.Message);
            }

        }
        //kiẻm tra đồng thời order có tồn tại hay không + đúng người dùng
        public async Task<OrderDTO?> GetUserOrderById(int id, string userId)
        {
            var order = await _orderRepository.GetOrderById(id, userId);
            if (order == null) return null;
            return new OrderDTO
            {
                Id = order.Id,
                ReceiverName = order.Name,
                ShippingAddress = order.Address,
                MobileNumber = order.MobileNumber,
                PaymentMethod = order.PaymentMethod,
                OrderDate = order.CreateDate,
                TotalAmount = order.TotalAmount,
                OrderStatus = order.Status,

                OrderDetails = order.OrderDetails.Select
                (x => new OrderDetailDTO
                {
                    ProductId = x.ProductId,
                    ProductName = x.Product.Name,
                    Image = x.Product.Image,
                    UnitPrice = x.UnitPrice,
                    Quantity = x.Quantity
                }).ToList()
            };
        }

        public async Task DeleteOrder(int orderId)
        {
            if (await _orderRepository.GetOrderById(orderId) == null)
            {
                throw new Exception("Order not found");
            }
            await _orderRepository.DeleteOrder(orderId);
        }

    }
}
