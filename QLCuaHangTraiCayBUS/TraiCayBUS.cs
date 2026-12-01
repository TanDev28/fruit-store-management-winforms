using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;

namespace QLCuaHangTraiCayBUS
{
	public class TraiCayBUS
	{
		// 1. Lấy danh sách (BUS chỉ gọi qua DAO, không cần kiểm tra gì thêm)
		public static List<TraiCayDTO> LayDanhSachTraiCay(bool layTatCa = false)
		{
			return TraiCayDAO.LayDanhSachTraiCay(layTatCa);
		}

		// 2. Thêm trái cây
		public static bool ThemTraiCay(TraiCayDTO tc)
		{
			// BẮT LỖI NGHIỆP VỤ (Validation)
			if (string.IsNullOrWhiteSpace(tc.TenTraiCay))
			{
				throw new Exception("Tên trái cây không được để trống!");
			}

			if (tc.GiaBan <= 0)
			{
				throw new Exception("Giá bán phải lớn hơn 0!");
			}

			if (tc.MaLoai <= 0)
			{
				throw new Exception("Vui lòng chọn loại trái cây!");
			}

			// Nếu người dùng nhập số lượng âm, ép về 0 hoặc báo lỗi tùy bạn
			if (tc.SoLuongTon < 0)
			{
				throw new Exception("Số lượng tồn không được là số âm!");
			}

			// Nếu mọi thứ đều OK thì mới gọi DAO để chèn vào SQL
			return TraiCayDAO.ThemTraiCay(tc);
		}

		// 3. Sửa thông tin trái cây
		public static bool SuaTraiCay(TraiCayDTO tc)
		{
			// Vẫn phải bắt lỗi tương tự như khi thêm
			if (tc.MaTraiCay <= 0)
			{
				throw new Exception("Mã trái cây không hợp lệ!");
			}

			if (string.IsNullOrWhiteSpace(tc.TenTraiCay))
			{
				throw new Exception("Tên trái cây không được để trống!");
			}

			if (tc.GiaBan <= 0)
			{
				throw new Exception("Giá bán phải lớn hơn 0!");
			}

			return TraiCayDAO.SuaTraiCay(tc);
		}

		// 4. Thay đổi trạng thái (Ngừng bán / Đang bán)
		public static bool ThayDoiTrangThai(int maTraiCay, bool trangThaiMoi)
		{
			if (maTraiCay <= 0)
			{
				throw new Exception("Vui lòng chọn trái cây cần cập nhật trạng thái!");
			}

			return TraiCayDAO.ThayDoiTrangThai(maTraiCay, trangThaiMoi);
		}

		// 5. Lấy mã trái cây tiếp theo (Dùng cho nút Làm mới)
		public static int LayMaTiepTheo()
		{
			return TraiCayDAO.LayMaTiepTheo();
		}

		public static List<TraiCayDTO> TimKiem(string tuKhoa)
		{
			return TraiCayDAO.TimKiem(tuKhoa);
		}
	}
}