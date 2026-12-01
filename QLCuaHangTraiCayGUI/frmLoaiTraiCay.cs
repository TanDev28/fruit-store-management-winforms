using QLCuaHangBanTraiCayDTO; // <--- TÔI ĐÃ THÊM DÒNG NÀY CHO TÂN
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
	public partial class frmLoaiTraiCay : Form
	{
		public frmLoaiTraiCay()
		{
			InitializeComponent();
		}

		private void btnLuu_Click(object sender, EventArgs e)
		{
			try
			{
				string tenLoai = txtTenLoai.Text.Trim();
				if (string.IsNullOrEmpty(tenLoai))
				{
					MessageBox.Show("Vui lòng không để trống tên loại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtTenLoai.Focus();
					return;
				}

				// ==========================================
				// ĐOẠN MỚI SỬA: Đóng gói tên vào đối tượng DTO
				// ==========================================
				LoaiTraiCayDTO loaiMoi = new LoaiTraiCayDTO();
				loaiMoi.TenLoai = tenLoai;

				// Quăng nguyên đối tượng xuống BUS
				if (LoaiTraiCayBUS.ThemLoaiTraiCay(loaiMoi))
				// ==========================================
				{
					MessageBox.Show("Thêm loại trái cây thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// Báo cho Form chính (Tab 1) biết là đã lưu thành công để nó tải lại ComboBox
					this.DialogResult = DialogResult.OK;
					this.Close();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}