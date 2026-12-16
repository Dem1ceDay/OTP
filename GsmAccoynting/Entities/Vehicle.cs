using GsmAccoynting.Entities.Enums;
using System;

namespace GsmAccoynting.Entities
{
    public class Vehicle
    {
        public int Id { get; private set; }
        public string PlateNumber { get; private set; } = string.Empty;
        public string Model { get; private set; } = string.Empty;
        public FuelType FuelType { get; private set; }

        private Vehicle() { }

        public static Vehicle Create(int id, string plateNumber, string model, FuelType fuelType)
        {
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Госномер не может быть пустым.", nameof(plateNumber));
            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Модель не может быть пустой.", nameof(model));

            return new Vehicle
            {
                Id = id,
                PlateNumber = plateNumber.Trim(),
                Model = model.Trim(),
                FuelType = fuelType
            };
        }

        public void Update(string plateNumber, string model, FuelType fuelType)
        {
            if (string.IsNullOrWhiteSpace(plateNumber))
                throw new ArgumentException("Госномер не может быть пустым.", nameof(plateNumber));
            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Модель не может быть пустой.", nameof(model));

            PlateNumber = plateNumber.Trim();
            Model = model.Trim();
            FuelType = fuelType;
        }
    }
}