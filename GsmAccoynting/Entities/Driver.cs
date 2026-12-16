using System;

namespace GsmAccoynting.Entities
{
    public class Driver
    {
        public int Id { get; private set; }
        public string FullName { get; private set; } = string.Empty;
        public string LicenseNumber { get; private set; } = string.Empty;
        public DateTime HireDate { get; private set; }

        private Driver() { }

        public static Driver Create(int id, string fullName, string licenseNumber, DateTime hireDate)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО не может быть пустым.", nameof(fullName));
            if (string.IsNullOrWhiteSpace(licenseNumber))
                throw new ArgumentException("Номер удостоверения не может быть пустым.", nameof(licenseNumber));
            if (hireDate > DateTime.Today)
                throw new ArgumentException("Дата приёма не может быть в будущем.", nameof(hireDate));

            return new Driver
            {
                Id = id,
                FullName = fullName.Trim(),
                LicenseNumber = licenseNumber.Trim(),
                HireDate = hireDate
            };
        }

        public void Update(string fullName, string licenseNumber, DateTime hireDate)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО не может быть пустым.", nameof(fullName));
            if (string.IsNullOrWhiteSpace(licenseNumber))
                throw new ArgumentException("Номер удостоверения не может быть пустым.", nameof(licenseNumber));

            FullName = fullName.Trim();
            LicenseNumber = licenseNumber.Trim();
            HireDate = hireDate;
        }
    }
}