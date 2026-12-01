using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class ChiTietPhieuNhapBUS
	{
		// Hàm này sẽ gọi xuống DAO để lấy danh sách trái cây theo Mã Phiếu
		public static List<ChiTietPhieuNhapDTO> LayChiTietTheoMaPhieu(string maPN)
		{
			return ChiTietPhieuNhapDAO.LayChiTietTheoMaPhieu(maPN);
		}
	}
}
