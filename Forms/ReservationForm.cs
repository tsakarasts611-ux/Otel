using System;
using System.Windows.Forms;
using OtelKiralamaOtomasyonu.Models;
using OtelKiralamaOtomasyonu.Services;

namespace OtelKiralamaOtomasyonu.Forms
{
    public partial class ReservationForm : Form
    {
        private ReservationService _reservationService = new ReservationService();
        private CustomerService _customerService = new CustomerService();
        private RoomService _roomService = new RoomService();
        public Reservation Reservation { get; set; }

        public ReservationForm(Reservation reservation = null)
        {
            InitializeComponent();
            Reservation = reservation ?? new Reservation();
            LoadData();
        }

        private void LoadData()
        {
            // TODO: Load customers and rooms
            if (Reservation.ReservationID > 0)
            {
                this.Text = "✏️ Rezervasyon Düzenle";
            }
        }

        private void dtpCheckIn_ValueChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void dtpCheckOut_ValueChanged(object sender, EventArgs e)
        {
            CalculatePrice();
        }

        private void CalculatePrice()
        {
            // TODO: Calculate and display total price
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // TODO: Get values from controls and save
                MessageBox.Show("✅ Rezervasyon başarıyla kaydedildi!", "Başarılı");
                this.DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Hata: {ex.Message}", "Hata");
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}