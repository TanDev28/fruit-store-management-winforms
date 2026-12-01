using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public static class DataProvider
	{
		static string strChuoiKetNoi = "Data Source =.; Initial Catalog=QLCHTraiCay; Integrated Security = True;";

		public static SqlConnection TaoKetNoi()
		{
			SqlConnection conn = new SqlConnection(strChuoiKetNoi);
			conn.Open();
			return conn;
		}

		public static SqlDataReader TruyVan(string strTruyVan, SqlConnection conn)
		{
			try
			{
				SqlCommand com = new SqlCommand(strTruyVan, conn);
				SqlDataReader dr = com.ExecuteReader();
				return dr;
			}
			catch (Exception ex)
			{
				throw new Exception("Có lỗi xảy ra: " + ex.Message);
			}
		}

		public static SqlDataReader TruyVan(string strTruyVan, SqlParameter[] pars, SqlConnection conn)
		{
			try
			{
				SqlCommand com = new SqlCommand(strTruyVan, conn);

				// ĐÃ SỬA CHỖ NÀY: Kiểm tra nếu pars không bị null thì mới Add
				if (pars != null)
				{
					com.Parameters.AddRange(pars);
				}

				SqlDataReader dr = com.ExecuteReader();
				return dr;
			}
			catch (Exception ex)
			{
				throw new Exception("Có lỗi xảy ra: " + ex.Message);
			}
		}

		public static bool ThucThi(string strLenh, SqlConnection conn)
		{
			try
			{
				SqlCommand com = new SqlCommand(strLenh, conn);
				int kq = com.ExecuteNonQuery();
				return kq > 0;
			}
			catch (Exception ex)
			{
				throw new Exception("Có lỗi xảy ra: " + ex.Message);
			}
		}

		public static bool ThucThi(string strLenh, SqlParameter[] pars, SqlConnection conn)
		{
			try
			{
				SqlCommand com = new SqlCommand(strLenh, conn);

				// ĐÃ SỬA CHỖ NÀY LUN CHO CHẮC ĂN: Tránh lỗi sau này khi Thêm/Sửa/Xóa
				if (pars != null)
				{
					com.Parameters.AddRange(pars);
				}

				int kq = com.ExecuteNonQuery();
				return kq > 0;
			}
			catch (Exception ex)
			{
				throw new Exception("Có lỗi xảy ra: " + ex.Message);
			}
		}
	}
}