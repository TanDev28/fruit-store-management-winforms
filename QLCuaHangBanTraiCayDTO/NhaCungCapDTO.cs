using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class NhaCungCapDTO
	{
		public int MaNCC { get; set; }
		// Format thành NCC001 (D3 là 3 chữ số)
		public string MaNCCHienThi
		{
			get
			{
				return "NCC" + MaNCC.ToString("D3");
			}
		}
		public string TenNCC { get; set; }
		public string SoDienThoai { get; set; }
		public string DiaChi { get; set; }
	}
}
