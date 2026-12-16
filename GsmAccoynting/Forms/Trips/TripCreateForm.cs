using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Trips
{
    public partial class TripCreateForm : Form
    {
        private readonly IVehicleRepository _vehicleRepo;
        private readonly IDriverRepository _driverRepo;
        private readonly IRouteRepository _routeRepo;

        public Trip Result { get; private set; } = null!;
        public List<(int DriverId, bool IsPrimary)> CrewDriverIds { get; } = new();

        public TripCreateForm(IVehicleRepository vehicleRepo, IDriverRepository driverRepo, IRouteRepository routeRepo)
        {
            _vehicleRepo = vehicleRepo;
            _driverRepo = driverRepo;
            _routeRepo = routeRepo;
            InitializeComponent();

            cmbVehicle.DataSource = _vehicleRepo.GetAll().ToList();
            cmbVehicle.DisplayMember = "PlateNumber";
            cmbVehicle.ValueMember = "Id";

            cmbDriver.DataSource = _driverRepo.GetAll().ToList();
            cmbDriver.DisplayMember = "FullName";
            cmbDriver.ValueMember = "Id";

            cmbRoute.DataSource = _routeRepo.GetAll().ToList();
            cmbRoute.DisplayMember = "Name";
            cmbRoute.ValueMember = "Id";

            dtpTripDate.Value = DateTime.Today;

            cmbSecondDriver.DataSource = _driverRepo.GetAll().ToList();
            cmbSecondDriver.DisplayMember = "FullName";
            cmbSecondDriver.ValueMember = "Id";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                var vehicleId = (int)cmbVehicle.SelectedValue!;
                var driverId = (int)cmbDriver.SelectedValue!;
                var routeId = (int)cmbRoute.SelectedValue!;

                Result = Trip.Create(0, vehicleId, driverId, routeId,
                    dtpTripDate.Value, (int)numShift.Value, (double)numFuel.Value);

                CrewDriverIds.Clear();
                if (chkSecondDriver.Checked && cmbSecondDriver.SelectedValue is int secondId)
                {
                    CrewDriverIds.Add((driverId, true));
                    CrewDriverIds.Add((secondId, false));
                }

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => DialogResult = DialogResult.Cancel;
    }
}