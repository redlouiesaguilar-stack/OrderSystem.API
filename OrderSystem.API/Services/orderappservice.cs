using System.Collections.Generic;
using OrderSystem.API.Models;

namespace OrderSystem.API.Services
{
    public class orderappservice
    {
        private readonly orderdataservice _dataService;

        public orderappservice(orderdataservice dataService)
        {
            _dataService = dataService;
        }

        public void Add(Order order)
        {
            if (string.IsNullOrWhiteSpace(order.Status))
            {
                order.Status = "Pending";
            }
            _dataService.Add(order);
        }

        public List<Order> GetAll()
        {
            return _dataService.GetAll();
        }

        public bool UpdateStatus(int id, string newStatus)
        {
            return _dataService.UpdateStatus(id, newStatus);
        }

        public bool Delete(int id)
        {
            return _dataService.Delete(id);
        }
    }
}