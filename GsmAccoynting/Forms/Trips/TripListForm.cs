using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Trips
{
    public partial class TripListForm : Form
    {
        private readonly ITripRepository _tripRepo;
        private readonly ITripCrewRepository _crewRepo;
        private readonly IVehicleRepository _vehicleRepo;
        private readonly IDriverRepository _driverRepo;
        private readonly IRouteRepository _routeRepo;

        public TripListForm() : this(
            new Repositories.InMemory.InMemoryTripRepository(),
            new Repositories.InMemory.InMemoryTripCrewRepository(),
            new Repositories.InMemory.InMemoryVehicleRepository(),
            new Repositories.InMemory.InMemoryDriverRepository(),
            new Repositories.InMemory.InMemoryRouteRepository())
        { }

        public TripListForm(ITripRepository tripRepo, ITripCrewRepository crewRepo,
                            IVehicleRepository vehicleRepo, IDriverRepository driverRepo,
                            IRouteRepository routeRepo)
        {
            _tripRepo = tripRepo;
            _crewRepo = crewRepo;
            _vehicleRepo = vehicleRepo;
            _driverRepo = driverRepo;
            _routeRepo = routeRepo;
            InitializeComponent();
            ReloadData();
        }

        private void ReloadData()
        {
            var vehicles = _vehicleRepo.GetAll().ToDictionary(v => v.Id, v => v.PlateNumber);
            var drivers = _driverRepo.GetAll().ToDictionary(d => d.Id, d => d.FullName);
            var routes = _routeRepo.GetAll().ToDictionary(r => r.Id, r => r.Name);

            dgvTrips.DataSource = _tripRepo.GetAll()
                .Select(t => new
                {
                    Id = t.Id,
                    Автомобиль = vehicles.TryGetValue(t.VehicleId, out var v) ? v : "—",
                    Водитель = drivers.TryGetValue(t.DriverId, out var d) ? d : "—",
                    Маршрут = routes.TryGetValue(t.RouteId, out var r) ? r : "—",
                    Дата = t.TripDate.ToShortDateString(),
                    Смена = t.Shift,
                    РасходГСМ = t.FuelConsumed,
                    Экипаж = string.Join(", ", _crewRepo.GetByTripId(t.Id)
                        .Select(c => (drivers.TryGetValue(c.DriverId, out var cd) ? cd : "?")
                            + (c.IsPrimary ? " (осн.)" : " (смен.)")))
                })
                .ToList();

            dgvTrips.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new TripCreateForm(_vehicleRepo, _driverRepo, _routeRepo);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            _tripRepo.Add(form.Result);

            if (form.CrewDriverIds.Count > 0)
            {
                var lastTripId = _tripRepo.GetAll().Max(t => t.Id);
                foreach (var (driverId, isPrimary) in form.CrewDriverIds)
                {
                    _crewRepo.Add(TripCrew.Create(0, lastTripId, driverId, isPrimary));
                }
            }

            ReloadData();
        }
    }
}