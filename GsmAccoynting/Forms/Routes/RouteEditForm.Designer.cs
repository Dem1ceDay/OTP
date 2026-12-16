namespace GsmAccoynting.Forms.Routes
{
    partial class RouteEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numDistance;
        private System.Windows.Forms.CheckedListBox clbRouteType;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblDistance;
        private System.Windows.Forms.Label lblType;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtName = new System.Windows.Forms.TextBox();
            this.numDistance = new System.Windows.Forms.NumericUpDown();
            this.clbRouteType = new System.Windows.Forms.CheckedListBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.lblDistance = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numDistance)).BeginInit();

            this.lblName.Text = "Название:";
            this.lblName.Location = new System.Drawing.Point(12, 20);
            this.lblName.AutoSize = true;

            this.txtName.Location = new System.Drawing.Point(140, 17);
            this.txtName.Size = new System.Drawing.Size(250, 22);

            this.lblDistance.Text = "Длина, км:";
            this.lblDistance.Location = new System.Drawing.Point(12, 60);
            this.lblDistance.AutoSize = true;

            this.numDistance.Location = new System.Drawing.Point(140, 57);
            this.numDistance.Size = new System.Drawing.Size(120, 22);
            this.numDistance.DecimalPlaces = 1;
            this.numDistance.Minimum = 0.1m;
            this.numDistance.Maximum = 100000m;
            this.numDistance.Value = 1m;

            this.lblType.Text = "Тип маршрута:";
            this.lblType.Location = new System.Drawing.Point(12, 100);
            this.lblType.AutoSize = true;

            this.clbRouteType.Location = new System.Drawing.Point(140, 97);
            this.clbRouteType.Size = new System.Drawing.Size(250, 100);
            this.clbRouteType.CheckOnClick = true;

            this.btnSave.Text = "Сохранить";
            this.btnSave.Location = new System.Drawing.Point(140, 220);
            this.btnSave.Size = new System.Drawing.Size(110, 30);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Text = "Отмена";
            this.btnCancel.Location = new System.Drawing.Point(280, 220);
            this.btnCancel.Size = new System.Drawing.Size(110, 30);
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblDistance);
            this.Controls.Add(this.numDistance);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.clbRouteType);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ClientSize = new System.Drawing.Size(420, 270);
            this.Name = "RouteEditForm";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            ((System.ComponentModel.ISupportInitialize)(this.numDistance)).EndInit();
        }
    }
}