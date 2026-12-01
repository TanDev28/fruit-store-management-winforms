using QLCuaHangBanTraiCayDAO;
using QLCuaHangBanTraiCayDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class NhanVienBUS
	{
		// Hàm xử lý nghiệp vụ đăng nhập
		public static NhanVienDTO DangNhap(string maNV, string matKhau)
		{
			// 1. Kiểm tra đầu vào cơ bản
			if (string.IsNullOrWhiteSpace(maNV) || string.IsNullOrWhiteSpace(matKhau))
			{
				throw new Exception("Vui lòng nhập đầy đủ Mã nhân viên và Mật khẩu!");
			}

			// 2. Mã hóa mật khẩu để so sánh
			string matKhauMaHoa = MaHoaMD5(matKhau);

			// 3. Gọi DAO để lấy dữ liệu
			NhanVienDTO nv = NhanVienDAO.KiemTraDangNhap(maNV, matKhauMaHoa);

			// 4. Kiểm tra kết quả trả về để đưa ra thông báo chính xác
			if (nv == null)
			{
				// Ở đây có 2 trường hợp: Sai thông tin HOẶC nhân viên đã nghỉ việc (TrangThai = 0)
				// Vì câu SQL ở DAO mình đã để TrangThai = 1, nên nếu sai hoặc nghỉ việc đều trả về null
				throw new Exception("Mã nhân viên, mật khẩu không đúng hoặc tài khoản đã bị khóa!");
			}

			return nv;
		}

		// Hàm mã hóa MD5 (Giữ nguyên vì bạn viết rất chuẩn rồi)
		public static string MaHoaMD5(string matKhau)
		{
			using (MD5 md5 = MD5.Create())
			{
				// Dùng Encoding.UTF8 sẽ an toàn hơn ASCII nếu mật khẩu có ký tự đặc biệt
				byte[] inputBytes = Encoding.UTF8.GetBytes(matKhau);
				byte[] hashBytes = md5.ComputeHash(inputBytes);

				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < hashBytes.Length; i++)
				{
					sb.Append(hashBytes[i].ToString("X2"));
				}
				return sb.ToString();
			}
		}

		// Hàm lấy danh sách để đổ lên bảng dgvNhanVien
		public static List<NhanVienDTO> LayDanhSach()
		{
			return NhanVienDAO.LayDanhSachNhanVien();
		}

		// Hàm tìm kiếm dùng cho ô tìm kiếm gõ tới đâu lọc tới đó
		public static List<NhanVienDTO> TimKiem(string keyword)
		{
			return NhanVienDAO.TimKiemNhanVien(keyword);
		}

		// Hàm thêm nhân viên mới (Có kiểm tra logic đầu vào)
		public static bool Them(NhanVienDTO nv)
		{
			// Kiểm tra các ô không được để trống
			if (string.IsNullOrWhiteSpace(nv.MaNV))
			{
				throw new Exception("Mã nhân viên không được để trống!");
			}
			if (string.IsNullOrWhiteSpace(nv.TenNV))
			{
				throw new Exception("Tên nhân viên không được để trống!");
			}
			if (string.IsNullOrWhiteSpace(nv.Password))
			{
				throw new Exception("Vui lòng nhập mật khẩu cho nhân viên mới!");
			}
			if (NhanVienDAO.KiemTraTrungMa(nv.MaNV) == true)
			{
				throw new Exception("Mã nhân viên này đã tồn tại trong hệ thống. Vui lòng nhập mã khác!");
			}
			// Mật khẩu người dùng nhập là chữ thường (ví dụ: 123)
			// Phải gọi hàm MaHoaMD5 bên trên để biến nó thành chuỗi loằng ngoằng trước khi lưu vào SQL
			nv.Password = MaHoaMD5(nv.Password);

			return NhanVienDAO.ThemNhanVien(nv);
		}

		// Hàm sửa nhân viên
		public static bool Sua(NhanVienDTO nv)
		{
			if (string.IsNullOrWhiteSpace(nv.TenNV))
			{
				throw new Exception("Tên nhân viên không được để trống!");
			}

			// Nếu mật khẩu không phải 32 ký tự -> Người dùng đã gõ mật khẩu mới -> Mã hóa nó!
			// Nếu đúng 32 ký tự -> Nghĩa là họ để nguyên chuỗi cũ -> Không làm gì cả.
			if (nv.Password.Length != 32)
			{
				nv.Password = MaHoaMD5(nv.Password);
			}

			return NhanVienDAO.SuaNhanVien(nv);
		}

		public static bool DoiMatKhau(string maNV, string matKhauMoi)
		{
			// Mã hóa MD5 mật khẩu mới do người dùng gõ vào (VD: "123456" -> chuỗi loằng ngoằng)
			string mkMaHoa = MaHoaMD5(matKhauMoi);

			// Gọi DAO để lưu chuỗi đã mã hóa xuống SQL
			return NhanVienDAO.DoiMatKhau(maNV, mkMaHoa);
		}
	}
}