using GsmAccoynting.Entities;
using GsmAccoynting.Repositories.InMemory;
using GsmAccoynting.Repositories.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Routes
{
    public partial class RouteListForm : Form
    {
        private readonly IRouteRepository _repository;

        public RouteListForm() : this(new InMemoryRouteRepository()) { }

        public RouteListForm(IRouteRepository repository)
        {
            _repository = repository;
            InitializeComponent();
            ReloadData();
        }

        private void ReloadData()
        {
            dgvRoutes.DataSource = null;
            dgvRoutes.DataSource = _repository.GetAll().ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var form = new RouteEditForm(null);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _repository.Add(form.Result);
                ReloadData();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvRoutes.CurrentRow?.DataBoundItem is not Route selected)
            {
                MessageBox.Show("Выберите запись.", "Редактирование", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new RouteEditForm(selected);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _repository.Update(form.Result);
                ReloadData();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvRoutes.CurrentRow?.DataBoundItem is not Route selected)
            {
                MessageBox.Show("Выберите запись.", "Удаление", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить маршрут {selected.Name}?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _repository.Delete(selected.Id);
                ReloadData();
            }
        }
    }
}