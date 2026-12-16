using System;

namespace GsmAccoynting.Entities
{
    public class TripCrew
    {
        public int Id { get; private set; }
        public int TripId { get; private set; }
        public int DriverId { get; private set; }
        public bool IsPrimary { get; private set; }

        private TripCrew() { }

        public static TripCrew Create(int id, int tripId, int driverId, bool isPrimary)
        {
            if (tripId <= 0) throw new ArgumentException("Поездка не выбрана.", nameof(tripId));
            if (driverId <= 0) throw new ArgumentException("Водитель не выбран.", nameof(driverId));

            return new TripCrew
            {
                Id = id,
                TripId = tripId,
                DriverId = driverId,
                IsPrimary = isPrimary
            };
        }
    }
}