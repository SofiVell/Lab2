using Lab1.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Service
{
    internal class OrderService
    {
        private List<Order> orders = new List<Order>();

        public Order CreateOrder(string orderId, Patient patient)
        {
            var order = new Order(orderId, patient);
            orders.Add(order);
            return order;
        }

        public void AddTestToOrder(Order order, Test test)
        {
            order.AddTest(test);
        }

        public decimal CalculateTotal(Order order)
        {
            decimal total = 0;
            foreach (var test in order.Tests)
            {
                total += test.TestPrice;
            }
            return total;
        }

        public List<Order> GetAllOrders()
        {
            return orders;
        }
    }
}
