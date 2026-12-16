using System;

namespace GsmAccoynting.Entities.Enums
{
    [Flags]
    public enum RouteType
    {
        None = 0,
        City = 1 << 0,
        Suburban = 1 << 1,
        Intercity = 1 << 2,
        OffRoad = 1 << 3,
        Night = 1 << 4
    }
}