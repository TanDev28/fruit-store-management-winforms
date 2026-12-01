using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QLCuaHangBanTraiCayDAO
{
	public class LoaiTraiCayDAO
	{
		// Lấy danh sách toàn bộ loại trái cây
		public static List<LoaiTraiCayDTO> LayDanhSachLoaiTraiCay()
		{
			List<LoaiTraiCayDTO> lstLoai = new List<LoaiTraiCayDTO>();
			SqlConnection conn = DataProvider.TaoKetNoi();

			try
			{
				string sql = "SELECT * FROM LoaiTraiCay";
				SqlDataReader dr = DataProvider.TruyVan(sql, null, conn);

				while (dr.Read())
				{
					LoaiTraiCayDTO loai = new LoaiTraiCayDTO();
					loai.MaLoai = Convert.ToInt32(dr["MaLoai"]);
					loai.TenLoai = dr["TenLoai"].ToString();

					lstLoai.Add(loai);
				}
				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi lấy danh sách Loại trái cây: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}

			return lstLoai;
		}

		public static bool SuaLoaiTraiCay(LoaiTraiCayDTO loai)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				string sql = "UPDATE LoaiTraiCay SET TenLoai = @ten WHERE MaLoai = @ma";
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@ten", loai.TenLoai);
				cmd.Parameters.AddWithValue("@ma", loai.MaLoai);
				return cmd.ExecuteNonQuery() > 0;
			}
			catch (Exception ex) { throw new Exception(ex.Message); }
			finally { conn.Close(); }
		}

		public static bool ThemLoaiTraiCay(LoaiTraiCayDTO loai)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				string sql = "INSERT INTO LoaiTraiCay (TenLoai) VALUES (@ten)";
				SqlCommand cmd = new SqlCommand(sql, conn);
				// Lấy tên từ trong đối tượng ra
				cmd.Parameters.AddWithValue("@ten", loai.TenLoai);
				return cmd.ExecuteNonQuery() > 0;
			}
			catch (Exception ex) { throw new Exception(ex.Message); }
			finally { conn.Close(); }
		}

		// Hàm dùng cho nút LÀM MỚI (Tự động lấy mã tiếp theo)
		public static int LayMaMoi()
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				// Tìm mã lớn nhất hiện có và cộng thêm 1. 
				// ISNULL để phòng trường hợp database rỗng thì sẽ bắt đầu từ số 1.
				string sql = "SELECT ISNULL(MAX(MaLoai), 0) + 1 FROM LoaiTraiCay";
				SqlCommand cmd = new SqlCommand(sql, conn);

				return Convert.ToInt32(cmd.ExecuteScalar());
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi lấy mã loại mới: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
		}
	}
}