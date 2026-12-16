using GsmAccoynting.Entities;
using GsmAccoynting.Entities.Enums;
using System;
using System.Linq;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Vehicles
{
    public partial class VehicleEditForm : Form
    {
        private readonly Vehicle? _original;

        public Vehicle Result { get; private set; } = null!;

        public VehicleEditForm() : this(null) { }

        public VehicleEditForm(Vehicle? original)
        {
            _original = original;
            InitializeComponent();
            cmbFuelType.DataSource = Enum.GetValues(typeof(FuelType)).Cast<FuelType>().ToList();

            if (original is not null)
            {
                Text = "Редактирование автомобиля";
                txtPlateNumber.Text = original.PlateNumber;
                txtModel.Text = original.Model;
                cmbFuelType.SelectedItem = original.FuelType;
            }
            else
            {
                Text = "Добавление автомобиля";
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Result = Vehicle.Create(_original?.Id ?? 0, txtPlateNumber.Text, txtModel.Text, (FuelType)cmbFuelType.SelectedItem!);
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