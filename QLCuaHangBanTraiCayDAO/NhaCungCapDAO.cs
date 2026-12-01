using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class NhaCungCapDAO
	{
		public static List<NhaCungCapDTO> LayDanhSach()
		{
			List<NhaCungCapDTO> ds = new List<NhaCungCapDTO>();
			string sql = "SELECT * FROM NhaCungCap";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlDataReader dr = DataProvider.TruyVan(sql, conn);
			while (dr.Read())
			{
				NhaCungCapDTO ncc = new NhaCungCapDTO();
				ncc.MaNCC = (int)dr["MaNCC"];
				ncc.TenNCC = dr["TenNCC"].ToString();
				ncc.SoDienThoai = dr["SoDienThoai"].ToString();
				ncc.DiaChi = dr["DiaChi"].ToString();
				ds.Add(ncc);
			}
			conn.Close();
			return ds;
		}

		public static bool Them(NhaCungCapDTO ncc)
		{
			string sql = "INSERT INTO NhaCungCap (TenNCC, SoDienThoai, DiaChi) VALUES (@ten, @sdt, @dc)";
			SqlParameter[] pars = {
				new SqlParameter("@ten", ncc.TenNCC),
				new SqlParameter("@sdt", ncc.SoDienThoai),
				new SqlParameter("@dc", ncc.DiaChi)
			};
			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}

		public static bool Sua(NhaCungCapDTO ncc)
		{
			string sql = "UPDATE NhaCungCap SET TenNCC=@ten, SoDienThoai=@sdt, DiaChi=@dc WHERE MaNCC=@ma";
			SqlParameter[] pars = {
				new SqlParameter("@ma", ncc.MaNCC),
				new SqlParameter("@ten", ncc.TenNCC),
				new SqlParameter("@sdt", ncc.SoDienThoai),
				new SqlParameter("@dc", ncc.DiaChi)
			};
			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}

		public static int LayMaNCCTiepTheo()
		{
			string sql = "SELECT ISNULL(MAX(MaNCC), 0) + 1 FROM NhaCungCap";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);
			int maTiepTheo = (int)cmd.ExecuteScalar();
			conn.Close();
			return maTiepTheo;
		}

		public static bool KiemTraTrungSDT(string sdt)
		{
			string sql = "SELECT COUNT(*) FROM NhaCungCap WHERE SoDienThoai = @sdt";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@sdt", sdt);
			int count = (int)cmd.ExecuteScalar();
			conn.Close();
			return count > 0;
		}

		public static bool KiemTraTrungSDT_KhiSua(int maNCC, string sdt)
		{
			string sql = "SELECT COUNT(*) FROM NhaCungCap WHERE SoDienThoai = @sdt AND MaNCC != @ma";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlCommand cmd = new SqlCommand(sql, conn);
			cmd.Parameters.AddWithValue("@sdt", sdt);
			cmd.Parameters.AddWithValue("@ma", maNCC);
			int count = (int)cmd.ExecuteScalar();
			conn.Close();
			return count > 0;
		}
	}
}
