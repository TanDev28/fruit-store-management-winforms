using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class KhachHangBUS
	{
		public static List<KhachHangDTO> LayDanhSach()
		{
			return KhachHangDAO.LayDanhSach();
		}

		public static bool Them(KhachHangDTO kh)
		{
			if (string.IsNullOrWhiteSpace(kh.TenKH))
				throw new Exception("Vui lòng nhập tên khách hàng!");
			if (string.IsNullOrWhiteSpace(kh.SoDienThoai))
				throw new Exception("Vui lòng nhập số điện thoại để tiện liên lạc!");
			if (kh.SoDienThoai.Length != 10)
				throw new Exception("Số điện thoại phải có đúng 10 chữ số!");
			if (KhachHangDAO.KiemTraTrungSDT(kh.SoDienThoai))
				throw new Exception("Số điện thoại này đã được đăng ký cho khách hàng khác!");
			return KhachHangDAO.Them(kh);
		}

		public static bool Sua(KhachHangDTO kh)
		{
			if (string.IsNullOrWhiteSpace(kh.TenKH))
				throw new Exception("Tên khách hàng không được để trống!");

			// Ép lỗi nếu chưa chọn dòng nào trên DGV mà bấm Sửa (MaKH sẽ bằng 0)
			if (kh.MaKH == 0)
				throw new Exception("Vui lòng chọn khách hàng cần sửa trên bảng!");
			if (kh.SoDienThoai.Length != 10)
				throw new Exception("Số điện thoại phải có đúng 10 chữ số!");
			// CHECK TRÙNG SĐT (Ngoại trừ chính mình)
			if (KhachHangDAO.KiemTraTrungSDT_KhiSua(kh.MaKH, kh.SoDienThoai))
			{
				throw new Exception("Số điện thoại này đã được một khách hàng khác sử dụng!");
			}
			return KhachHangDAO.Sua(kh);
		}

		public static int LayMaTiepTheo()
		{
			return KhachHangDAO.LayMaKHTiepTheo(); // BUS gọi sang DAO
		}

		public static List<KhachHangDTO> TimKiem(string tuKhoa)
		{
			return KhachHangDAO.TimKiem(tuKhoa);
		}

		public static int ThemKhachHang(KhachHangDTO kh)
		{
			if (string.IsNullOrEmpty(kh.TenKH) || string.IsNullOrEmpty(kh.SoDienThoai)) return -1; // Chặn lỗi rỗng
			return KhachHangDAO.ThemKhachHang(kh);
		}
	}
}
