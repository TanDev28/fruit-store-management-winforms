using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QLCuaHangBanTraiCayDAO
{
	public class TraiCayDAO
	{
		// 1. LẤY DANH SÁCH TRÁI CÂY (Chỉ lấy những món Đang kinh doanh - TrangThai = 1, hoặc lấy hết tùy bạn)
		public static List<TraiCayDTO> LayDanhSachTraiCay(bool layTatCa = false)
		{
			List<TraiCayDTO> lstTraiCay = new List<TraiCayDTO>();
			SqlConnection conn = DataProvider.TaoKetNoi();

			try
			{
				// Nếu layTatCa = true thì lấy hết, nếu false thì chỉ lấy trái cây đang bán
				string sql = layTatCa ? "SELECT * FROM TraiCay" : "SELECT * FROM TraiCay WHERE TrangThai = 1";

				SqlDataReader dr = DataProvider.TruyVan(sql, null, conn);

				while (dr.Read())
				{
					TraiCayDTO tc = new TraiCayDTO();
					tc.MaTraiCay = Convert.ToInt32(dr["MaTraiCay"]);
					tc.TenTraiCay = dr["TenTraiCay"].ToString();

					// Xử lý cẩn thận các cột có thể NULL trong SQL (MaLoai, HanSuDung, HinhAnh,...)
					tc.MaLoai = dr["MaLoai"] != DBNull.Value ? Convert.ToInt32(dr["MaLoai"]) : 0;
					tc.GiaBan = Convert.ToSingle(dr["GiaBan"]);
					tc.SoLuongTon = dr["SoLuongTon"] != DBNull.Value ? Convert.ToInt32(dr["SoLuongTon"]) : 0;
					tc.DonViTinh = dr["DonViTinh"].ToString();
					tc.XuatXu = dr["XuatXu"].ToString();
					tc.HanSuDung = dr["HanSuDung"] != DBNull.Value ? Convert.ToDateTime(dr["HanSuDung"]) : DateTime.MinValue;
					tc.HinhAnh = dr["HinhAnh"].ToString();
					tc.TrangThai = dr["TrangThai"] != DBNull.Value ? Convert.ToBoolean(dr["TrangThai"]) : true;

					lstTraiCay.Add(tc);
				}
				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi lấy danh sách Trái cây: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
			return lstTraiCay;
		}

		// 2. THÊM TRÁI CÂY MỚI (Bỏ qua MaTraiCay vì là IDENTITY)
		public static bool ThemTraiCay(TraiCayDTO tc)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				string sql = @"INSERT INTO TraiCay (TenTraiCay, MaLoai, GiaBan, SoLuongTon, DonViTinh, XuatXu, HanSuDung, HinhAnh, TrangThai) 
                               VALUES (@ten, @maLoai, @gia, @sl, @dvt, @xx, @hsd, @hinh, @trangThai)";

				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@ten", tc.TenTraiCay);
				cmd.Parameters.AddWithValue("@maLoai", tc.MaLoai);
				cmd.Parameters.AddWithValue("@gia", tc.GiaBan);
				cmd.Parameters.AddWithValue("@sl", tc.SoLuongTon); // Mặc định trong SQL là 0, nhưng cứ truyền vào
				cmd.Parameters.AddWithValue("@dvt", tc.DonViTinh ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@xx", tc.XuatXu ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@hsd", tc.HanSuDung == DateTime.MinValue ? (object)DBNull.Value : tc.HanSuDung);
				cmd.Parameters.AddWithValue("@hinh", tc.HinhAnh ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@trangThai", tc.TrangThai);

				int result = cmd.ExecuteNonQuery();
				return result > 0;
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi thêm trái cây: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
		}

		// 3. SỬA THÔNG TIN TRÁI CÂY (Dựa vào MaTraiCay)
		public static bool SuaTraiCay(TraiCayDTO tc)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				string sql = @"UPDATE TraiCay 
                               SET TenTraiCay = @ten, MaLoai = @maLoai, GiaBan = @gia, SoLuongTon = @sl, 
                                   DonViTinh = @dvt, XuatXu = @xx, HanSuDung = @hsd, HinhAnh = @hinh, TrangThai = @trangThai
                               WHERE MaTraiCay = @ma";

				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@ma", tc.MaTraiCay);
				cmd.Parameters.AddWithValue("@ten", tc.TenTraiCay);
				cmd.Parameters.AddWithValue("@maLoai", tc.MaLoai);
				cmd.Parameters.AddWithValue("@gia", tc.GiaBan);
				cmd.Parameters.AddWithValue("@sl", tc.SoLuongTon);
				cmd.Parameters.AddWithValue("@dvt", tc.DonViTinh ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@xx", tc.XuatXu ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@hsd", tc.HanSuDung == DateTime.MinValue ? (object)DBNull.Value : tc.HanSuDung);
				cmd.Parameters.AddWithValue("@hinh", tc.HinhAnh ?? (object)DBNull.Value);
				cmd.Parameters.AddWithValue("@trangThai", tc.TrangThai);

				int result = cmd.ExecuteNonQuery();
				return result > 0;
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi cập nhật trái cây: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
		}

		// 4. CẬP NHẬT TRẠNG THÁI (Ngừng bán / Bán lại) thay vì lệnh DELETE
		public static bool ThayDoiTrangThai(int maTraiCay, bool trangThaiMoi)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				string sql = "UPDATE TraiCay SET TrangThai = @trangThai WHERE MaTraiCay = @ma";
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@ma", maTraiCay);
				cmd.Parameters.AddWithValue("@trangThai", trangThaiMoi);

				int result = cmd.ExecuteNonQuery();
				return result > 0;
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi đổi trạng thái trái cây: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
		}

		// Hàm lấy mã tiếp theo
		public static int LayMaTiepTheo()
		{
			// Hàm ISNULL để đề phòng trường hợp bảng chưa có trái cây nào thì nó lấy số 0 + 1 = 1
			string sql = "SELECT ISNULL(MAX(MaTraiCay), 0) + 1 FROM TraiCay";

			using (SqlConnection conn = DataProvider.TaoKetNoi()) // Gọi class DataProvider của Tân
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				int maTiepTheo = (int)cmd.ExecuteScalar();
				return maTiepTheo;
			}
		}

		// 5. TÌM KIẾM TRÁI CÂY (Theo tên hoặc xuất xứ)
		public static List<TraiCayDTO> TimKiem(string tuKhoa)
		{
			List<TraiCayDTO> lstTraiCay = new List<TraiCayDTO>();
			SqlConnection conn = DataProvider.TaoKetNoi();

			try
			{
				// Câu lệnh LIKE dùng để tìm gần đúng
				string sql = "SELECT * FROM TraiCay WHERE TenTraiCay LIKE @tuKhoa OR XuatXu LIKE @tuKhoa";
				SqlCommand cmd = new SqlCommand(sql, conn);

				// Thêm dấu % ở 2 đầu để tìm chữ chứa trong chuỗi (VD: gõ "Xoài" ra "Xoài cát", "Xoài keo")
				cmd.Parameters.AddWithValue("@tuKhoa", "%" + tuKhoa + "%");

				SqlDataReader dr = cmd.ExecuteReader();

				while (dr.Read())
				{
					TraiCayDTO tc = new TraiCayDTO();
					tc.MaTraiCay = Convert.ToInt32(dr["MaTraiCay"]);
					tc.TenTraiCay = dr["TenTraiCay"].ToString();

					tc.MaLoai = dr["MaLoai"] != DBNull.Value ? Convert.ToInt32(dr["MaLoai"]) : 0;
					tc.GiaBan = Convert.ToSingle(dr["GiaBan"]);
					tc.SoLuongTon = dr["SoLuongTon"] != DBNull.Value ? Convert.ToInt32(dr["SoLuongTon"]) : 0;
					tc.DonViTinh = dr["DonViTinh"].ToString();
					tc.XuatXu = dr["XuatXu"].ToString();
					tc.HanSuDung = dr["HanSuDung"] != DBNull.Value ? Convert.ToDateTime(dr["HanSuDung"]) : DateTime.MinValue;
					tc.HinhAnh = dr["HinhAnh"].ToString();
					tc.TrangThai = dr["TrangThai"] != DBNull.Value ? Convert.ToBoolean(dr["TrangThai"]) : true;

					lstTraiCay.Add(tc);
				}
				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi tìm kiếm Trái cây: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
			return lstTraiCay;
		}

	}
}