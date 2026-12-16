using GsmAccoynting.Entities;
using System;
using System.Windows.Forms;

namespace GsmAccoynting.Forms.Drivers
{
    public partial class DriverEditForm : Form
    {
        private readonly Driver? _original;

        public Driver Result { get; private set; } = null!;

        public DriverEditForm() : this(null) { }

        public DriverEditForm(Driver? original)
        {
            _original = original;
            InitializeComponent();

            if (original is not null)
            {
                Text = "Редактирование водителя";
                txtFullName.Text = original.FullName;
                txtLicenseNumber.Text = original.LicenseNumber;
                dtpHireDate.Value = original.HireDate;
            }
            else
            {
                Text = "Добавление водителя";
                dtpHireDate.Value = DateTime.Today;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                Result = Driver.Create(_original?.Id ?? 0, txtFullName.Text, txtLicenseNumber.Text, dtpHireDate.Value);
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