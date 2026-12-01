using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class HoaDonDTO
	{
		// Dùng string vì mã của Tân có chữ "HD"
		public string MaHoaDon { get; set; }

		public int MaKH { get; set; }
		public string MaNV { get; set; } // Dựa theo form Trang Chủ, MaNV của Tân là chuỗi
		public DateTime NgayLap { get; set; }
		public double TongTien { get; set; }
		public double ThanhToan { get; set; }
		public string PhuongThucThanhToan { get; set; }

		// Thêm 2 thuộc tính này để lấy tên hiển thị lên bảng Lịch Sử
		public string TenKhachHang { get; set; }
		public string TenNhanVien { get; set; }
	}
}
