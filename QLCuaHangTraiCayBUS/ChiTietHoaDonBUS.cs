using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class ChiTietHoaDonBUS
	{
		public static List<ChiTietHoaDonDTO> LayChiTietTheoMaHoaDon(string maHD)
		{
			return ChiTietHoaDonDAO.LayChiTietTheoMaHoaDon(maHD);
		}
	}
}
