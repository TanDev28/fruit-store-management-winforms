using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public static class DinhDang
	{
		public static string MaKhachHang(int id)
		{
			return "KH" + id.ToString("D5");
		}

		public static string MaTraiCay(int id)
		{
			return "TC" + id.ToString("D3");
		}

		public static string MaNhaCungCap(int id)
		{
			return "NCC" + id.ToString("D3");
		}
	}
}
