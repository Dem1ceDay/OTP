using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.InMemory;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Vehicles
{
    public partial class VehicleListForm : Form
    {
        private readonly IVehicleRepository _repository;

        public VehicleListForm() : this(new InMemoryVehicleRepository()) { }

        public VehicleListForm(IVehicleRepository repository)
        {
            _repository = repository;
            InitializeComponent();
            ReloadData();
        }

        private void ReloadData()
        {
            dgvVehicles.DataSource = null;
            dgvVehicles.DataSource = _repository.GetAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new VehicleEditForm(null);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _repository.Add(form.Result);
                ReloadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow?.DataBoundItem is not Vehicle selected)
            {
                MessageBox.Show("Выберите запись.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new VehicleEditForm(selected);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _repository.Update(form.Result);
                ReloadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.CurrentRow?.DataBoundItem is not Vehicle selected)
            {
                MessageBox.Show("Выберите запись.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить автомобиль {selected.PlateNumber}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.Delete(selected.Id);
                ReloadData();
            }
        }
    }
}