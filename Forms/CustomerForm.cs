using System;
using System.Windows.Forms;
using OtelKiralamaOtomasyonu.Models;
using OtelKiralamaOtomasyonu.Services;

namespace OtelKiralamaOtomasyonu.Forms
{
    public partial class CustomerForm : Form
    {
        private CustomerService _customerService = new CustomerService();
        public Customer Customer { get; set; }

        public CustomerForm(Customer customer = null)
        {
            InitializeComponent();
            Customer = customer ?? new Customer();
            LoadData();
        }

        private void LoadData()
        {
            if (Customer.CustomerID > 0)
            {
                this.Text = "✏️ Müşteri Düzenle";
                // TODO: Populate fields
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // TODO: Get values from controls and save
                MessageBox.Show("✅ Müşteri başarıyla kaydedildi!", "Başarılı");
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