using GsmAccoynting.Entities;
using System.Collections.Generic;

namespace GsmAccoynting.Repositories.Interfaces
{
    public interface ITripCrewRepository
    {
        IReadOnlyList<TripCrew> GetByTripId(int tripId);
        void Add(TripCrew crew);
        void Delete(int id);
    }
}
