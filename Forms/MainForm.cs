using System;
using System.Collections.Generic;
using System.Windows.Forms;
using OtelKiralamaOtomasyonu.Models;
using OtelKiralamaOtomasyonu.Services;

namespace OtelKiralamaOtomasyonu.Forms
{
    public partial class MainForm : Form
    {
        private DatabaseConnection _dbConnection = new DatabaseConnection();
        private CustomerService _customerService = new CustomerService();
        private RoomService _roomService = new RoomService();
        private ReservationService _reservationService = new ReservationService();

        public MainForm()
        {
            InitializeComponent();
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                _dbConnection.InitializeDatabase();
                MessageBox.Show("✅ Veritabanı başlatıldı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}