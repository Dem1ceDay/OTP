using GsmAccoynting.Entities;
using GsmAccoynting.Entities.Enums;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GsmAccoynting.Repositories.InMemory
{
    public class InMemoryRouteRepository : IRouteRepository
    {
        private readonly List<Route> _items = new();
        private int _nextId = 1;

        public IReadOnlyList<Route> GetAll() => _items.ToList();
        public Route? GetById(int id) => _items.FirstOrDefault(r => r.Id == id);

        public void Add(Route entity)
        {
            var created = Route.Create(_nextId++, entity.Name, entity.DistanceKm, entity.RouteType);
            _items.Add(created);
        }

        public void Update(Route entity)
        {
            var existing = GetById(entity.Id) ?? throw new InvalidOperationException("Маршрут не найден.");
            existing.Update(entity.Name, entity.DistanceKm, entity.RouteType);
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing is not null) _items.Remove(existing);
        }
    }
}
