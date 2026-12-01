using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class NhaCungCapBUS
	{
		public static List<NhaCungCapDTO> LayDanhSach()
		{
			return NhaCungCapDAO.LayDanhSach();
		}

		public static bool Them(NhaCungCapDTO ncc)
		{
			if (string.IsNullOrWhiteSpace(ncc.TenNCC))
				throw new Exception("Vui lòng nhập tên nhà cung cấp!");
			if (string.IsNullOrWhiteSpace(ncc.SoDienThoai))
				throw new Exception("Vui lòng nhập số điện thoại để tiện liên lạc!");
			if (ncc.SoDienThoai.Length != 10)
				throw new Exception("Số điện thoại phải có đúng 10 chữ số!");
			if (NhaCungCapDAO.KiemTraTrungSDT(ncc.SoDienThoai))
				throw new Exception("Số điện thoại này đã tồn tại trong hệ thống nhà cung cấp!");
			return NhaCungCapDAO.Them(ncc);
		}

		public static bool Sua(NhaCungCapDTO ncc)
		{
			if (string.IsNullOrWhiteSpace(ncc.TenNCC))
				throw new Exception("Tên nhà cung cấp không được để trống!");
			if (ncc.MaNCC == 0)
				throw new Exception("Vui lòng chọn nhà cung cấp cần sửa trên bảng!");
			if (ncc.SoDienThoai.Length != 10)
				throw new Exception("Số điện thoại phải có đúng 10 chữ số!");
			if (NhaCungCapDAO.KiemTraTrungSDT_KhiSua(ncc.MaNCC, ncc.SoDienThoai))
			{
				throw new Exception("Số điện thoại này đã được một nhà cung cấp khác sử dụng!");
			}
			return NhaCungCapDAO.Sua(ncc);
		}

		public static int LayMaTiepTheo()
		{
			return NhaCungCapDAO.LayMaNCCTiepTheo();
		}
	}
}
