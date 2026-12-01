using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class ChiTietPhieuNhapDAO
	{
		public static List<ChiTietPhieuNhapDTO> LayChiTietTheoMaPhieu(string maPN)
		{
			List<ChiTietPhieuNhapDTO> ds = new List<ChiTietPhieuNhapDTO>();

			// Lệnh JOIN 2 bảng để lấy được Tên Trái Cây hiển thị lên màn hình
			string sql = @"
                SELECT ct.*, tc.TenTraiCay 
                FROM ChiTietPhieuNhap ct
                JOIN TraiCay tc ON ct.MaTraiCay = tc.MaTraiCay
                WHERE ct.MaPhieuNhap = @maPN";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@maPN", maPN);

				SqlDataReader dr = cmd.ExecuteReader();
				while (dr.Read())
				{
					ChiTietPhieuNhapDTO ct = new ChiTietPhieuNhapDTO();

					// Gắn dữ liệu từ Database vào DTO
					ct.MaCTPN = Convert.ToInt32(dr["MaCTPN"]);
					ct.MaPhieuNhap = dr["MaPhieuNhap"].ToString();
					ct.MaTraiCay = Convert.ToInt32(dr["MaTraiCay"]);
					ct.SoLuong = Convert.ToInt32(dr["SoLuong"]);
					ct.GiaNhap = Convert.ToDouble(dr["GiaNhap"]);

					// Cột Tên Trái Cây lấy từ phép JOIN
					ct.TenTraiCay = dr["TenTraiCay"].ToString();

					// Lưu ý: Cột ThanhTien Tân đã dùng mũi tên (=>) tính tự động trong file DTO rồi nên ở đây mình không cần gán nữa! Cực nhàn!

					ds.Add(ct);
				}
				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi khi tải chi tiết phiếu nhập: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}

			return ds;
		}
	}
}
