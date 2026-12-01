using QLCuaHangBanTraiCayDTO;
using QLCuaHangTraiCayBUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCuaHangTraiCayGUI
{
	public partial class frmDoiMatKhau : Form
	{
		// Khai báo 1 biến để biết ai đang đổi mật khẩu
		private NhanVienDTO nhanVienHienTai;
		// Sửa lại hàm khởi tạo để nhận thông tin nhân viên từ Form Trang Chủ truyền qua
		public frmDoiMatKhau(NhanVienDTO nv)
		{
			InitializeComponent();
			this.nhanVienHienTai = nv;
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			string mkCu = txtMatKhauCu.Text;
			string mkMoi = txtMatKhauMoi.Text;
			string xacNhan = txtXacNhanMatKhau.Text;

			// 1. KIỂM TRA RỖNG
			if (string.IsNullOrWhiteSpace(mkCu) || string.IsNullOrWhiteSpace(mkMoi) || string.IsNullOrWhiteSpace(xacNhan))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ thông tin vào các ô!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// 2. KIỂM TRA MẬT KHẨU CŨ CÓ ĐÚNG KHÔNG
			// Vì mật khẩu đang lưu trong SQL là MD5, nên ta phải đem cái mkCu (chữ thường) đi mã hóa rồi mới so sánh được
			string mkCuMaHoa = NhanVienBUS.MaHoaMD5(mkCu);
			if (mkCuMaHoa != nhanVienHienTai.Password)
			{
				MessageBox.Show("Mật khẩu hiện tại không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtMatKhauCu.Focus();
				return;
			}

			// 3. KIỂM TRA MẬT KHẨU MỚI VÀ XÁC NHẬN CÓ KHỚP KHÔNG
			if (mkMoi != xacNhan)
			{
				MessageBox.Show("Mật khẩu xác nhận không khớp với mật khẩu mới!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtXacNhanMatKhau.Focus();
				return;
			}

			// 4. GỌI TẦNG BUS ĐỂ LƯU
			try
			{
				if (NhanVienBUS.DoiMatKhau(nhanVienHienTai.MaNV, mkMoi))
				{
					MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Cập nhật lại mật khẩu mới cho biến hệ thống để không bị sai lệch
					nhanVienHienTai.Password = NhanVienBUS.MaHoaMD5(mkMoi);

					this.Close(); // Đóng form
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnHuy_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
