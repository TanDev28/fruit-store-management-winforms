namespace QLCuaHangBanTraiCayDTO
{
	public class KhachHangDTO
	{
		public int MaKH { get; set; }

		// Thuộc tính hiển thị viết theo kiểu truyền thống
		public string MaKHHienThi
		{
			get
			{
				return "KH" + MaKH.ToString("D5");
			}
		}
		public string TenKH { get; set; }
		public string SoDienThoai { get; set; }
		public string DiaChi { get; set; }

	}
}