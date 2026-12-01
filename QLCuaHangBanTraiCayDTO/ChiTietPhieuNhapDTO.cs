using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class ChiTietPhieuNhapDTO
	{
		public int MaCTPN { get; set; }
		public string MaPhieuNhap { get; set; }

		public int MaTraiCay { get; set; } // Vẫn giữ số nguyên để lưu SQL

		// ==========================================
		// THÊM ĐOẠN NÀY ĐỂ HIỂN THỊ ĐẸP TRÊN BẢNG
		public string MaTCHienThi
		{
			get { return "TC" + MaTraiCay.ToString("D3"); }
		}
		// ==========================================

		public int SoLuong { get; set; }
		public double GiaNhap { get; set; }

		public string TenTraiCay { get; set; }
		public double ThanhTien => SoLuong * GiaNhap;
	}
}
