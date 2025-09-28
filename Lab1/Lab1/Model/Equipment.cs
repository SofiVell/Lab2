using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Equipment
    {
        public string EquipmentId;
        public string EquipmentName;
        public string EquipmentDescription;
        public decimal EquipmentPrice;
        public DateTime PurchaseDate;
        private List<Test> Tests = new List<Test>();

        public Equipment ( string equipmentId, string equipmentName, string equipmentDescription, decimal equipmentPrice, DateTime purchaseDate )
        {
            EquipmentId = equipmentId ?? throw new ArgumentNullException ( nameof ( equipmentId ) );
            EquipmentName = equipmentName ?? throw new ArgumentNullException ( nameof ( equipmentName ) );
            EquipmentDescription = equipmentDescription ?? throw new ArgumentNullException ( nameof ( equipmentDescription ) );
            EquipmentPrice = equipmentPrice;
            PurchaseDate = purchaseDate;
        }
        private int EquipmentAge()
        {
            int age = DateTime.Now.Year - PurchaseDate.Year;
            if (DateTime.Now.DayOfYear < PurchaseDate.DayOfYear)
                age--;
            return age;
        }
        public void GetEquipmentName()
        {
            Console.WriteLine($"Назва обладнання: {EquipmentName}");
        }
        private void SetEquipmentName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name) && name.Length <= 100)
            {
                EquipmentName = name;
            }
        }
        public void GetEquipmentDescription()
        {
            Console.WriteLine($"Опис обладнання {EquipmentName}: {EquipmentDescription}");
        }
        private void SetEquipmentDescription(string description)
        {
            if (!string.IsNullOrWhiteSpace(description) && description.Length <= 500)
            {
                EquipmentDescription = description;
            }
        }
        public void GetEquipmentPrice()
        {
            Console.WriteLine($"Ціна обладнання {EquipmentName}: {EquipmentPrice} грн.");
        }
        private void SetEquipmentPrice(decimal price)
        {
            if (price >= 0)
            {
                EquipmentPrice = price;
            }
        }
        public void GetPurchaseDate()
        {
            Console.WriteLine($"Дата придбання обладнання {EquipmentName}: {PurchaseDate.ToShortDateString()}");
        }
        private void SetPurchaseDate(DateTime date)
        {
            if (date <= DateTime.Now)
            {
                PurchaseDate = date;
            }
        }
        public void GetEquipmentAge()
        {
            Console.WriteLine($"Вік обладнання {EquipmentName}: {EquipmentAge()} років");
        }
        private void AddTest(Test test)
        {
            if (test != null && !Tests.Contains(test))
            {
                Tests.Add(test);
            }
        }
        private void RemoveTest(Test test)
        {
            if (test != null && Tests.Contains(test))
            {
                Tests.Remove(test);
            }
        }
        public void ListTests()
        {
            Console.WriteLine($"Тести, що використовують обладнання {EquipmentName}:");
            foreach (var test in Tests)
            {
                Console.WriteLine($"- {test.TestName}");
            }
        }
    }
}

