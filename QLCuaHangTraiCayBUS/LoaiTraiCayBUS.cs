using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;

namespace QLCuaHangTraiCayBUS
{
	public class LoaiTraiCayBUS
	{
		// 1. Lấy danh sách
		public static List<LoaiTraiCayDTO> LayDanhSachLoaiTraiCay()
		{
			return LoaiTraiCayDAO.LayDanhSachLoaiTraiCay();
		}

		// 2. Lấy mã mới
		public static int LayMaMoi()
		{
			return LoaiTraiCayDAO.LayMaMoi();
		}

		public static bool ThemLoaiTraiCay(LoaiTraiCayDTO loai)
		{
			if (string.IsNullOrWhiteSpace(loai.TenLoai))
				throw new Exception("Vui lòng nhập tên loại trái cây!");

			return LoaiTraiCayDAO.ThemLoaiTraiCay(loai);
		}

		public static bool SuaLoaiTraiCay(LoaiTraiCayDTO loai)
		{
			if (string.IsNullOrWhiteSpace(loai.TenLoai))
				throw new Exception("Tên loại không được để trống!");

			return LoaiTraiCayDAO.SuaLoaiTraiCay(loai);
		}
	}
}