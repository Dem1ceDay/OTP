namespace GsmAccoynting.Forms.Vehicles
{
    partial class VehicleEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtPlateNumber;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.ComboBox cmbFuelType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.Label lblFuel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.cmbFuelType = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblPlate = new System.Windows.Forms.Label();
            this.lblModel = new System.Windows.Forms.Label();
            this.lblFuel = new System.Windows.Forms.Label();

            this.lblPlate.Text = "Госномер:";
            this.lblPlate.Location = new System.Drawing.Point(12, 20);
            this.lblPlate.AutoSize = true;

            this.txtPlateNumber.Location = new System.Drawing.Point(140, 17);
            this.txtPlateNumber.Size = new System.Drawing.Size(250, 22);

            this.lblModel.Text = "Модель:";
            this.lblModel.Location = new System.Drawing.Point(12, 60);
            this.lblModel.AutoSize = true;

            this.txtModel.Location = new System.Drawing.Point(140, 57);
            this.txtModel.Size = new System.Drawing.Size(250, 22);

            this.lblFuel.Text = "Тип топлива:";
            this.lblFuel.Location = new System.Drawing.Point(12, 100);
            this.lblFuel.AutoSize = true;

            this.cmbFuelType.Location = new System.Drawing.Point(140, 97);
            this.cmbFuelType.Size = new System.Drawing.Size(250, 22);
            this.cmbFuelType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(140, 140);
            this.btnSave.Size = new System.Drawing.Size(110, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(280, 140);
            this.btnCancel.Size = new System.Drawing.Size(110, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.Controls.Add(this.lblPlate);
            this.Controls.Add(this.txtPlateNumber);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblFuel);
            this.Controls.Add(this.cmbFuelType);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ClientSize = new System.Drawing.Size(420, 190);
            this.Name = "VehicleEditForm";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }
    }
}