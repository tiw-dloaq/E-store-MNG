using Thethao.DAO;
using Thethao.DTO;
using Thethao.Enumerates;
using Thethao.Utills;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Thethao
{
    public partial class fXuatHoaDon : Form
    {
        DataGridViewRow _row;
        public fXuatHoaDon()
        {
            InitializeComponent();
            InitFromDefault();
        }

        private async void InitFromDefault()
        {
            await LoadXuatHoaDon();

            dtgvCTHD.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private async Task LoadXuatHoaDon(string keySearch = null)
        {
            decimal totalMoney = 0;
            var result = await HoaDonDAO.Instance.DanhSachHoaDon(keySearch);
            foreach (var item in result)
                totalMoney += item.SoLuongBan * item.GiaBan;

            txtTongTien.Text = totalMoney.ToString();

            dtgvCTHD.DataSource = result;

            if (dtgvCTHD.Rows.Count > 0)
            {
                _row = this.dtgvCTHD.Rows[0];
                SetDefaultValue(_row);
            }

            NhanVienDAO.Instance.ThemDanhSachNhanvienVaoComboBox(cbTenNhanVien);
            KhachHangDAO.Instance.ThemDanhSachKhachHangVaoComboBox(cbTenKhachHang);
            SanPhamDAO.Instance.ThemDanhSachSanPhamVaoComboBox(cbTenSanPham);
        }

        private async void btnTao_Click(object sender, EventArgs e)
        {
            int maHD = 1;
            var items = (await HoaDonDAO.Instance.DanhSachHoaDon(null));
            if (items.Count > 0)
                maHD = items.Max(m => m.MaHD) + 1;

            txtMaHoaDon.Text = maHD.ToString();
            cbTenNhanVien.Text = "";
            cbTenKhachHang.Text = "";
            cbTenSanPham.Text = "";
            txtSoLuong.Text = "";
            txtGiaBan.Text = "";
            dtpNgayLap.Value = DateTime.Now;
            txtTongTien.Text = "";
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            var result = new Result();

            if (!int.TryParse(txtMaHoaDon.Text, out int _maHoaDon))
            {
                MessageBox.Show("Mã hoá đơn phải là kiểu số và không được để trống !");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int _soLuong))
            {
                MessageBox.Show("Số lượng phải là kiểu số và không được để trống !");
                return;
            }

            SanPham sp = cbTenSanPham.SelectedItem as SanPham;
            
            if (sp != null)
            {
                if (sp.SoLuong - _soLuong < 0)
                {
                    MessageBox.Show(string.Format("Sản phẩm này đã hết hàng, tồn kho chỉ còn giới hạn {0} sản phẩm ! Vui lòng chọn sản phẩm khác !", sp.SoLuong));
                    return;

                } 
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm !");
                return;
            }  

            try
            {
                var hoadon = new HoaDon();


                hoadon.MaHD = int.Parse(txtMaHoaDon.Text);
                hoadon.MaNV = int.Parse(cbTenNhanVien.SelectedValue.ToString());
                hoadon.MaKH = int.Parse(cbTenKhachHang.SelectedValue.ToString());
                hoadon.NgayMua = dtpNgayLap.Value;

                hoadon.MaSP = int.Parse(cbTenSanPham.SelectedValue.ToString());
                hoadon.SoLuongBan = int.Parse(txtSoLuong.Text);
                hoadon.GiaBan = decimal.Parse(txtGiaBan.Text);
                

                if ((await HoaDonDAO.Instance.DanhSachHoaDon(null)).Find(x => x.MaHD == hoadon.MaHD) == null)
                    result = HoaDonDAO.Instance.ThemHoaDon(hoadon);
                else
                    result = HoaDonDAO.Instance.SuaHoaDon(hoadon);

                AfterCommit(result);
            }
            catch
            {
                MessageBoxUtil.ShowMessageBox("Bạn có chắc xuất hóa đơn này", MessageBoxType.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn xoá?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
                {
                    AfterCommit(HoaDonDAO.Instance.XoaHoaDon(Int32.Parse(txtMaHoaDon.Text), Int32.Parse(cbTenSanPham.SelectedValue.ToString())));
                }
            }
            catch
            {
                MessageBoxUtil.ShowMessageBox("Hệ thống tạm thời gián đoạn. Vui lòng thử lại sau", MessageBoxType.Error);
            }
        }

        private void AfterCommit(Result result)
        {
            if (result.IsSuccessed)
            {
                MessageBoxUtil.ShowMessageBox(result.Message, MessageBoxType.Information);
                _ = LoadXuatHoaDon();
            }
            else if (result.IsSuccessed == false)
                MessageBoxUtil.ShowMessageBox(result.Message, MessageBoxType.Error);
        }

        private async void btnTimKiem_Click(object sender, EventArgs e) => await LoadXuatHoaDon(txtTimKiem.Text);

        private void dtgvCTHD_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _row = this.dtgvCTHD.Rows[e.RowIndex];

                SetDefaultValue(_row);
            }
        }

        private void SetDefaultValue(DataGridViewRow _row)
        {
            txtMaHoaDon.Text = _row.Cells["MaHD"].Value.ToString();

            cbTenNhanVien.SelectedValue = int.Parse(_row.Cells["MaNV"].Value.ToString());
            cbTenNhanVien.Text = _row.Cells["TenNV"].Value.ToString();

            cbTenKhachHang.SelectedValue = int.Parse(_row.Cells["MaKH"].Value.ToString());
            cbTenKhachHang.Text = _row.Cells["TenKH"].Value.ToString();

            cbTenSanPham.SelectedValue = int.Parse(_row.Cells["MaSP"].Value.ToString());
            cbTenSanPham.Text = _row.Cells["TenSP"].Value.ToString();

            txtSoLuong.Text = _row.Cells["SoLuongBan"].Value.ToString();
            txtGiaBan.Text = _row.Cells["GiaBan"].Value.ToString();
            dtpNgayLap.Value = DateTime.Parse(_row.Cells["NgayMua"].Value.ToString());
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            if (dtgvCTHD.Rows.Count > 0)
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "XuatHoaDon" + DateTime.Now.ToString("ddMMyyyy") + ".pdf";
                bool fileError = false;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    if (File.Exists(sfd.FileName))
                    {
                        try
                        {
                            File.Delete(sfd.FileName);
                        }
                        catch (IOException ex)
                        {
                            fileError = true;
                            MessageBox.Show("It wasn't possible to write the data to the disk." + ex.Message);
                        }
                    }

                    if (!fileError)
                    {
                        try
                        {
                            // Tạo bảng PDF
                            PdfPTable pdfTable = new PdfPTable(dtgvCTHD.Columns.Count);
                            pdfTable.DefaultCell.Padding = 3;
                            pdfTable.WidthPercentage = 100;
                            pdfTable.HorizontalAlignment = Element.ALIGN_LEFT;

                            // Mở file stream để xuất ra PDF
                            using (FileStream stream = new FileStream(sfd.FileName, FileMode.Create))
                            {
                                Document pdfDoc = new Document(PageSize.A4, 10f, 20f, 20f, 10f);
                                PdfWriter.GetInstance(pdfDoc, stream);
                                pdfDoc.Open();

                                // Thêm tiêu đề "HÓA ĐƠN THANH TOÁN" với font chuẩn
                                Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                                Paragraph title = new Paragraph("HOA DON THANH TOAN", titleFont);
                                title.Alignment = Element.ALIGN_CENTER;
                                pdfDoc.Add(title);

                                // Thêm khoảng trắng giữa tiêu đề và bảng
                                pdfDoc.Add(new Paragraph("\n"));

                                // Thêm bảng dữ liệu từ DataGridView
                                foreach (DataGridViewColumn column in dtgvCTHD.Columns)
                                {
                                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText));
                                    pdfTable.AddCell(cell);
                                }

                                foreach (DataGridViewRow row in dtgvCTHD.Rows)
                                {
                                    foreach (DataGridViewCell cell in row.Cells)
                                    {
                                        pdfTable.AddCell(cell.Value.ToString());
                                    }
                                }

                                // Thêm bảng vào PDF
                                pdfDoc.Add(pdfTable);

                                pdfDoc.Close();
                                stream.Close();
                            }

                            MessageBox.Show("Xuất dữ liệu hoá đơn thành công");
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error :" + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Không có dữ liệu xuất");
            }
        }

        private async void cbTenSanPham_DropDownClosed(object sender, EventArgs e)
        {
            var product = await SanPhamDAO.Instance.LaySanPhamTheoMaSP(int.Parse(cbTenSanPham.SelectedValue.ToString()));
            txtGiaBan.Text = product.GiaBan.ToString();
        }
    }

}
