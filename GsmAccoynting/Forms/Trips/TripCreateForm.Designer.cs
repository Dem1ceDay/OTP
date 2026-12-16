namespace GsmAccoynting.Forms.Trips
{
    partial class TripCreateForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.ComboBox cmbDriver;
        private System.Windows.Forms.ComboBox cmbRoute;
        private System.Windows.Forms.DateTimePicker dtpTripDate;
        private System.Windows.Forms.NumericUpDown numShift;
        private System.Windows.Forms.NumericUpDown numFuel;
        private System.Windows.Forms.CheckBox chkSecondDriver;
        private System.Windows.Forms.ComboBox cmbSecondDriver;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblVehicle;
        private System.Windows.Forms.Label lblDriver;
        private System.Windows.Forms.Label lblRoute;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblShift;
        private System.Windows.Forms.Label lblFuel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.cmbDriver = new System.Windows.Forms.ComboBox();
            this.cmbRoute = new System.Windows.Forms.ComboBox();
            this.dtpTripDate = new System.Windows.Forms.DateTimePicker();
            this.numShift = new System.Windows.Forms.NumericUpDown();
            this.numFuel = new System.Windows.Forms.NumericUpDown();
            this.chkSecondDriver = new System.Windows.Forms.CheckBox();
            this.cmbSecondDriver = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblVehicle = new System.Windows.Forms.Label();
            this.lblDriver = new System.Windows.Forms.Label();
            this.lblRoute = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblShift = new System.Windows.Forms.Label();
            this.lblFuel = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numShift)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFuel)).BeginInit();

            this.lblVehicle.Text = "Автомобиль:";
            this.lblVehicle.Location = new System.Drawing.Point(12, 20);
            this.lblVehicle.AutoSize = true;

            this.cmbVehicle.Location = new System.Drawing.Point(140, 17);
            this.cmbVehicle.Size = new System.Drawing.Size(250, 22);
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblDriver.Text = "Водитель:";
            this.lblDriver.Location = new System.Drawing.Point(12, 60);
            this.lblDriver.AutoSize = true;

            this.cmbDriver.Location = new System.Drawing.Point(140, 57);
            this.cmbDriver.Size = new System.Drawing.Size(250, 22);
            this.cmbDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblRoute.Text = "Маршрут:";
            this.lblRoute.Location = new System.Drawing.Point(12, 100);
            this.lblRoute.AutoSize = true;

            this.cmbRoute.Location = new System.Drawing.Point(140, 97);
            this.cmbRoute.Size = new System.Drawing.Size(250, 22);
            this.cmbRoute.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblDate.Text = "Дата:";
            this.lblDate.Location = new System.Drawing.Point(12, 140);
            this.lblDate.AutoSize = true;

            this.dtpTripDate.Location = new System.Drawing.Point(140, 137);
            this.dtpTripDate.Size = new System.Drawing.Size(250, 22);

            this.lblShift.Text = "Смена:";
            this.lblShift.Location = new System.Drawing.Point(12, 180);
            this.lblShift.AutoSize = true;

            this.numShift.Location = new System.Drawing.Point(140, 177);
            this.numShift.Size = new System.Drawing.Size(120, 22);
            this.numShift.Minimum = 1;
            this.numShift.Maximum = 3;
            this.numShift.Value = 1;

            this.lblFuel.Text = "Расход ГСМ:";
            this.lblFuel.Location = new System.Drawing.Point(12, 220);
            this.lblFuel.AutoSize = true;

            this.numFuel.Location = new System.Drawing.Point(140, 217);
            this.numFuel.Size = new System.Drawing.Size(120, 22);
            this.numFuel.DecimalPlaces = 2;
            this.numFuel.Minimum = 0.1m;
            this.numFuel.Maximum = 10000m;
            this.numFuel.Value = 1m;

            this.chkSecondDriver.Text = "Второй водитель";
            this.chkSecondDriver.Location = new System.Drawing.Point(140, 257);
            this.chkSecondDriver.AutoSize = true;

            this.cmbSecondDriver.Location = new System.Drawing.Point(140, 287);
            this.cmbSecondDriver.Size = new System.Drawing.Size(250, 22);
            this.cmbSecondDriver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(140, 330);
            this.btnSave.Size = new System.Drawing.Size(110, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(280, 330);
            this.btnCancel.Size = new System.Drawing.Size(110, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.Controls.Add(this.lblVehicle);
            this.Controls.Add(this.cmbVehicle);
            this.Controls.Add(this.lblDriver);
            this.Controls.Add(this.cmbDriver);
            this.Controls.Add(this.lblRoute);
            this.Controls.Add(this.cmbRoute);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpTripDate);
            this.Controls.Add(this.lblShift);
            this.Controls.Add(this.numShift);
            this.Controls.Add(this.lblFuel);
            this.Controls.Add(this.numFuel);
            this.Controls.Add(this.chkSecondDriver);
            this.Controls.Add(this.cmbSecondDriver);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ClientSize = new System.Drawing.Size(420, 380);
            this.Name = "TripCreateForm";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            ((System.ComponentModel.ISupportInitialize)(this.numShift)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFuel)).EndInit();
        }
    }
}