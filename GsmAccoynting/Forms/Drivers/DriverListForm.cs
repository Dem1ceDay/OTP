using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.InMemory;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Drivers
{
    public partial class DriverListForm : Form
    {
        private readonly IDriverRepository _repository;

        public DriverListForm() : this(new InMemoryDriverRepository()) { }

        public DriverListForm(IDriverRepository repository)
        {
            _repository = repository;
            InitializeComponent();
            ReloadData();
        }

        private void ReloadData()
        {
            dgvDrivers.DataSource = null;
            dgvDrivers.DataSource = _repository.GetAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new DriverEditForm(null);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _repository.Add(form.Result);
                ReloadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow?.DataBoundItem is not Driver selected)
            {
                MessageBox.Show("Выберите запись.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new DriverEditForm(selected);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _repository.Update(form.Result);
                ReloadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.CurrentRow?.DataBoundItem is not Driver selected)
            {
                MessageBox.Show("Выберите запись.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить водителя {selected.FullName}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.Delete(selected.Id);
                ReloadData();
            }
        }
    }
}