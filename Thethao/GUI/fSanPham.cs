using Thethao.DAO;
using Thethao.DTO;
using Thethao.Enumerates;
using Thethao.Utills;
using Org.BouncyCastle.Bcpg.OpenPgp;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Thethao
{
    public partial class fSanPham : Form
    {
        public fSanPham()
        {
            InitializeComponent();

            InitFromDefault();
        }

        private async void InitFromDefault()
        {

            dtgvSanPham.AutoGenerateColumns = false;
            dtgvSanPham.ReadOnly = true;
            dtgvSanPham.AllowUserToAddRows = false;
            dtgvSanPham.AllowUserToResizeRows = false;
            await LoadSanPham();

            dtgvSanPham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SanPhamBinding();

            NhaCungCapDAO.Instance.ThemDanhSachNhaCungCapVaoComboBox(cbMaNCC);
            
            LoaiSanPhamDAO.Instance.ThemDanhSachLoaiSPVaoComboBox(cbMaLoaiSanPham);

            DonViDAO.Instance.ThemDanhSachDonViVaoComboBox(cbDonVi);
        }

        private async Task LoadSanPham(string keySearch = null) => dtgvSanPham.DataSource = await SanPhamDAO.Instance.DanhSachSanPham(keySearch);

        void SanPhamBinding()
        {
            txtMaSanPham.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "MaSP", true, DataSourceUpdateMode.Never));
            txtTenSanPham.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "TenSP", true, DataSourceUpdateMode.Never));
            cbDonVi.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "MaDVT", true, DataSourceUpdateMode.Never));
            txtSoLuong.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "SoLuong", true, DataSourceUpdateMode.Never));
            txtGiaBan.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "GiaBan", true, DataSourceUpdateMode.Never));
            txtGiaNhap.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "GiaNhap", true, DataSourceUpdateMode.Never));
            dtpNSX.DataBindings.Add(new Binding("Value", dtgvSanPham.DataSource, "NSX", true, DataSourceUpdateMode.Never));
            //dtpHSD.DataBindings.Add(new Binding("Value", dtgvSanPham.DataSource, "HSD", true, DataSourceUpdateMode.Never));
            dtpNgayNhap.DataBindings.Add(new Binding("Value", dtgvSanPham.DataSource, "NgayNhap", true, DataSourceUpdateMode.Never));
            cbMaNCC.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "MaNCC", true, DataSourceUpdateMode.Never));
            cbMaLoaiSanPham.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "MaLSP", true, DataSourceUpdateMode.Never));
            txtThuongHieu.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "ThuongHieu", true, DataSourceUpdateMode.Never));
            txtThoiGianBaoHanh.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "ThoiGianBaoHanh", true, DataSourceUpdateMode.Never));
            txtKhuyenMai.DataBindings.Add(new Binding("Text", dtgvSanPham.DataSource, "KhuyenMai", true, DataSourceUpdateMode.Never));

        }

        private async void btnTao_Click(object sender, EventArgs e)
        {
            var maSp = (await SanPhamDAO.Instance.DanhSachSanPham(null)).Max(m => m.MaSP) + 1;

            txtMaSanPham.Text = maSp.ToString();
            txtTenSanPham.Text = "";
            cbDonVi.Text = "";
            cbMaLoaiSanPham.Text = "";
            cbMaNCC.Text = "";
            txtSoLuong.Text = "";
            dtpNSX.Value = DateTime.Now;
            //dtpHSD.Value = DateTime.Now;
            dtpNgayNhap.Value = DateTime.Now;
            txtGiaNhap.Text = "";
            txtGiaBan.Text = "";
            txtThuongHieu.Text = "";
            txtThoiGianBaoHanh.Text = "";
            txtKhuyenMai.Text = "";
            upLoadedFileName = string.Empty;
            picHinhAnh.Image = null;
        }

        string ogridHinhAnh = string.Empty;
        string upLoadedFileName = string.Empty;

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            var result = new Result();

            try
            {
                var product = new SanPhamReq()
                {
                    MaSP = Int32.Parse(txtMaSanPham.Text),
                    TenSP = txtTenSanPham.Text,
                    MaDVT = Int32.Parse(cbDonVi.SelectedValue.ToString()),
                    MaLSP = Int32.Parse(cbMaLoaiSanPham.SelectedValue.ToString()),
                    MaNCC = Int32.Parse(cbMaNCC.SelectedValue.ToString()),
                    SoLuong = !string.IsNullOrWhiteSpace(txtSoLuong.Text) ? Int32.Parse(txtSoLuong.Text) : 0,
                    NSX = dtpNSX.Value,
                    NgayNhap = dtpNgayNhap.Value,
                    GiaNhap = !string.IsNullOrWhiteSpace(txtGiaNhap.Text) ? decimal.Parse(txtGiaNhap.Text) : 0,
                    GiaBan = !string.IsNullOrWhiteSpace(txtGiaBan.Text) ? decimal.Parse(txtGiaBan.Text) : 0,
                    HinhAnh = !string.IsNullOrWhiteSpace(upLoadedFileName) ? upLoadedFileName : ogridHinhAnh,
                    ThuongHieu = txtThuongHieu.Text,
                    ThoiGianBaoHanh = txtThoiGianBaoHanh.Text,
                    KhuyenMai = txtKhuyenMai.Text
                };

                if ((await SanPhamDAO.Instance.DanhSachSanPham(null)).Find(x => x.MaSP == product.MaSP) == null)
                    result = SanPhamDAO.Instance.ThemSanPham(product);
                else
                    result = SanPhamDAO.Instance.SuaSanPham(product);

                AfterCommit(result);
            }
            catch (Exception ex)
            {
                MessageBoxUtil.ShowMessageBox("Hệ thống tạm thời gián đoạn. Vui lòng thử lại sau", MessageBoxType.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (DialogResult.Yes == MessageBox.Show("Bạn có chắc chắn muốn xoá?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
                {
                    int MaSP = Int32.Parse(txtMaSanPham.Text);

                    AfterCommit(SanPhamDAO.Instance.XoaSanPham(MaSP));
                }
            }
            catch (Exception ex)
            {
                MessageBoxUtil.ShowMessageBox("Hệ thống tạm thời gián đoạn. Vui lòng thử lại sau", MessageBoxType.Error);
            }
        }

        private void AfterCommit(Result result)
        {
            if (result.IsSuccessed)
            {
                MessageBoxUtil.ShowMessageBox(result.Message, MessageBoxType.Information);
                _ =LoadSanPham();
            }
            else if (result.IsSuccessed == false)
                MessageBoxUtil.ShowMessageBox(result.Message, MessageBoxType.Error);
        }

        private async void btnTimKiem_Click(object sender, EventArgs e) => await LoadSanPham(txtTimKiem.Text);

        private void dtgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !dtgvSanPham.CurrentRow.IsNewRow)
            {
                SanPham row = this.dtgvSanPham.CurrentRow.DataBoundItem as SanPham;
                
                if (row == null)
                    return;
                
                txtMaSanPham.Text = row.MaSP.ToString();
                txtTenSanPham.Text = row.TenSP;

                cbDonVi.SelectedValue = row.MaDVT;
                cbDonVi.SelectedText = row.TenDV;

                cbMaLoaiSanPham.SelectedValue = row.MaLSP;
                cbMaLoaiSanPham.SelectedText = row.TenLSP;

                cbMaNCC.SelectedValue = row.MaNCC;
                cbMaNCC.SelectedText = row.TenNCC;

                txtSoLuong.Text = row.SoLuong.ToString();
                dtpNSX.Value = row.NSX;
                //dtpHSD.Value = DateTime.Parse(row.Cells["HSD"].Value.ToString());
                dtpNgayNhap.Value = row.NgayNhap;
                txtGiaNhap.Text = row.GiaNhap.ToString("#,###");
                txtGiaBan.Text = row.GiaBan.ToString("#,###");
                ogridHinhAnh = row.HinhAnh?.ToString() ?? string.Empty;
                if (!string.IsNullOrEmpty(ogridHinhAnh) && File.Exists(ogridHinhAnh))
                {
                    picHinhAnh.Image = Image.FromFile(Path.Combine(ogridHinhAnh));
                }
                else
                    picHinhAnh.Image = null;
                upLoadedFileName = string.Empty;
                txtThuongHieu.Text = row.ThuongHieu?.ToString() ?? string.Empty;
                txtThoiGianBaoHanh.Text = row.ThoiGianBaoHanh?.ToString() ?? string.Empty;
                txtKhuyenMai.Text = row.KhuyenMai?.ToString() ?? string.Empty;
            }
        }

        static string[] imageExtensions = {
            ".PNG", ".JPG", ".JPEG", ".BMP" //etc
        };

        static bool IsImageFile(string path)
        {
            return -1 != Array.IndexOf(imageExtensions, Path.GetExtension(path).ToUpperInvariant());
        }

        private void btnChonHinh_Click(object sender, EventArgs e)
        {
            OpenFileDialog res = new OpenFileDialog();

            StringBuilder sb = new StringBuilder();

            foreach (var str in imageExtensions)
            {
                sb.Append("*" + str.ToLowerInvariant() + ";");
            }

            res.Filter = "Pictures" + "|" + sb.ToString();
            res.CheckFileExists = true;

            //When the user select the file
            if (res.ShowDialog() != DialogResult.OK)
                return;

            //Get the file's path
            var filePath = res.FileName;

            if (!(IsImageFile(filePath)))
                return;

            // Tạo thư mục chứa tập tin tương ứng với người dùng

            if (!Directory.Exists("Upload"))
            {
                Directory.CreateDirectory("Upload");
            }


            string saveFilePath = Path.Combine("Upload"
                , Guid.NewGuid().ToString() + Path.GetExtension(filePath).ToLowerInvariant());

            if (!File.Exists(saveFilePath))
            {
                File.Copy(filePath, saveFilePath);
            }

            upLoadedFileName = saveFilePath;
            picHinhAnh.Image = Image.FromFile(saveFilePath);
        }

        private void dtgvSanPham_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            //foreach (DataGridViewRow row in dtgvSanPham.Rows)
            //{
            //    SanPham r = row.DataBoundItem as SanPham;

            //    if (r == null)
            //        return;
                
            //    ((DataGridViewImageCell)row.Cells["colHinhAnhImg"])
            //       .Value = r.HinhAnhImg;
            //}
        }
    }
}
