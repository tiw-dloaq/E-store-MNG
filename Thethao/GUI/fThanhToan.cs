using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VietQRHelper;


namespace Thethao
{
    public partial class fThanhToan : Form
    {
        public fThanhToan()
        {
            InitializeComponent();
        }

        private void fThanhToan_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string selectedBankKey = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(selectedBankKey))
            {
                MessageBox.Show("Vui lòng chọn một ngân hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string bankValue;
            try
            {
                var fieldInfo = typeof(BankKey).GetField(selectedBankKey, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (fieldInfo == null)
                {
                    MessageBox.Show($"Ngân hàng '{selectedBankKey}' không hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                bankValue = fieldInfo.GetValue(null)?.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lấy thông tin ngân hàng: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var qrPay = QRPay.InitVietQR(
                bankBin: BankApp.BanksObject[bankValue].bin,
                bankNumber: txtSTK.Text.Trim(),
                amount: txtSoTien.Text.Trim(),
                purpose: txtNoiDung.Text.Trim()
            );

            var content = qrPay.Build();
            var imageQR = QRCodeHelper.TaoVietQRCodeImage(content);
            pictureBox3.Image = imageQR;

            lblChuTk.Text = textBox1.Text;
            lblSoTienCanThanhToan.Text = txtSoTien.Text;
        }

       
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void label8_Click(object sender, EventArgs e)
        {
          
        }
    }
    
}
