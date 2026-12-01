using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class NhanVienDTO
	{
		// Các thuộc tính cơ bản
		public string MaNV { get; set; }
		public string TenNV { get; set; }
		public string Password { get; set; }
		public string VaiTro { get; set; }
		public string SoDienThoai { get; set; }
		public string DiaChi { get; set; }

		// MỚI: Thêm 2 cột bạn vừa bổ sung vào Database
		public string HinhAnh { get; set; } // Lưu tên file ảnh (ví dụ: "nv01.jpg")
		public bool TrangThai { get; set; } // true: Đang làm, false: Nghỉ việc
	}
}