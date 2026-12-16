using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace GsmAccoynting.Repositories.InMemory
{
    public class InMemoryTripRepository : ITripRepository
    {
        private readonly List<Trip> _items = new();
        private int _nextId = 1;

        public IReadOnlyList<Trip> GetAll() => _items.ToList();
        public Trip? GetById(int id) => _items.FirstOrDefault(t => t.Id == id);

        public void Add(Trip trip)
        {
            var created = Trip.Create(_nextId++, trip.VehicleId, trip.DriverId, trip.RouteId,
                                      trip.TripDate, trip.Shift, trip.FuelConsumed);
            _items.Add(created);
        }
    }
}
