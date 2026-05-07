using System;
using System.Windows.Forms;
using OtelKiralamaOtomasyonu.Models;
using OtelKiralamaOtomasyonu.Services;

namespace OtelKiralamaOtomasyonu.Forms
{
    public partial class RoomForm : Form
    {
        private RoomService _roomService = new RoomService();
        public Room Room { get; set; }

        public RoomForm(Room room = null)
        {
            InitializeComponent();
            Room = room ?? new Room();
            LoadData();
        }

        private void LoadData()
        {
            if (Room.RoomID > 0)
            {
                this.Text = "✏️ Oda Düzenle";
                // TODO: Populate fields
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // TODO: Get values from controls and save
                MessageBox.Show("✅ Oda başarıyla kaydedildi!", "Başarılı");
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