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
	public partial class frmThemKhachNhanh : Form
	{
		// Biến này để "tuồn" cái ID mới tạo về lại cho Form Bán Hàng
		public int MaKhachMoi = -1;
		public frmThemKhachNhanh()
		{
			InitializeComponent();
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			// 1. Chặn lỗi nếu nhân viên quên nhập
			if (string.IsNullOrWhiteSpace(txtTenKH.Text) || string.IsNullOrWhiteSpace(txtSDT.Text))
			{
				MessageBox.Show("Vui lòng nhập đầy đủ Tên và Số điện thoại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// 2. Gom dữ liệu vào DTO
			// (Đảm bảo Tân đã reference DTO và BUS nhé)
			QLCuaHangBanTraiCayDTO.KhachHangDTO kh = new QLCuaHangBanTraiCayDTO.KhachHangDTO();
			kh.TenKH = txtTenKH.Text.Trim();
			kh.SoDienThoai = txtSDT.Text.Trim();
			kh.DiaChi = ""; // Tạm để trống địa chỉ cho nhanh

			// 3. Gọi BUS để đẩy xuống DB
			int maMoi = KhachHangBUS.ThemKhachHang(kh);

			if (maMoi > 0)
			{
				MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

				this.MaKhachMoi = maMoi;             // Ném cái mã mới tạo ra biến public
				this.DialogResult = DialogResult.OK; // Phát tín hiệu là "Form đã hoàn thành nhiệm vụ"
				this.Close();                        // Tự động tắt Form nhỏ
			}
			else
			{
				MessageBox.Show("Thêm thất bại, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void guna2Button1_Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
