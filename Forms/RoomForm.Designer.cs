using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtelKiralamaOtomasyonu.Forms
{
    partial class RoomForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblRoomNumber;
        private Label lblRoomType;
        private Label lblCapacity;
        private Label lblPrice;
        private Label lblStatus;
        private TextBox txtRoomNumber;
        private ComboBox cmbRoomType;
        private NumericUpDown nudCapacity;
        private NumericUpDown nudPrice;
        private ComboBox cmbStatus;
        private Button btnSave;
        private Button btnCancel;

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

            this.ClientSize = new System.Drawing.Size(550, 450);
            this.BackColor = darkBg;
            this.ForeColor = darkForeground;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Room Number
            this.lblRoomNumber = new Label() { Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(150, 25), Text = "🚪 Oda Numarası:", ForeColor = darkForeground };
            this.txtRoomNumber = new TextBox() { Location = new System.Drawing.Point(20, 50), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblRoomNumber);
            this.Controls.Add(this.txtRoomNumber);

            // Room Type
            this.lblRoomType = new Label() { Location = new System.Drawing.Point(20, 90), Size = new System.Drawing.Size(150, 25), Text = "🏷️ Oda Türü:", ForeColor = darkForeground };
            this.cmbRoomType = new ComboBox() { Location = new System.Drawing.Point(20, 120), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblRoomType);
            this.Controls.Add(this.cmbRoomType);

            // Capacity
            this.lblCapacity = new Label() { Location = new System.Drawing.Point(20, 160), Size = new System.Drawing.Size(150, 25), Text = "👥 Kapasite:", ForeColor = darkForeground };
            this.nudCapacity = new NumericUpDown() { Location = new System.Drawing.Point(20, 190), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblCapacity);
            this.Controls.Add(this.nudCapacity);

            // Price
            this.lblPrice = new Label() { Location = new System.Drawing.Point(20, 230), Size = new System.Drawing.Size(150, 25), Text = "💰 Fiyat/Gece (₺):", ForeColor = darkForeground };
            this.nudPrice = new NumericUpDown() { Location = new System.Drawing.Point(20, 260), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.nudPrice);

            // Status
            this.lblStatus = new Label() { Location = new System.Drawing.Point(20, 300), Size = new System.Drawing.Size(150, 25), Text = "🔴 Durum:", ForeColor = darkForeground };
            this.cmbStatus = new ComboBox() { Location = new System.Drawing.Point(20, 330), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);

            // Save Button
            this.btnSave = new Button()
            {
                Location = new System.Drawing.Point(170, 390),
                Size = new System.Drawing.Size(150, 35),
                BackColor = buttonBlue,
                ForeColor = Color.White,
                Text = "💾 Kaydet",
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            this.btnSave.Click += btnSave_Click;
            this.Controls.Add(this.btnSave);

            // Cancel Button
            this.btnCancel = new Button()
            {
                Location = new System.Drawing.Point(330, 390),
                Size = new System.Drawing.Size(150, 35),
                BackColor = Color.FromArgb(108, 117, 125),
                ForeColor = Color.White,
                Text = "❌ İptal",
                Cursor = System.Windows.Forms.Cursors.Hand
            };
            this.btnCancel.Click += btnCancel_Click;
            this.Controls.Add(this.btnCancel);
        }
    }
}