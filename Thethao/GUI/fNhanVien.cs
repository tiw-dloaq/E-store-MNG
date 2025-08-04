using Thethao.DAO;
using Thethao.DTO;
using Thethao.Enumerates;
using Thethao.Utills;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Thethao
{
    public partial class fNhanVien : Form
    {
        public fNhanVien()
        {
            InitializeComponent();

            InitFromDefault();
        }

        private async void InitFromDefault()
        {
            await LoadNhanVien();

            dtgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            NhanVienBinding();
            //ChucVuDAO.Instance.ThemDanhSachChucVuVaoComboBox(cbTenChucVu1);
        }

        private async Task LoadNhanVien(string tenNV = null) => dtgvNhanVien.DataSource = await NhanVienDAO.Instance.DanhSachNhanVien(tenNV);
       
        void NhanVienBinding()
        {
            txtMaNhanVien.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "MaNV", true, DataSourceUpdateMode.Never));
            txtTenNhanVien.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "TenNV", true, DataSourceUpdateMode.Never));
            cbGioiTinh.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "GioiTinh", true, DataSourceUpdateMode.Never));
            dtpNgaySinh.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "NgaySinh", true, DataSourceUpdateMode.Never));
            txtDiaChi.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "DiaChi", true, DataSourceUpdateMode.Never));
            txtCMND.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "CMND", true, DataSourceUpdateMode.Never));
            txtEmail.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "Email", true, DataSourceUpdateMode.Never));
            txtSoDienThoai.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "SDT", true, DataSourceUpdateMode.Never));
            dtpNgayVaoLam.DataBindings.Add(new Binding("Value", dtgvNhanVien.DataSource, "NgayVaoLam", true, DataSourceUpdateMode.Never));
            //cbTenChucVu1.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "MaCV", true, DataSourceUpdateMode.Never));
            txtChucVu.DataBindings.Add(new Binding("Text", dtgvNhanVien.DataSource, "ChucVu", true, DataSourceUpdateMode.Never));
        }

        private async void btnTao_Click(object sender, EventArgs e)
        {
            var maNV = (await NhanVienDAO.Instance.DanhSachNhanVien(null)).Max(m => m.MaNV) + 1;

            txtMaNhanVien.Text = maNV.ToString();
            txtTenNhanVien.Text = "";
            cbGioiTinh.Text = "";
            dtpNgaySinh.Value = DateTime.Now;
            txtDiaChi.Text = "";
            txtCMND.Text = "";
            txtEmail.Text = "";
            txtSoDienThoai.Text = "";
            dtpNgayVaoLam.Value = DateTime.Now;
            txtChucVu.Text = "";
            //cbTenChucVu1.Text = "";
        }

        private async void btnLuu_Click(object sender, EventArgs e)
        {
            var result = new Result();

            try
            {
                var employee = new NhanVien()
                {
                    MaNV = Int32.Parse(txtMaNhanVien.Text),
                    TenNV = txtTenNhanVien.Text,
                    GioiTinh = cbGioiTinh.Text,
                    NgaySinh = dtpNgaySinh.Value,
                    DiaChi = txtDiaChi.Text,
                    CMND = txtCMND.Text,
                    Email = txtEmail.Text,
                    SDT = txtSoDienThoai.Text,
                    NgayVaoLam = dtpNgayVaoLam.Value,
                    ChucVu = txtChucVu.Text
                    //MaCV = Int32.Parse(cbTenChucVu1.SelectedValue.ToString())
                };

                if ((await NhanVienDAO.Instance.DanhSachNhanVien(null)).Find(x => x.MaNV == employee.MaNV) == null)
                    result = NhanVienDAO.Instance.ThemNhanVien(employee);
                else
                    result = NhanVienDAO.Instance.SuaNhanVien(employee);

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
                    AfterCommit(NhanVienDAO.Instance.XoaNhanVien(Int32.Parse(txtMaNhanVien.Text)));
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
                _ =LoadNhanVien();
            }
            else if (result.IsSuccessed == false)
                MessageBoxUtil.ShowMessageBox(result.Message, MessageBoxType.Error);
        }

        private async void btnTimKiem_Click(object sender, EventArgs e) => await LoadNhanVien(txtTimKiem.Text);

        private void dtgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dtgvNhanVien.Rows[e.RowIndex];

                txtMaNhanVien.Text = row.Cells["MaNV"].Value.ToString();
                txtTenNhanVien.Text = row.Cells["TenNV"].Value.ToString();
                cbGioiTinh.Text = row.Cells["GioiTinh"].Value.ToString();
                dtpNgaySinh.Value = DateTime.Parse(row.Cells["NgaySinh"].Value.ToString());
                txtDiaChi.Text = row.Cells["DiaChi"].Value.ToString();
                txtCMND.Text = row.Cells["CMND"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtSoDienThoai.Text = row.Cells["SDT"].Value.ToString();
                dtpNgayVaoLam.Value = DateTime.Parse(row.Cells["NgayVaoLam"].Value.ToString());
                txtChucVu.Text = row.Cells["ChucVu"].Value?.ToString() ?? string.Empty;

            }
        }

        private void txtDiaChi_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbTenChucVu_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
