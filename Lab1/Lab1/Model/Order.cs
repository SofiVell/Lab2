using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Order
    {
        public string OrderId;
        public DateTime OrderDate;
        public List<Test> Tests = new List<Test>();
        private decimal TotalPrice;
        private Patient Patient;
        private OrderStatus Status;
        public Order(string orderId, DateTime orderDate, List<Test> tests, Patient patient)
        {
            OrderId = orderId ?? throw new ArgumentNullException(nameof(orderId));
            OrderDate = orderDate;
            Tests = tests ?? new List<Test>();
            TotalPrice = CalculateTotalPrice();
            Patient = patient ?? throw new ArgumentNullException(nameof(patient));
            Status = OrderStatus.Pending;
        }
        public Order (string orderId, Patient patient) : this(orderId, DateTime.Now, new List<Test>(), patient) { }
        public string GetOrderDate() 
        {
            return OrderDate.ToString("dd/MM/yyyy");
        }   
        private void SetOrderDate(DateTime date)
        {
            if (date <= DateTime.Now)
            {
                OrderDate = date;
            }
        }
        public void AddTest(Test test)
        {
            if (test != null)
            {
                Tests.Add(test);
                TotalPrice = CalculateTotalPrice();
            }
        }
        private void RemoveTest(Test test)
        {
            if (test != null && Tests.Contains(test))
            {
                Tests.Remove(test);
                TotalPrice = CalculateTotalPrice();
            }
        }
        public List<Test> GetTests()
        {
            return Tests;
        }
        private decimal CalculateTotalPrice()
        {
            return Tests.Sum(test => test.TestPrice);
        }
        public decimal GetTotalPrice()
        {
            return TotalPrice;
        }
        public Patient GetPatient()
        {
            return Patient;
        }
        private void SetPatient(Patient patient)
        {
            if (patient != null)
            {
                Patient = patient;
            }
        }
        public OrderStatus GetStatus() 
        {
            return Status;
        }
        private void UpdateStatus(OrderStatus status)
        {
            Status = status;
        }
    }
    public enum OrderStatus
    {
        Pending,
        InProgress,
        Completed,
        Cancelled
    }
}
