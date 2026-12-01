using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class ThongKeDAO
	{
		// 1. HÀM LẤY DỮ LIỆU CHO BẢNG "DOANH THU"
		public static DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
		{
			DataTable dt = new DataTable();
			string sql = @"
                SELECT 
                    CAST(NgayLap AS DATE) AS Ngay, 
                    COUNT(MaHoaDon) AS SoDonHang, 
                    SUM(TongTien) AS DoanhThu
                FROM HoaDon
                WHERE CAST(NgayLap AS DATE) BETWEEN @tu AND @den
                GROUP BY CAST(NgayLap AS DATE)
                ORDER BY Ngay ASC";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
				cmd.Parameters.AddWithValue("@den", denNgay.Date);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				da.Fill(dt);
			}
			finally
			{
				conn.Close(); // Tự tay đóng kết nối cho chuẩn bài học
			}

			return dt;
		}

		// 2. HÀM LẤY DỮ LIỆU CHO BẢNG "BÁN CHẠY"
		public static DataTable LayTopBanChay(DateTime tuNgay, DateTime denNgay)
		{
			DataTable dt = new DataTable();
			string sql = @"
                SELECT 
                    tc.TenTraiCay, 
                    SUM(ct.SoLuong) AS TongSoLuong, 
                    SUM(ct.SoLuong * ct.GiaBan) AS TongTien
                FROM ChiTietHoaDon ct
                JOIN TraiCay tc ON ct.MaTraiCay = tc.MaTraiCay
                JOIN HoaDon hd ON ct.MaHoaDon = hd.MaHoaDon
                WHERE CAST(hd.NgayLap AS DATE) BETWEEN @tu AND @den
                GROUP BY tc.TenTraiCay
                ORDER BY TongSoLuong DESC";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
				cmd.Parameters.AddWithValue("@den", denNgay.Date);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				da.Fill(dt);
			}
			finally
			{
				conn.Close();
			}

			return dt;
		}

		// ==========================================
		// 3 CÁI HÀM NHỎ ĐỂ LẤY SỐ CHO 3 CÁI CARD
		// ==========================================

		public static double LayTongDoanhThu(DateTime tuNgay, DateTime denNgay)
		{
			double kq = 0;
			string sql = "SELECT SUM(TongTien) FROM HoaDon WHERE CAST(NgayLap AS DATE) BETWEEN @tu AND @den";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
				cmd.Parameters.AddWithValue("@den", denNgay.Date);

				object result = cmd.ExecuteScalar();
				if (result != DBNull.Value && result != null)
				{
					kq = Convert.ToDouble(result);
				}
			}
			finally
			{
				conn.Close();
			}
			return kq;
		}

		public static int LayTongSoDon(DateTime tuNgay, DateTime denNgay)
		{
			int kq = 0;
			string sql = "SELECT COUNT(MaHoaDon) FROM HoaDon WHERE CAST(NgayLap AS DATE) BETWEEN @tu AND @den";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
				cmd.Parameters.AddWithValue("@den", denNgay.Date);

				object result = cmd.ExecuteScalar();
				if (result != DBNull.Value && result != null)
				{
					kq = Convert.ToInt32(result);
				}
			}
			finally
			{
				conn.Close();
			}
			return kq;
		}

		public static string LayMonBanChayNhat(DateTime tuNgay, DateTime denNgay)
		{
			string kq = "---";
			string sql = @"
                SELECT TOP 1 tc.TenTraiCay
                FROM ChiTietHoaDon ct
                JOIN TraiCay tc ON ct.MaTraiCay = tc.MaTraiCay
                JOIN HoaDon hd ON ct.MaHoaDon = hd.MaHoaDon
                WHERE CAST(hd.NgayLap AS DATE) BETWEEN @tu AND @den
                GROUP BY tc.TenTraiCay
                ORDER BY SUM(ct.SoLuong) DESC";

			SqlConnection conn = DataProvider.TaoKetNoi();
			try
			{
				SqlCommand cmd = new SqlCommand(sql, conn);
				cmd.Parameters.AddWithValue("@tu", tuNgay.Date);
				cmd.Parameters.AddWithValue("@den", denNgay.Date);

				object result = cmd.ExecuteScalar();
				if (result != null)
				{
					kq = result.ToString();
				}
			}
			finally
			{
				conn.Close();
			}
			return kq;
		}
	}
}
