using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Test
    {
        public string TestId;
        public string TestName;
        public string TestDescription;
        public decimal TestPrice;
        public TimeSpan TestDuration;
        public string TestLiquid;
        private int AmountLiquid;
        private Equipment Equipment;
        public Test(string testId, string testName, string testDescription, decimal testPrice, TimeSpan testDuration, string testLiquid, int amountLiquid, Equipment equipment)
        {
            TestId = testId ?? throw new ArgumentNullException(nameof(testId));
            TestName = testName ?? throw new ArgumentNullException(nameof(testName));
            TestDescription = testDescription ?? throw new ArgumentNullException(nameof(testDescription));
            TestPrice = testPrice;
            TestDuration = testDuration;
            TestLiquid = testLiquid ?? throw new ArgumentNullException(nameof(testLiquid));
            AmountLiquid = amountLiquid;
            Equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        }
        public void GetTestName()
        {
            Console.WriteLine($"Назва тесту: {TestName}");
        }
        private void SetTestName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name) && name.Length <= 100)
            {
                TestName = name;
            }
        }
        public void GetTestDescription()
        {
            Console.WriteLine($"Опис тесту {TestName}: {TestDescription}");
        }
        private void SetTestDescription(string description)
        {
            if (!string.IsNullOrWhiteSpace(description) && description.Length <= 500)
            {
                TestDescription = description;
            }
        }
        public void GetTestPrice()
        {
            Console.WriteLine($"Ціна тесту {TestName}: {TestPrice} грн.");
        }
        private void SetTestPrice(decimal price)
        {
            if (price >= 0)
            {
                TestPrice = price;
            }
        }
        public void GetTestDuration()
        {
            Console.WriteLine($"Тривалість тесту {TestName}: {TestDuration.TotalMinutes} хв.");
        }
        private void SetTestDuration(TimeSpan duration)
        {
            if (duration.TotalMinutes > 0 && duration.TotalHours < 24)
            {
                TestDuration = duration;
            }
        }
        public string GetTestLiquid() => TestLiquid;
        private void SetTestLiquid(string liquid)
        {
            if (!string.IsNullOrWhiteSpace(liquid) && liquid.Length <= 50)
                TestLiquid = liquid;
        }
        public int GetAmountLiquid()
        {
            return AmountLiquid;
        }
        private void SetAmountLiquid(int amount)
        {
            if (amount >= 0 && amount <= 500)
            {
                AmountLiquid = amount;
            }
        }
        public Equipment GetEquipment()
        {
            return Equipment;
        }
        private void SetEquipment(Equipment equipment)
        {
            Equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
        }
    }
}
