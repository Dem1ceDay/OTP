namespace GsmAccoynting.Forms.Trips
{
    partial class TripListForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTrips;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Panel panelTop;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dgvTrips = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.panelTop = new System.Windows.Forms.Panel();

            this.dgvTrips.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTrips.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTrips.AllowUserToAddRows = false;
            this.dgvTrips.ReadOnly = true;
            this.dgvTrips.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTrips.MultiSelect = false;
            this.dgvTrips.Name = "dgvTrips";

            this.btnAdd.Text = "Добавить";
            this.btnAdd.Location = new System.Drawing.Point(12, 12);
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height = 54;
            this.panelTop.Controls.Add(this.btnAdd);

            this.Controls.Add(this.dgvTrips);
            this.Controls.Add(this.panelTop);
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "TripListForm";
            this.Text = "Поездки";
        }
    }
}