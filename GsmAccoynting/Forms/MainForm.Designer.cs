namespace GsmAccoynting.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem menuVehicles;
        private System.Windows.Forms.ToolStripMenuItem menuDrivers;
        private System.Windows.Forms.ToolStripMenuItem menuRoutes;
        private System.Windows.Forms.ToolStripMenuItem menuTrips;
        private System.Windows.Forms.ToolStripMenuItem menuReports;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.menuVehicles = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDrivers = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRoutes = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTrips = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReports = new System.Windows.Forms.ToolStripMenuItem();

            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[]
            { this.menuVehicles, this.menuDrivers, this.menuRoutes, this.menuTrips, this.menuReports });
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(800, 24);

            this.menuVehicles.Text = "Автомобили";
            this.menuVehicles.Click += new System.EventHandler(this.menuVehicles_Click);

            this.menuDrivers.Text = "Водители";
            this.menuDrivers.Click += new System.EventHandler(this.menuDrivers_Click);

            this.menuRoutes.Text = "Маршруты";
            this.menuRoutes.Click += new System.EventHandler(this.menuRoutes_Click);

            this.menuTrips.Text = "Поездки";
            this.menuTrips.Click += new System.EventHandler(this.menuTrips_Click);

            this.menuReports.Text = "Отчёты";
            this.menuReports.Click += new System.EventHandler(this.menuReports_Click);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Text = "ГСМ Учёт";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}