using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class PhieuNhapDAO
	{
		public static string LayMaTuDong()
		{
			// Lấy chuỗi YYMMDD (Ví dụ: 260415)
			string ngayThang = DateTime.Now.ToString("yyMMdd");
			string prefix = "PN" + ngayThang;

			string sql = "SELECT MAX(MaPhieuNhap) FROM PhieuNhap WHERE MaPhieuNhap LIKE @prefix + '%'";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@prefix", prefix);
				object result = cmd.ExecuteScalar();

				if (result == DBNull.Value || result == null)
				{
					// Nếu chưa có phiếu nào trong ngày hôm nay
					return prefix + "001";
				}
				else
				{
					// Nếu đã có (VD: PN260415005), lấy 3 số cuối là 005
					string maCu = result.ToString();
					string baSoCuoi = maCu.Substring(maCu.Length - 3);
					int soMoi = int.Parse(baSoCuoi) + 1;

					// Trả về định dạng đủ 3 chữ số (VD: 006)
					return prefix + soMoi.ToString("D3");
				}
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi khi sinh mã phiếu tự động: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
		}

		// Nhớ thêm: using System.Collections.Generic;

		public static bool ThemPhieuNhapVaChiTiet(PhieuNhapDTO pn, List<ChiTietPhieuNhapDTO> lstCTPN)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlTransaction trans = null; // Khai báo Giao dịch

			try
			{
				// Bắt đầu giao dịch
				trans = conn.BeginTransaction();

				// 1. LƯU PHIẾU NHẬP
				string sqlPN = "INSERT INTO PhieuNhap (MaPhieuNhap, MaNCC, MaNV, NgayNhap, TongTien) VALUES (@mapn, @mancc, @manv, @ngay, @tong)";
				SqlCommand cmdPN = new SqlCommand(sqlPN, conn, trans);
				cmdPN.Parameters.AddWithValue("@mapn", pn.MaPhieuNhap);
				cmdPN.Parameters.AddWithValue("@mancc", pn.MaNCC);
				cmdPN.Parameters.AddWithValue("@manv", pn.MaNV);
				cmdPN.Parameters.AddWithValue("@ngay", pn.NgayNhap);
				cmdPN.Parameters.AddWithValue("@tong", pn.TongTien);
				cmdPN.ExecuteNonQuery();

				// 2. LƯU CHI TIẾT VÀ CẬP NHẬT TỒN KHO
				foreach (var item in lstCTPN)
				{
					// Lệnh 1: Thêm vào bảng ChiTietPhieuNhap
					string sqlCT = "INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaTraiCay, SoLuong, GiaNhap) VALUES (@mapn, @matc, @sl, @gia)";
					SqlCommand cmdCT = new SqlCommand(sqlCT, conn, trans);
					cmdCT.Parameters.AddWithValue("@mapn", pn.MaPhieuNhap);
					cmdCT.Parameters.AddWithValue("@matc", item.MaTraiCay);
					cmdCT.Parameters.AddWithValue("@sl", item.SoLuong);
					cmdCT.Parameters.AddWithValue("@gia", item.GiaNhap);
					cmdCT.ExecuteNonQuery();

					// Lệnh 2: Cộng dồn số lượng vào bảng TraiCay
					string sqlTon = "UPDATE TraiCay SET SoLuongTon = SoLuongTon + @sl WHERE MaTraiCay = @matc";
					SqlCommand cmdTon = new SqlCommand(sqlTon, conn, trans);
					cmdTon.Parameters.AddWithValue("@sl", item.SoLuong);
					cmdTon.Parameters.AddWithValue("@matc", item.MaTraiCay);
					cmdTon.ExecuteNonQuery();
				}

				// 3. NẾU LƯU ĐỦ HẾT THÌ XÁC NHẬN (COMMIT)
				trans.Commit();
				return true;
			}
			catch (Exception ex)
			{
				// CÓ LỖI LÀ QUAY XE (ROLLBACK) TRẢ LẠI HIỆN TRẠNG BAN ĐẦU
				if (trans != null) trans.Rollback();
				throw new Exception("Lỗi khi lưu dữ liệu: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}
		}

		public static List<PhieuNhapDTO> LayDanhSachLichSu(DateTime tuNgay, DateTime denNgay)
		{
			List<PhieuNhapDTO> ds = new List<PhieuNhapDTO>();

			// Câu SQL kết nối 3 bảng để lấy Tên NCC và Tên NV
			string sql = @"
							SELECT pn.*, ncc.TenNCC, nv.TenNV 
							FROM PhieuNhap pn
							JOIN NhaCungCap ncc ON pn.MaNCC = ncc.MaNCC
							JOIN NhanVien nv ON pn.MaNV = nv.MaNV
							WHERE CAST(pn.NgayNhap AS DATE) BETWEEN @tu AND @den 
							ORDER BY pn.NgayNhap DESC";

			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
			cmd.Parameters.AddWithValue("@den", denNgay.Date);

			SqlDataReader dr = cmd.ExecuteReader();
			while (dr.Read())
			{
				PhieuNhapDTO pn = new PhieuNhapDTO();
				pn.MaPhieuNhap = dr["MaPhieuNhap"].ToString();
				pn.NgayNhap = (DateTime)dr["NgayNhap"];
				pn.MaNCC = (int)dr["MaNCC"];
				pn.MaNV = dr["MaNV"].ToString();
				pn.TongTien = Convert.ToDouble(dr["TongTien"]);

				// Gán thêm 2 cái Tên vừa lấy được từ JOIN
				pn.TenNCC = dr["TenNCC"].ToString();
				pn.TenNhanVien = dr["TenNV"].ToString(); // Giả sử cột tên trong bảng NhanVien là TenNV

				ds.Add(pn);
			}
			conn.Close();
			return ds;
		}
	}
	
}
