namespace OtelKiralamaOtomasyonu.Forms
{
    partial class ReservationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.Label lblRoom;
        private System.Windows.Forms.Label lblCheckIn;
        private System.Windows.Forms.Label lblCheckOut;
        private System.Windows.Forms.Label lblTotalPrice;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.ComboBox cmbRoom;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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

            this.ClientSize = new System.Drawing.Size(550, 500);
            this.BackColor = darkBg;
            this.ForeColor = darkForeground;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Müşteri
            this.lblCustomer = new System.Windows.Forms.Label();
            this.lblCustomer.Location = new System.Drawing.Point(20, 20);
            this.lblCustomer.Size = new System.Drawing.Size(150, 25);
            this.lblCustomer.Text = "👥 Müşteri:";
            this.lblCustomer.ForeColor = darkForeground;
            this.Controls.Add(this.lblCustomer);

            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.cmbCustomer.Location = new System.Drawing.Point(20, 50);
            this.cmbCustomer.Size = new System.Drawing.Size(510, 30);
            this.cmbCustomer.BackColor = darkControl;
            this.cmbCustomer.ForeColor = darkForeground;
            this.Controls.Add(this.cmbCustomer);

            // Oda
            this.lblRoom = new System.Windows.Forms.Label();
            this.lblRoom.Location = new System.Drawing.Point(20, 90);
            this.lblRoom.Size = new System.Drawing.Size(150, 25);
            this.lblRoom.Text = "🏨 Oda:";
            this.lblRoom.ForeColor = darkForeground;
            this.Controls.Add(this.lblRoom);

            this.cmbRoom = new System.Windows.Forms.ComboBox();
            this.cmbRoom.Location = new System.Drawing.Point(20, 120);
            this.cmbRoom.Size = new System.Drawing.Size(510, 30);
            this.cmbRoom.BackColor = darkControl;
            this.cmbRoom.ForeColor = darkForeground;
            this.cmbRoom.SelectedIndexChanged += (s, e) => CalculatePrice();
            this.Controls.Add(this.cmbRoom);

            // Giriş Tarihi
            this.lblCheckIn = new System.Windows.Forms.Label();
            this.lblCheckIn.Location = new System.Drawing.Point(20, 160);
            this.lblCheckIn.Size = new System.Drawing.Size(150, 25);
            this.lblCheckIn.Text = "📅 Giriş Tarihi:";
            this.lblCheckIn.ForeColor = darkForeground;
            this.Controls.Add(this.lblCheckIn);

            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckIn.Location = new System.Drawing.Point(20, 190);
            this.dtpCheckIn.Size = new System.Drawing.Size(510, 30);
            this.dtpCheckIn.BackColor = darkControl;
            this.dtpCheckIn.ForeColor = darkForeground;
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckIn.ValueChanged += dtpCheckIn_ValueChanged;
            this.Controls.Add(this.dtpCheckIn);

            // Çıkış Tarihi
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.lblCheckOut.Location = new System.Drawing.Point(20, 230);
            this.lblCheckOut.Size = new System.Drawing.Size(150, 25);
            this.lblCheckOut.Text = "📅 Çıkış Tarihi:";
            this.lblCheckOut.ForeColor = darkForeground;
            this.Controls.Add(this.lblCheckOut);

            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckOut.Location = new System.Drawing.Point(20, 260);
            this.dtpCheckOut.Size = new System.Drawing.Size(510, 30);
            this.dtpCheckOut.BackColor = darkControl;
            this.dtpCheckOut.ForeColor = darkForeground;
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpCheckOut.ValueChanged += dtpCheckOut_ValueChanged;
            this.Controls.Add(this.dtpCheckOut);

            // Toplam Fiyat
            this.lblTotalPrice = new System.Windows.Forms.Label();
            this.lblTotalPrice.Location = new System.Drawing.Point(20, 300);
            this.lblTotalPrice.Size = new System.Drawing.Size(510, 40);
            this.lblTotalPrice.Text = "Toplam Fiyat: 0₺";
            this.lblTotalPrice.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTotalPrice.BackColor = Color.FromArgb(60, 60, 60);
            this.lblTotalPrice.ForeColor = Color.FromArgb(100, 200, 255);
            this.lblTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.Controls.Add(this.lblTotalPrice);

            // Kaydet
            this.btnSave = new System.Windows.Forms.Button();
            this.btnSave.Location = new System.Drawing.Point(170, 380);
            this.btnSave.Size = new System.Drawing.Size(150, 35);
            this.btnSave.BackColor = buttonBlue;
            this.btnSave.ForeColor = Color.White;
            this.btnSave.Text = "💾 Kaydet";
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.Click += btnSave_Click;
            this.Controls.Add(this.btnSave);

            // İptal
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCancel.Location = new System.Drawing.Point(330, 380);
            this.btnCancel.Size = new System.Drawing.Size(150, 35);
            this.btnCancel.BackColor = Color.FromArgb(108, 117, 125);
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.Text = "❌ İptal";
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Click += btnCancel_Click;
            this.Controls.Add(this.btnCancel);
        }
    }
}
