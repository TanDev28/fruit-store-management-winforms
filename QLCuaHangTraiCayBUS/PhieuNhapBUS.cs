using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class PhieuNhapBUS
	{
		public static string LayMaTuDong()
		{
			return PhieuNhapDAO.LayMaTuDong();
		}

		// Nhớ thêm: using System.Collections.Generic;

		public static bool ThemPhieuNhap(PhieuNhapDTO pn, List<ChiTietPhieuNhapDTO> lstCTPN)
		{
			if (lstCTPN == null || lstCTPN.Count == 0)
				throw new Exception("Giỏ hàng đang trống, không thể lưu phiếu nhập!");

			if (pn.MaNCC <= 0)
				throw new Exception("Vui lòng chọn Nhà Cung Cấp!");

			if (string.IsNullOrEmpty(pn.MaNV))
				throw new Exception("Lỗi: Không tìm thấy thông tin nhân viên lập phiếu!");

			// Nếu ok hết thì gọi DAO
			return PhieuNhapDAO.ThemPhieuNhapVaChiTiet(pn, lstCTPN);
		}

		// =====================================
		// THÊM HÀM NÀY VÀO ĐỂ HẾT LỖI SỐ 1
		public static List<PhieuNhapDTO> LayDanhSachLichSu(DateTime tuNgay, DateTime denNgay)
		{
			// Gọi thẳng xuống DAO
			return PhieuNhapDAO.LayDanhSachLichSu(tuNgay, denNgay);
		}
		// =====================================
	}
}
