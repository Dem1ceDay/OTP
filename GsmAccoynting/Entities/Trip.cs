using System;

namespace GsmAccoynting.Entities
{
    public class Trip
    {
        public int Id { get; private set; }
        public int VehicleId { get; private set; }
        public int DriverId { get; private set; }
        public int RouteId { get; private set; }
        public DateTime TripDate { get; private set; }
        public int Shift { get; private set; }
        public double FuelConsumed { get; private set; }

        private Trip() { }

        public static Trip Create(int id, int vehicleId, int driverId, int routeId,
                                  DateTime tripDate, int shift, double fuelConsumed)
        {
            if (vehicleId <= 0) throw new ArgumentException("Автомобиль не выбран.", nameof(vehicleId));
            if (driverId <= 0) throw new ArgumentException("Водитель не выбран.", nameof(driverId));
            if (routeId <= 0) throw new ArgumentException("Маршрут не выбран.", nameof(routeId));
            if (shift is < 1 or > 3) throw new ArgumentException("Смена должна быть от 1 до 3.", nameof(shift));
            if (fuelConsumed <= 0) throw new ArgumentException("Расход ГСМ должен быть положительным.", nameof(fuelConsumed));

            return new Trip
            {
                Id = id,
                VehicleId = vehicleId,
                DriverId = driverId,
                RouteId = routeId,
                TripDate = tripDate.Date,
                Shift = shift,
                FuelConsumed = fuelConsumed
            };
        }
    }
}