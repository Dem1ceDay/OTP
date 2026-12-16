using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GsmAccoynting.Repositories.InMemory
{
    public class InMemoryDriverRepository : IDriverRepository
    {
        private readonly List<Driver> _items = new();
        private int _nextId = 1;

        public IReadOnlyList<Driver> GetAll() => _items.ToList();
        public Driver? GetById(int id) => _items.FirstOrDefault(d => d.Id == id);

        public void Add(Driver entity)
        {
            var created = Driver.Create(_nextId++, entity.FullName, entity.LicenseNumber, entity.HireDate);
            _items.Add(created);
        }

        public void Update(Driver entity)
        {
            var existing = GetById(entity.Id) ?? throw new InvalidOperationException("Водитель не найден.");
            existing.Update(entity.FullName, entity.LicenseNumber, entity.HireDate);
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing is not null) _items.Remove(existing);
        }
    }
}