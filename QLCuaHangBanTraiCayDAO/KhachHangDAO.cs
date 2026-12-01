using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class KhachHangDAO
	{
		public static List<KhachHangDTO> LayDanhSach()
		{
			List<KhachHangDTO> ds = new List<KhachHangDTO>();
			string sql = "SELECT * FROM KhachHang";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlDataReader dr = DataProvider.TruyVan(sql, conn);
			while (dr.Read())
			{
				KhachHangDTO kh = new KhachHangDTO();
				kh.MaKH = (int)dr["MaKH"]; // Ép kiểu int vì trong SQL là int
				kh.TenKH = dr["TenKH"].ToString();
				kh.SoDienThoai = dr["SoDienThoai"].ToString();
				kh.DiaChi = dr["DiaChi"].ToString();
				ds.Add(kh);
			}
			conn.Close();
			return ds;
		}

		// CHÚ Ý: Mã tự tăng nên bỏ cột MaKH ra khỏi câu INSERT
		public static bool Them(KhachHangDTO kh)
		{
			string sql = "INSERT INTO KhachHang (TenKH, SoDienThoai, DiaChi) VALUES (@ten, @sdt, @dc)";
			SqlParameter[] pars = {
				new SqlParameter("@ten", kh.TenKH),
				new SqlParameter("@sdt", kh.SoDienThoai),
				new SqlParameter("@dc", kh.DiaChi)
			};
			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}

		// Hàm Sửa thì VẪN PHẢI CÓ Mã để làm điều kiện WHERE
		public static bool Sua(KhachHangDTO kh)
		{
			string sql = "UPDATE KhachHang SET TenKH=@ten, SoDienThoai=@sdt, DiaChi=@dc WHERE MaKH=@ma";
			SqlParameter[] pars = {
				new SqlParameter("@ma", kh.MaKH),
				new SqlParameter("@ten", kh.TenKH),
				new SqlParameter("@sdt", kh.SoDienThoai),
				new SqlParameter("@dc", kh.DiaChi)
			};
			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}

		// Hàm dự đoán Mã Khách Hàng tiếp theo sẽ được cấp
		public static int LayMaKHTiepTheo()
		{
			// ISNULL(MAX(MaKH), 0) nghĩa là: Nếu bảng chưa có ai, lấy số 0. Xong cộng 1 là ra mã 1.
			string sql = "SELECT ISNULL(MAX(MaKH), 0) + 1 FROM KhachHang";

			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);

			// ExecuteScalar dùng để lấy 1 giá trị duy nhất (ở đây là con số MAX+1)
			int maTiepTheo = (int)cmd.ExecuteScalar();
			conn.Close();

			return maTiepTheo;
		}

		public static bool KiemTraTrungSDT(string sdt)
		{
			string sql = "SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = @sdt";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@sdt", sdt);
			int count = (int)cmd.ExecuteScalar();
			conn.Close();
			return count > 0;
		}

		public static bool KiemTraTrungSDT_KhiSua(int maKH, string sdt)
		{
			// Đếm xem có ai dùng SĐT này mà có Mã KH khác với Mã mình đang sửa không
			string sql = "SELECT COUNT(*) FROM KhachHang WHERE SoDienThoai = @sdt AND MaKH != @ma";

			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@sdt", sdt);
			cmd.Parameters.AddWithValue("@ma", maKH);

			int count = (int)cmd.ExecuteScalar();
			conn.Close();

			return count > 0;
		}

		public static List<KhachHangDTO> TimKiem(string tuKhoa)
		{
			List<KhachHangDTO> lst = new List<KhachHangDTO>();
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				// Tìm theo tên HOẶC số điện thoại
				string sql = "SELECT * FROM KhachHang WHERE TenKH LIKE @tuKhoa OR SoDienThoai LIKE @tuKhoa";
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

				SqlDataReader dr = cmd.ExecuteReader();
				while (dr.Read())
				{
					KhachHangDTO kh = new KhachHangDTO();
					kh.MaKH = Convert.ToInt32(dr["MaKH"]);
					kh.TenKH = dr["TenKH"].ToString();
					kh.SoDienThoai = dr["SoDienThoai"].ToString();
					kh.DiaChi = dr["DiaChi"].ToString();

					lst.Add(kh);
				}
				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi tìm kiếm Khách hàng: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
			return lst;
		}

		public static int ThemKhachHang(KhachHangDTO kh)
		{
			string sql = "INSERT INTO KhachHang (TenKH, SoDienThoai, DiaChi) OUTPUT INSERTED.MaKH VALUES (@Ten, @SDT, @DC)";

			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@Ten", kh.TenKH);
			cmd.Parameters.AddWithValue("@SDT", kh.SoDienThoai);
			cmd.Parameters.AddWithValue("@DC", string.IsNullOrEmpty(kh.DiaChi) ? "" : kh.DiaChi);

			if (conn.State == ConnectionState.Closed)
			{
				conn.Open();
			}

			int maMoi = (int)cmd.ExecuteScalar();

			conn.Close(); // Xong việc thì đóng kết nối

			return maMoi;
		}
	}
}
