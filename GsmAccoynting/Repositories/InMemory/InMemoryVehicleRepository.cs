using GsmAccoynting.Entities;
using GsmAccoynting.Entities.Enums;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GsmAccoynting.Repositories.InMemory
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly List<Vehicle> _items = new();
        private int _nextId = 1;

        public IReadOnlyList<Vehicle> GetAll() => _items.ToList();
        public Vehicle? GetById(int id) => _items.FirstOrDefault(v => v.Id == id);

        public void Add(Vehicle entity)
        {
            var created = Vehicle.Create(_nextId++, entity.PlateNumber, entity.Model, entity.FuelType);
            _items.Add(created);
        }

        public void Update(Vehicle entity)
        {
            var existing = GetById(entity.Id) ?? throw new InvalidOperationException("Автомобиль не найден.");
            existing.Update(entity.PlateNumber, entity.Model, entity.FuelType);
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing is not null) _items.Remove(existing);
        }
    }
}