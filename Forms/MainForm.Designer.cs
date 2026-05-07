using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtelKiralamaOtomasyonu.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private TabControl tabControl;
        private TabPage tabDashboard;
        private TabPage tabCustomers;
        private TabPage tabRooms;
        private TabPage tabReservations;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Color darkBg = Color.FromArgb(30, 30, 30);
            Color darkControl = Color.FromArgb(45, 45, 48);
            Color darkForeground = Color.FromArgb(220, 220, 220);
            Color buttonBlue = Color.FromArgb(0, 120, 215);

            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.BackColor = darkBg;
            this.ForeColor = darkForeground;
            this.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🏨 Modern Otel Kiralama Otomasyonu";
            this.Icon = SystemIcons.Application;

            // TabControl
            this.tabControl = new TabControl();
            this.tabControl.Dock = DockStyle.Fill;
            this.tabControl.BackColor = darkBg;
            this.tabControl.ForeColor = darkForeground;

            // Dashboard Tab
            this.tabDashboard = new TabPage("📊 Dashboard");
            this.tabDashboard.BackColor = darkBg;
            this.tabDashboard.ForeColor = darkForeground;
            Label lblDashboard = new Label()
            {
                Text = "🏨 Otel Yönetim Sistemi\n\n✅ Müşteri Y��netimi\n✅ Oda Yönetimi\n✅ Rezervasyon Yönetimi\n\nKullanmaya başlamak için sekmeleri kullanın.",
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleCenter,
                Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold)
            };
            this.tabDashboard.Controls.Add(lblDashboard);
            this.tabControl.TabPages.Add(this.tabDashboard);

            // Customers Tab
            this.tabCustomers = new TabPage("👥 Müşteriler");
            this.tabCustomers.BackColor = darkBg;
            this.tabCustomers.ForeColor = darkForeground;
            this.tabControl.TabPages.Add(this.tabCustomers);

            // Rooms Tab
            this.tabRooms = new TabPage("🏨 Odalar");
            this.tabRooms.BackColor = darkBg;
            this.tabRooms.ForeColor = darkForeground;
            this.tabControl.TabPages.Add(this.tabRooms);

            // Reservations Tab
            this.tabReservations = new TabPage("📅 Rezervasyonlar");
            this.tabReservations.BackColor = darkBg;
            this.tabReservations.ForeColor = darkForeground;
            this.tabControl.TabPages.Add(this.tabReservations);

            this.Controls.Add(this.tabControl);
        }
    }
}