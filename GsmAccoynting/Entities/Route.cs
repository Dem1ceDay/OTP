using GsmAccoynting.Entities.Enums;
using System;

namespace GsmAccoynting.Entities
{
    public class Route
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public double DistanceKm { get; private set; }
        public RouteType RouteType { get; private set; }

        private Route() { }

        public static Route Create(int id, string name, double distanceKm, RouteType routeType)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название маршрута не может быть пустым.", nameof(name));
            if (distanceKm <= 0)
                throw new ArgumentException("Длина маршрута должна быть положительной.", nameof(distanceKm));

            return new Route
            {
                Id = id,
                Name = name.Trim(),
                DistanceKm = distanceKm,
                RouteType = routeType
            };
        }

        public void Update(string name, double distanceKm, RouteType routeType)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название маршрута не может быть пустым.", nameof(name));
            if (distanceKm <= 0)
                throw new ArgumentException("Длина маршрута должна быть положительной.", nameof(distanceKm));

            Name = name.Trim();
            DistanceKm = distanceKm;
            RouteType = routeType;
        }
    }
}