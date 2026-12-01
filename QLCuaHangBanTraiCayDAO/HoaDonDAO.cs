using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class HoaDonDAO
	{
		// 1. Hàm đếm số hóa đơn trong ngày (Để sinh mã tự động)
		public static int LaySoHoaDonTrongNgay(string ngayThangNam)
		{
			string sql = "SELECT COUNT(*) FROM HoaDon WHERE MaHoaDon LIKE 'HD' + @ngay + '%'";
			using (SqlConnection conn = DataProvider.TaoKetNoi())
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@ngay", ngayThangNam);
				return (int)cmd.ExecuteScalar();
			}
		}

		// 2. Hàm Chốt Đơn (Đã sửa lại để dùng Mã Hóa Đơn dạng chuỗi)
		public static bool ChotDonHangThanhCong(HoaDonDTO hd, List<ChiTietHoaDonDTO> dsCTHD)
		{
			using (SqlConnection conn = DataProvider.TaoKetNoi())
			{
				if (conn.State == System.Data.ConnectionState.Closed) conn.Open();
				SqlTransaction trans = conn.BeginTransaction();

				try
				{
					// --- VIỆC 1: LƯU HÓA ĐƠN ---
					// Cột MaHoaDon giờ phải tự truyền vào vì nó là dạng chữ (HD...)
					string sqlHD = @"INSERT INTO HoaDon (MaHoaDon, MaKH, MaNV, NgayLap, TongTien, ThanhToan, PhuongThucThanhToan) 
                                     VALUES (@MaHD, @MaKH, @MaNV, @NgayLap, @TongTien, @ThanhToan, @PTTT)";

					SqlCommand cmdHD = new SqlCommand(sqlHD, conn, trans);
					cmdHD.Parameters.AddWithValue("@MaHD", hd.MaHoaDon); // Truyền trực tiếp mã chữ
					cmdHD.Parameters.AddWithValue("@MaKH", hd.MaKH);
					cmdHD.Parameters.AddWithValue("@MaNV", hd.MaNV);
					cmdHD.Parameters.AddWithValue("@NgayLap", hd.NgayLap);
					cmdHD.Parameters.AddWithValue("@TongTien", hd.TongTien);
					cmdHD.Parameters.AddWithValue("@ThanhToan", hd.ThanhToan);
					cmdHD.Parameters.AddWithValue("@PTTT", hd.PhuongThucThanhToan);

					cmdHD.ExecuteNonQuery();

					// --- VIỆC 2 & 3: LƯU CHI TIẾT VÀ TRỪ TỒN KHO ---
					string sqlCTHD = @"INSERT INTO ChiTietHoaDon (MaHoaDon, MaTraiCay, SoLuong, GiaBan) 
                                       VALUES (@MaHD, @MaTC, @SL, @Gia)";
					string sqlTruKho = @"UPDATE TraiCay 
                                         SET SoLuongTon = SoLuongTon - @SL 
                                         WHERE MaTraiCay = @MaTC";

					foreach (ChiTietHoaDonDTO ct in dsCTHD)
					{
						SqlCommand cmdCT = new SqlCommand(sqlCTHD, conn, trans);
						cmdCT.Parameters.AddWithValue("@MaHD", hd.MaHoaDon); // Lấy mã chữ từ hóa đơn
						cmdCT.Parameters.AddWithValue("@MaTC", ct.MaTraiCay);
						cmdCT.Parameters.AddWithValue("@SL", ct.SoLuong);
						cmdCT.Parameters.AddWithValue("@Gia", ct.GiaBan);
						cmdCT.ExecuteNonQuery();

						SqlCommand cmdKho = new SqlCommand(sqlTruKho, conn, trans);
						cmdKho.Parameters.AddWithValue("@SL", ct.SoLuong);
						cmdKho.Parameters.AddWithValue("@MaTC", ct.MaTraiCay);
						cmdKho.ExecuteNonQuery();
					}

					trans.Commit();
					return true;
				}
				catch (System.Exception ex)
				{
					trans.Rollback();
					throw new System.Exception("Lỗi chốt đơn: " + ex.Message);
				}
			}
		}

		public static List<HoaDonDTO> LayDanhSachLichSu(DateTime tuNgay, DateTime denNgay)
		{
			List<HoaDonDTO> ds = new List<HoaDonDTO>();

			string sql = @"
        SELECT hd.*, kh.TenKH, nv.TenNV 
        FROM HoaDon hd
        JOIN KhachHang kh ON hd.MaKH = kh.MaKH
        JOIN NhanVien nv ON hd.MaNV = nv.MaNV
        WHERE CAST(hd.NgayLap AS DATE) BETWEEN @tu AND @den 
        ORDER BY hd.NgayLap DESC";

			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);

			cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
			cmd.Parameters.AddWithValue("@den", denNgay.Date);

			SqlDataReader dr = cmd.ExecuteReader();

			while (dr.Read())
			{
				HoaDonDTO hd = new HoaDonDTO();
				hd.MaHoaDon = dr["MaHoaDon"].ToString();
				hd.MaKH = Convert.ToInt32(dr["MaKH"]);
				hd.MaNV = dr["MaNV"].ToString();
				hd.NgayLap = (DateTime)dr["NgayLap"];
				hd.TongTien = Convert.ToDouble(dr["TongTien"]);
				hd.ThanhToan = Convert.ToDouble(dr["ThanhToan"]);
				hd.PhuongThucThanhToan = dr["PhuongThucThanhToan"].ToString();

				hd.TenKhachHang = dr["TenKH"].ToString();
				hd.TenNhanVien = dr["TenNV"].ToString();

				ds.Add(hd);
			}

			// QUAN TRỌNG: phải tự đóng
			dr.Close();
			conn.Close();

			return ds;
		}
	}
}
