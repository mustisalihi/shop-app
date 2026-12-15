using Business.Abstract;
using Data.Abstract;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class OrderManager : IOrderService
    {
        private readonly IUnitOfWork unitOfWork;
        public OrderManager(IUnitOfWork _unitOfWork)
        {
            unitOfWork = _unitOfWork;
        }
        public void Create(Order order)
        {
            unitOfWork.Orders.Create(order);
            unitOfWork.Save();
        }
        public List<Order> GetOrders(string userId)
        {
            return unitOfWork.Orders.GetOrdersByUserId(userId);
        }
        public void UpdateOrderState(int orderId, EnumOrderState orderState)
        {
            var order = unitOfWork.Orders.GetById(orderId);
            if (order != null)
            {
                order.OrderState = orderState;
                unitOfWork.Orders.Update(order);
                unitOfWork.Save();
            }
        }
    }
}
