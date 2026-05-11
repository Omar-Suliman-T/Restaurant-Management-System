using My_Resturant.DTOs.Order;
using My_Resturant.Entities;

namespace My_Resturant.Interfaces
{
    public interface IOrderServices
    {
        Task<GetOrderDTOs> GetOrderDetiales(int orderId);
        Task<GetOrderDTOs> GetLastOrderDetiales();
        Task<List<GetOrderDTOs>> GetAllOrders();
        Task CreateOrder(CreateOrderDTOs createOrderDTOs);
        Task UpdateOrder(int orderId, UpdateOrderDTOs updateOrderDTOs);
        Task CancelOrder(int orderId);
    }
}
