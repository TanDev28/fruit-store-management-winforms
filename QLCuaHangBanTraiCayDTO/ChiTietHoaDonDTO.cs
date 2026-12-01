using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class ChiTietHoaDonDTO
	{
		public int MaCTHD { get; set; }

		// Khóa ngoại nối với bảng Hóa Đơn (Phải cùng kiểu string)
		public string MaHoaDon { get; set; }

		public int MaTraiCay { get; set; }
		public int SoLuong { get; set; }
		public float GiaBan { get; set; }

		// Thêm 2 thuộc tính này để lấy tên và tự tính tiền hiển thị lên bảng
		public string TenTraiCay { get; set; }

		public double ThanhTien
		{
			get
			{
				return SoLuong * GiaBan;
			}
		}
	}
}
