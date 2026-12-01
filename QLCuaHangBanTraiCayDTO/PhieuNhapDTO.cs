using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class PhieuNhapDTO
	{
		public string MaPhieuNhap { get; set; } // Ví dụ: PN260415001
		public int MaNCC { get; set; }
		public string MaNV { get; set; }
		public DateTime NgayNhap { get; set; }
		public double TongTien { get; set; }

		// ==========================================
		// THÊM 2 DÒNG NÀY CHO TAB LỊCH SỬ
		public string TenNCC { get; set; }
		public string TenNhanVien { get; set; }
		// ==========================================
	}
}
