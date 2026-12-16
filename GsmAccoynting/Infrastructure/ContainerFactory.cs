using GsmAccoynting.Repositories.Interfaces;
using GsmAccoynting.Repositories.InMemory;
using Unity;

namespace GsmAccoynting.Infrastructure
{
    public static class ContainerFactory
    {
        public static IUnityContainer Build()
        {
            var container = new UnityContainer();

            container.RegisterType<IVehicleRepository, InMemoryVehicleRepository>(TypeLifetime.Singleton);
            container.RegisterType<IDriverRepository, InMemoryDriverRepository>(TypeLifetime.Singleton);
            container.RegisterType<IRouteRepository, InMemoryRouteRepository>(TypeLifetime.Singleton);
            container.RegisterType<ITripRepository, InMemoryTripRepository>(TypeLifetime.Singleton);
            container.RegisterType<ITripCrewRepository, InMemoryTripCrewRepository>(TypeLifetime.Singleton);

            return container;
        }
    }
}