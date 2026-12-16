using GsmAccoynting.Forms.Drivers;
using GsmAccoynting.Forms.Routes;
using GsmAccoynting.Forms.Trips;
using GsmAccoynting.Forms.Vehicles;
using GsmAccoynting.Repositories.Interfaces;
using GsmAccoynting.Forms.Drivers;
using GsmAccoynting.Forms.Routes;
using GsmAccoynting.Forms.Trips;
using GsmAccoynting.Forms.Vehicles;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Windows.Forms;

namespace GsmAccoynting.Forms
{
    public partial class MainForm : Form
    {
        private readonly IVehicleRepository _vehicleRepo;
        private readonly IDriverRepository _driverRepo;
        private readonly IRouteRepository _routeRepo;
        private readonly ITripRepository _tripRepo;
        private readonly ITripCrewRepository _tripCrewRepo;

        public MainForm(IVehicleRepository vehicleRepo,
                        IDriverRepository driverRepo,
                        IRouteRepository routeRepo,
                        ITripRepository tripRepo,
                        ITripCrewRepository tripCrewRepo)
        {
            _vehicleRepo = vehicleRepo;
            _driverRepo = driverRepo;
            _routeRepo = routeRepo;
            _tripRepo = tripRepo;
            _tripCrewRepo = tripCrewRepo;
            InitializeComponent();
        }

        private void menuVehicles_Click(object sender, EventArgs e) =>
            new VehicleListForm(_vehicleRepo).ShowDialog(this);

        private void menuDrivers_Click(object sender, EventArgs e) =>
            new DriverListForm(_driverRepo).ShowDialog(this);

        private void menuRoutes_Click(object sender, EventArgs e) =>
            new RouteListForm(_routeRepo).ShowDialog(this);

        private void menuTrips_Click(object sender, EventArgs e) =>
            new TripListForm(_tripRepo, _tripCrewRepo, _vehicleRepo, _driverRepo, _routeRepo).ShowDialog(this);

        private void menuReports_Click(object sender, EventArgs e) =>
            MessageBox.Show("Раздел отчётов будет реализован в следующих работах.",
                "Отчёты", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}