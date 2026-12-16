using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace GsmAccoynting.Repositories.InMemory
{
    public class InMemoryTripCrewRepository : ITripCrewRepository
    {
        private readonly List<TripCrew> _items = new();
        private int _nextId = 1;

        public IReadOnlyList<TripCrew> GetByTripId(int tripId) => _items.Where(c => c.TripId == tripId).ToList();

        public void Add(TripCrew crew)
        {
            var created = TripCrew.Create(_nextId++, crew.TripId, crew.DriverId, crew.IsPrimary);
            _items.Add(created);
        }

        public void Delete(int id)
        {
            var existing = _items.FirstOrDefault(c => c.Id == id);
            if (existing is not null) _items.Remove(existing);
        }
    }
}
