using QLCuaHangBanTraiCayDTO;
using QLCuaHangTraiCayBUS;
using System;
using System.Windows.Forms;

namespace QLCuaHangTraiCayGUI
{
	public partial class frmDangNhap : Form
	{
		public frmDangNhap()
		{
			InitializeComponent();
		}

		private void btnDangNhap_Click(object sender, EventArgs e)
		{
			try
			{
				string ma = txtTaiKhoan.Text.Trim(); // .Trim() để loại bỏ khoảng trắng thừa
				string mk = txtMatKhau.Text;

				// Gọi tầng BUS để xử lý
				// Vì bên BUS mình đã "throw Exception" khi lỗi, nên code ở đây rất gọn
				NhanVienDTO nv = NhanVienBUS.DangNhap(ma, mk);

				if (nv != null)
				{
					MessageBox.Show($"Đăng nhập thành công! Chào mừng {nv.TenNV}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Mở form trang chủ
					frmTrangChu f = new frmTrangChu(nv);
					this.Hide();
					f.ShowDialog();

					// Khi f.ShowDialog() kết thúc (Form chính đóng), code chạy tiếp xuống đây
					this.Show();
					txtMatKhau.Clear();
					txtTaiKhoan.Focus(); // Cho con trỏ vào ô tài khoản để dễ nhập lần sau
				}
			}
			catch (Exception ex)
			{
				// Mọi lỗi từ BUS (trống trường, sai pass, tài khoản bị khóa) sẽ hiện ở đây
				MessageBox.Show(ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnThoat_Click(object sender, EventArgs e)
		{
			// Thay vì Exit ngay, nên hỏi nhẹ một câu cho chắc Tân ạ
			DialogResult dr = MessageBox.Show("Bạn có muốn thoát phần mềm không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				Application.Exit();
			}
		}
	}
}