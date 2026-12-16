using GsmAccoynting.Entities;
using System.Collections.Generic;

namespace GsmAccoynting.Repositories.Interfaces
{
    public interface ITripRepository
    {
        IReadOnlyList<Trip> GetAll();
        Trip? GetById(int id);
        void Add(Trip trip);
    }
}