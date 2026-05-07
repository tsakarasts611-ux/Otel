using System;
using System.Drawing;
using System.Windows.Forms;

namespace OtelKiralamaOtomasyonu.Forms
{
    partial class CustomerForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblFirstName;
        private Label lblLastName;
        private Label lblEmail;
        private Label lblPhone;
        private Label lblAddress;
        private TextBox txtFirstName;
        private TextBox txtLastName;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtAddress;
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

            this.ClientSize = new System.Drawing.Size(550, 400);
            this.BackColor = darkBg;
            this.ForeColor = darkForeground;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // FirstName
            this.lblFirstName = new Label() { Location = new System.Drawing.Point(20, 20), Size = new System.Drawing.Size(150, 25), Text = "📝 Ad:", ForeColor = darkForeground };
            this.txtFirstName = new TextBox() { Location = new System.Drawing.Point(20, 50), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblFirstName);
            this.Controls.Add(this.txtFirstName);

            // LastName
            this.lblLastName = new Label() { Location = new System.Drawing.Point(20, 90), Size = new System.Drawing.Size(150, 25), Text = "📝 Soyadı:", ForeColor = darkForeground };
            this.txtLastName = new TextBox() { Location = new System.Drawing.Point(20, 120), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblLastName);
            this.Controls.Add(this.txtLastName);

            // Email
            this.lblEmail = new Label() { Location = new System.Drawing.Point(20, 160), Size = new System.Drawing.Size(150, 25), Text = "📧 Email:", ForeColor = darkForeground };
            this.txtEmail = new TextBox() { Location = new System.Drawing.Point(20, 190), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.txtEmail);

            // Phone
            this.lblPhone = new Label() { Location = new System.Drawing.Point(20, 230), Size = new System.Drawing.Size(150, 25), Text = "📞 Telefon:", ForeColor = darkForeground };
            this.txtPhone = new TextBox() { Location = new System.Drawing.Point(20, 260), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtPhone);

            // Address
            this.lblAddress = new Label() { Location = new System.Drawing.Point(20, 300), Size = new System.Drawing.Size(150, 25), Text = "📍 Adres:", ForeColor = darkForeground };
            this.txtAddress = new TextBox() { Location = new System.Drawing.Point(20, 325), Size = new System.Drawing.Size(510, 30), BackColor = darkControl, ForeColor = darkForeground };
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);

            // Save Button
            this.btnSave = new Button()
            {
                Location = new System.Drawing.Point(170, 370),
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
                Location = new System.Drawing.Point(330, 370),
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