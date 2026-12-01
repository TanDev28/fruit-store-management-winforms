using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class ChiTietHoaDonDAO
	{
		public static List<ChiTietHoaDonDTO> LayChiTietTheoMaHoaDon(string maHD)
		{
			List<ChiTietHoaDonDTO> ds = new List<ChiTietHoaDonDTO>();

			// Lệnh JOIN để moi tên trái cây lên
			string sql = @"
                SELECT ct.*, tc.TenTraiCay 
                FROM ChiTietHoaDon ct
                JOIN TraiCay tc ON ct.MaTraiCay = tc.MaTraiCay
                WHERE ct.MaHoaDon = @maHD";

			using (SqlConnection conn = DataProvider.TaoKetNoi())
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@maHD", maHD);

				SqlDataReader dr = cmd.ExecuteReader();
				while (dr.Read())
				{
					ChiTietHoaDonDTO ct = new ChiTietHoaDonDTO();
					ct.MaCTHD = Convert.ToInt32(dr["MaCTHD"]);
					ct.MaHoaDon = dr["MaHoaDon"].ToString();
					ct.MaTraiCay = Convert.ToInt32(dr["MaTraiCay"]);
					ct.SoLuong = Convert.ToInt32(dr["SoLuong"]);
					ct.GiaBan = (float)Convert.ToDouble(dr["GiaBan"]);
					ct.TenTraiCay = dr["TenTraiCay"].ToString(); // Lấy từ JOIN

					ds.Add(ct);
				}
			}
			return ds;
		}
	}
}
