using System;

namespace QLCuaHangBanTraiCayDTO
{
	public class LoaiTraiCayDTO
	{
		public int MaLoai { get; set; }
		public string TenLoai { get; set; }

		public LoaiTraiCayDTO() { }

		public LoaiTraiCayDTO(int maLoai, string tenLoai)
		{
			this.MaLoai = maLoai;
			this.TenLoai = tenLoai;
		}
	}
}