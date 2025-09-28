using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1.Model
{
    internal class Patient
    {
        public string PatientId;
        public string PatientName;
        public string PatientSurname;
        private DateTime DateofBirth;
        private string PatientAddress;
        private string PatientPhone;
        private PatientSex PatientSex;
        private PatientBloodType PatientBloodType;
        private string PatientInsuranceNumber;
        private string PatientPassport;
        private List<string> Allergies;
        private List<Order> Orders;
        public Patient(string patientId, string patientName, string patientSurname, DateTime dateofBirth, string patientAddress, string patientPhone, PatientSex patientSex, PatientBloodType patientBloodType, string patientInsuranceNumber, string patientPassport, List<string> allergies)
        {
            PatientId = patientId ?? throw new ArgumentNullException(nameof(patientId));
            PatientName = patientName ?? throw new ArgumentNullException(nameof(patientName));
            PatientSurname = patientSurname ?? throw new ArgumentNullException(nameof(patientSurname));
            DateofBirth = dateofBirth;
            PatientAddress = patientAddress ?? throw new ArgumentNullException(nameof(patientAddress));
            PatientPhone = patientPhone ?? throw new ArgumentNullException(nameof(patientPhone));
            PatientSex = patientSex;
            PatientBloodType = patientBloodType;
            PatientInsuranceNumber = patientInsuranceNumber ?? throw new ArgumentNullException(nameof(patientInsuranceNumber));
            PatientPassport = patientPassport ?? throw new ArgumentNullException(nameof(patientPassport));
            Allergies = allergies ?? new List<string>();
            Orders = new List<Order>();
        }
        private int Age()
        {
            int age = DateTime.Now.Year - DateofBirth.Year;
            if (DateTime.Now.DayOfYear < DateofBirth.DayOfYear)
                age--;
            return age;
        }
        public void GetName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                PatientName = name;
            }
        }
        public void SetName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                PatientName = name;
            }
        }
        public void GetSurname(string surname)
        {
            if (!string.IsNullOrWhiteSpace(surname))
            {
                PatientSurname = surname;
            }
        }
        public void SetSurname(string surname)
        {
            if (!string.IsNullOrWhiteSpace(surname))
            {
                PatientSurname = surname;
            }
        }
        public void GetAddress(string address)
        {
            if (!string.IsNullOrWhiteSpace(address))
            {
                PatientAddress = address;
            }
        }
        private void SetAddress(string city, string street, string streetType, string homeNumber, string flatNumber)
        {
            string address = $"{city}, {street} {streetType}, {homeNumber}";
            if (!string.IsNullOrWhiteSpace(flatNumber))
            {
                address += $", кв. {flatNumber}";
            }
            if (!string.IsNullOrWhiteSpace(address))
            {
                PatientAddress = address;
            }
        }
        public void GetPhone(string phone)
        {
            if (!string.IsNullOrWhiteSpace(phone))
            {
                PatientPhone = phone;
            }
        }
        private void SetPhone(string phone)
        {
            if (!string.IsNullOrWhiteSpace(phone))
            {
                PatientPhone = phone;
            }
        }
        private void SetBloodType(PatientBloodType bloodType)
        {
            PatientBloodType = bloodType;
        }
        public PatientBloodType GetBloodType()
        {
            return PatientBloodType;
        }
        public void GetInsuranceNumber(string insuranceNumber)
        {
            if (!string.IsNullOrWhiteSpace(insuranceNumber))
            {
                PatientInsuranceNumber = insuranceNumber;
            }
        }
        private void SetInsuranceNumber(string insuranceNumber)
        {
            if (!string.IsNullOrWhiteSpace(insuranceNumber))
            {
                PatientInsuranceNumber = insuranceNumber;
            }
        }
        public void GetPassport(string passport)
        {
            if (!string.IsNullOrWhiteSpace(passport))
            {
                PatientPassport = passport;
            }
        }
        private void SetPassport(string passport)
        {
            if (!string.IsNullOrWhiteSpace(passport))
            {
                PatientPassport = passport;
            }
        }
        private void AddAllergy(string allergy)
        {
            if (!string.IsNullOrWhiteSpace(allergy) && !Allergies.Contains(allergy))
            {
                Allergies.Add(allergy);
            }
        }
        private void RemoveAllergy(string allergy)
        {
            if (Allergies.Contains(allergy))
            {
                Allergies.Remove(allergy);
            }
        }
        public List<string> GetAllergies()
        {
            return new List<string>(Allergies);
        }
        private void AddOrder(Order order)
        {
            if (order != null && !Orders.Contains(order))
            {
                Orders.Add(order);
            }
        }
        private void RemoveOrder(Order order)
        {
            if (Orders.Contains(order))
            {
                Orders.Remove(order);
            }
        }
        public List<Order> GetOrders()
        {
            return new List<Order>(Orders);
        }
    }
    public enum PatientBloodType
    {
        First,
        Second,
        Third,
        Fourth
    }
    public enum PatientSex
    {
        Woman,
        Man
    }
}
