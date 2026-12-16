namespace GsmAccoynting.Forms.Drivers
{
    partial class DriverEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtLicenseNumber;
        private System.Windows.Forms.DateTimePicker dtpHireDate;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.Label lblLicenseNumber;
        private System.Windows.Forms.Label lblHireDate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.txtLicenseNumber = new System.Windows.Forms.TextBox();
            this.dtpHireDate = new System.Windows.Forms.DateTimePicker();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblFullName = new System.Windows.Forms.Label();
            this.lblLicenseNumber = new System.Windows.Forms.Label();
            this.lblHireDate = new System.Windows.Forms.Label();

            this.lblFullName.Text = "ФИО:";
            this.lblFullName.Location = new System.Drawing.Point(12, 20);
            this.lblFullName.AutoSize = true;

            this.txtFullName.Location = new System.Drawing.Point(140, 17);
            this.txtFullName.Size = new System.Drawing.Size(250, 22);

            this.lblLicenseNumber.Text = "Удостоверение:";
            this.lblLicenseNumber.Location = new System.Drawing.Point(12, 60);
            this.lblLicenseNumber.AutoSize = true;

            this.txtLicenseNumber.Location = new System.Drawing.Point(140, 57);
            this.txtLicenseNumber.Size = new System.Drawing.Size(250, 22);

            this.lblHireDate.Text = "Дата приёма:";
            this.lblHireDate.Location = new System.Drawing.Point(12, 100);
            this.lblHireDate.AutoSize = true;

            this.dtpHireDate.Location = new System.Drawing.Point(140, 97);
            this.dtpHireDate.Size = new System.Drawing.Size(250, 22);

            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(140, 140);
            this.btnSave.Size = new System.Drawing.Size(110, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(280, 140);
            this.btnCancel.Size = new System.Drawing.Size(110, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.Controls.Add(this.lblFullName);
            this.Controls.Add(this.txtFullName);
            this.Controls.Add(this.lblLicenseNumber);
            this.Controls.Add(this.txtLicenseNumber);
            this.Controls.Add(this.lblHireDate);
            this.Controls.Add(this.dtpHireDate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ClientSize = new System.Drawing.Size(420, 190);
            this.Name = "DriverEditForm";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }
    }
}