using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class HoaDonBUS
	{
		// 1. Hàm đếm số hóa đơn trong ngày để làm mã tự động
		public static int LaySoHoaDonTrongNgay(string ngayThangNam)
		{
			return HoaDonDAO.LaySoHoaDonTrongNgay(ngayThangNam);
		}

		// 2. Hàm gọi xuống DAO để lưu dữ liệu khi bấm Thanh Toán
		public static bool ChotDonHangThanhCong(HoaDonDTO hd, List<ChiTietHoaDonDTO> dsCTHD)
		{
			// Kiểm tra an toàn: Nếu giỏ hàng trống thì không cho lưu
			if (dsCTHD == null || dsCTHD.Count == 0)
			{
				return false;
			}

			// Đẩy xuống DAO xử lý (DAO sẽ dùng Transaction để vừa lưu vừa trừ kho)
			return HoaDonDAO.ChotDonHangThanhCong(hd, dsCTHD);
		}

		public static List<HoaDonDTO> LayDanhSachLichSu(DateTime tuNgay, DateTime denNgay)
		{
			return HoaDonDAO.LayDanhSachLichSu(tuNgay, denNgay);
		}
	}
}
