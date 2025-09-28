using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Result
    {
        public string ResultId;
        private Test Test;     
        private Order Order;      
        public decimal Value;     
        public string Unit;       
        public string Status;     
        public DateTime Date;
        public Result(string resultId, Test test, Order order, decimal value, string unit, string status, DateTime date)
        {
            ResultId = resultId ?? throw new ArgumentNullException(nameof(resultId));
            Test = test ?? throw new ArgumentNullException(nameof(test));
            Order = order ?? throw new ArgumentNullException(nameof(order));
            Value = value;
            Unit = unit ?? throw new ArgumentNullException(nameof(unit));
            Status = status ?? throw new ArgumentNullException(nameof(status));
            Date = date;
        }
        public void GetResultInfo()
        {
            Console.WriteLine($"Результат тесту {Test.TestName} для замовлення {Order.OrderId}: {Value} {Unit}, Статус: {Status}, Дата: {Date.ToShortDateString()}");
        }
        public Test GetTest() => Test;
        private void SetTest(Test test)
        {
            if (test != null)
            {
                Test = test;
            }
        }
        public Order GetOrder() => Order;
        private void SetOrder(Order order)
        {
            if (order != null)
            {
                Order = order;
            }
        }
        public decimal GetValue() => Value;
        private void SetValue(decimal value)
        {
            if (value >= 0)
            {
                Value = value;
            }
        }
        private void UpdateValue(decimal value)
        {
            if (value >= 0)
            {
                Value = value;
            }
        }
        public string GetUnit() => Unit;
        private void SetUnit(string unit)
        {
            if (!string.IsNullOrWhiteSpace(unit) && unit.Length <= 20)
            {
                Unit = unit;
            }
        }
        private void UpdateUnit(string unit)
        {
            if (!string.IsNullOrWhiteSpace(unit) && unit.Length <= 20)
            {
                Unit = unit;
            }
        }
        public string GetStatus() => Status;
        private void SetStatus(string status)
        {
            if (!string.IsNullOrWhiteSpace(status) && status.Length <= 50)
            {
                Status = status;
            }
        }
        private void UpdateStatus(string status)
        {
            if (!string.IsNullOrWhiteSpace(status) && status.Length <= 50)
            {
                Status = status;
            }
        }
        public DateTime GetDate() => Date;
        private void SetDate(DateTime date)
        {
            if (date <= DateTime.Now)
            {
                Date = date;
            }
        }
        private void UpdateDate(DateTime date)
        {
             if (date <= DateTime.Now)
             {
               Date = date;
             }
        }
    }
}
