using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDAO
{
	public class NhanVienDAO
	{
		public static NhanVienDTO KiemTraDangNhap(string maNV, string matKhau)
		{
			NhanVienDTO nv = null;
			SqlConnection conn = DataProvider.TaoKetNoi();

			try
			{
				// CẬP NHẬT: Thêm điều kiện TrangThai = 1 để chỉ cho phép nhân viên đang làm việc đăng nhập
				string sql = "SELECT * FROM NhanVien WHERE MaNV = @ma AND Password = @mk AND TrangThai = 1";

				SqlParameter[] pars = new SqlParameter[2];
				pars[0] = new SqlParameter("@ma", maNV);
				pars[1] = new SqlParameter("@mk", matKhau);

				SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);

				if (dr.Read())
				{
					nv = new NhanVienDTO();
					nv.MaNV = dr["MaNV"].ToString();
					nv.TenNV = dr["TenNV"].ToString();
					nv.Password = dr["Password"].ToString();
					nv.VaiTro = dr["VaiTro"].ToString();
					nv.SoDienThoai = dr["SoDienThoai"].ToString();
					nv.DiaChi = dr["DiaChi"].ToString();

					// CẬP NHẬT: Lấy thêm các cột mới
					nv.HinhAnh = dr["HinhAnh"].ToString();
					nv.TrangThai = Convert.ToBoolean(dr["TrangThai"]);
				}
				dr.Close();
			}
			catch (Exception ex)
			{
				throw new Exception("Lỗi tại DAO: " + ex.Message);
			}
			finally
			{
				conn.Close();
			}

			return nv;
		}

		// 1. Lấy toàn bộ danh sách để hiện lên DataGridView
		public static List<NhanVienDTO> LayDanhSachNhanVien()
		{
			List<NhanVienDTO> ds = new List<NhanVienDTO>();
			string sql = "SELECT * FROM NhanVien";
			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlDataReader dr = DataProvider.TruyVan(sql, conn);
			while (dr.Read())
			{
				NhanVienDTO nv = new NhanVienDTO();
				nv.MaNV = dr["MaNV"].ToString();
				nv.TenNV = dr["TenNV"].ToString();
				nv.Password = dr["Password"].ToString();
				nv.VaiTro = dr["VaiTro"].ToString();
				nv.SoDienThoai = dr["SoDienThoai"].ToString();
				nv.DiaChi = dr["DiaChi"].ToString();
				nv.HinhAnh = dr["HinhAnh"].ToString();
				nv.TrangThai = Convert.ToBoolean(dr["TrangThai"]);
				ds.Add(nv);
			}
			conn.Close();
			return ds;
		}

		// 2. Hàm TÌM KIẾM TỨC THỜI (Dùng cho ô txtTimKiem)
		public static List<NhanVienDTO> TimKiemNhanVien(string keyword)
		{
			List<NhanVienDTO> ds = new List<NhanVienDTO>();
			string sql = "SELECT * FROM NhanVien WHERE TenNV LIKE @key OR MaNV LIKE @key OR SoDienThoai LIKE @key";
			SqlParameter[] pars = { new SqlParameter("@key", "%" + keyword + "%") };

			SqlConnection conn = DataProvider.TaoKetNoi();
			SqlDataReader dr = DataProvider.TruyVan(sql, pars, conn);
			while (dr.Read())
			{
				NhanVienDTO nv = new NhanVienDTO();
				nv.MaNV = dr["MaNV"].ToString();
				nv.TenNV = dr["TenNV"].ToString();
				nv.Password = dr["Password"].ToString();
				nv.VaiTro = dr["VaiTro"].ToString();
				nv.SoDienThoai = dr["SoDienThoai"].ToString();
				nv.DiaChi = dr["DiaChi"].ToString();
				nv.HinhAnh = dr["HinhAnh"].ToString();
				nv.TrangThai = Convert.ToBoolean(dr["TrangThai"]);
				ds.Add(nv);
			}
			conn.Close();
			return ds;
		}

		// 3. Hàm THÊM (Nhớ là mật khẩu khi thêm cũng phải mã hóa MD5 ở tầng BUS rồi mới đẩy xuống đây)
		public static bool ThemNhanVien(NhanVienDTO nv)
		{
			string sql = "INSERT INTO NhanVien VALUES (@ma, @ten, @pass, @vaitro, @sdt, @dc, @anh, @tt)";
			SqlParameter[] pars = {
			new SqlParameter("@ma", nv.MaNV),
			new SqlParameter("@ten", nv.TenNV),
			new SqlParameter("@pass", nv.Password),
			new SqlParameter("@vaitro", nv.VaiTro),
			new SqlParameter("@sdt", nv.SoDienThoai),
			new SqlParameter("@dc", nv.DiaChi),
			new SqlParameter("@anh", nv.HinhAnh),
			new SqlParameter("@tt", nv.TrangThai)
		};
			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}

		public static bool KiemTraTrungMa(string ma)
		{
			SqlConnection conn = DataProvider.TaoKetNoi();
			// Đếm xem có bao nhiêu ông trùng mã này
			string sql = "SELECT COUNT(*) FROM NhanVien WHERE MaNV = @ma";
			SqlCommand com = new SqlCommand(sql, conn);
			com.Parameters.AddWithValue("@ma", ma);

			int count = (int)com.ExecuteScalar();
			conn.Close();

			return count > 0; // Trả về true nếu đã tồn tại
		}

		// 4. Hàm SỬA nhân viên
		public static bool SuaNhanVien(NhanVienDTO nv)
		{
			string sql = "UPDATE NhanVien SET TenNV=@ten, Password=@pass, VaiTro=@vaitro, SoDienThoai=@sdt, DiaChi=@dc, HinhAnh=@anh, TrangThai=@tt WHERE MaNV=@ma";
			SqlParameter[] pars = {
				new SqlParameter("@ma", nv.MaNV),
				new SqlParameter("@ten", nv.TenNV),
				new SqlParameter("@pass", nv.Password),
				new SqlParameter("@vaitro", nv.VaiTro),
				new SqlParameter("@sdt", nv.SoDienThoai),
				new SqlParameter("@dc", nv.DiaChi),
				new SqlParameter("@anh", nv.HinhAnh),
				new SqlParameter("@tt", nv.TrangThai)
			};
			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}

		// Hàm chuyên dùng để Đổi mật khẩu
		public static bool DoiMatKhau(string maNV, string matKhauMoiMaHoa)
		{
			string sql = "UPDATE NhanVien SET Password = @pass WHERE MaNV = @ma";
			SqlParameter[] pars = {
				new SqlParameter("@ma", maNV),
				new SqlParameter("@pass", matKhauMoiMaHoa)
			};

			SqlConnection conn = DataProvider.TaoKetNoi();
			bool kq = DataProvider.ThucThi(sql, pars, conn);
			conn.Close();
			return kq;
		}
	}
}