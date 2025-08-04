using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Thethao.DTO
{
    public class SanPham
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public string TenDV { get; set; }
        public string TenLSP { get; set; }
        public string TenNCC { get; set; }
        public int SoLuong { get; set; }
        public DateTime NSX { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal GiaBan { get; set; }
        public decimal GiaNhap { get; set; }
        public int MaDVT { get; set; }
        public int MaLSP { get; set; }
        public int MaNCC { get; set; }
        public string HinhAnh { get; set; }
        public string ThuongHieu    { get; set; }
        public string ThoiGianBaoHanh { get; set; }
        public string KhuyenMai { get; set; }
        public Bitmap HinhAnhImg 
        { 
            get
            {
                if (!string.IsNullOrEmpty(HinhAnh)
                    && File.Exists(HinhAnh)) {
                    return new Bitmap(HinhAnh);
                }

                return null;
            }
        }
    }

    public class SanPhamReq
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int MaDVT { get; set; }
        public int MaLSP { get; set; }
        public int MaNCC { get; set; }
        public int SoLuong { get; set; }
        public DateTime NSX { get; set; }
        public DateTime NgayNhap { get; set; }
        public decimal GiaBan { get; set; }
        public decimal GiaNhap { get; set; }
        public string HinhAnh { get; set; }
        public string ThuongHieu { get; set; }
        public string ThoiGianBaoHanh { get; set; }
        public string KhuyenMai { get; set; }
    }

    public class SanPhamMN
    {
        public int MaSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuong { get; set; }
        public decimal GiaBan { get; set; }
        public decimal GiaNhap { get; set; }
        public string KhuyenMai { get; set; }
    }
}
