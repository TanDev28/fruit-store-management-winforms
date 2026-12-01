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
	public partial class ucDoiTac : UserControl
	{
		public ucDoiTac()
		{
			InitializeComponent();
		}

		private void LoadData_KH()
		{
			// Tắt tính năng tự sinh cột (Chỉ hiện những cột mình đã thiết kế bằng tay)
			dgvKhachHang.AutoGenerateColumns = false;
			dgvKhachHang.DataSource = KhachHangBUS.LayDanhSach();
		}

		private void ucDoiTac_Load(object sender, EventArgs e)
		{
			LoadData_KH();
			btnLamMoi_KH_Click(sender, e);
			// Ép hiện đường kẻ cho bảng Khách hàng
			dgvKhachHang.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			//dgvKhachHang.GridColor = Color.FromArgb(210, 210, 210); // Màu xám rõ rệt
			//dgvKhachHang.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;

			LoadData_NCC();
			btnLamMoi_NCC_Click(sender, e);						
			// Ép hiện đường kẻ cho bảng Nhà cung cấp
			dgvNhaCungCap.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			//dgvNhaCungCap.GridColor = Color.FromArgb(210, 210, 210);
			//dgvNhaCungCap.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
		}

		private void dgvKhachHang_SelectionChanged(object sender, EventArgs e)
		{
			if (dgvKhachHang.SelectedRows.Count > 0)
			{
				KhachHangDTO kh = (KhachHangDTO)dgvKhachHang.SelectedRows[0].DataBoundItem;
				if (kh != null)
				{
					// Lấy thuộc tính đã format gắn lên Textbox
					txtMaKH.Text = kh.MaKHHienThi;
					txtMaKH.Tag = kh.MaKH;
					txtTenKH.Text = kh.TenKH;
					txtSDT_KH.Text = kh.SoDienThoai;
					txtDiaChi_KH.Text = kh.DiaChi;
				}
				// KHÓA nút Thêm để tránh bấm nhầm khi đang xem dữ liệu cũ
				btnThem_KH.Enabled = false;
				// MỞ nút Sửa
				btnSua_KH.Enabled = true;
			}
		}

		private void btnLamMoi_KH_Click(object sender, EventArgs e)
		{
			// Gọi qua BUS chứ không gọi trực tiếp DAO nữa nhé Tân
			int maMoi = KhachHangBUS.LayMaTiepTheo();
			// Thay vì txtMaKH.Text = maMoi.ToString();
			// Gọi hàm truyền thống để format: 1 -> KH00001
			txtMaKH.Text = DinhDang.MaKhachHang(maMoi);

			txtTenKH.Text = "";
			txtSDT_KH.Text = "";
			txtDiaChi_KH.Text = "";
			txtTenKH.Focus();

			// MỞ lại nút Thêm khi form đã được làm sạch
			btnThem_KH.Enabled = true;
			// KHÓA nút Sửa (vì form mới làm gì có ai để sửa)
			btnSua_KH.Enabled = false;
		}

		private void btnThem_KH_Click(object sender, EventArgs e)
		{
			try
			{
				KhachHangDTO kh = new KhachHangDTO();
				// KHÔNG LẤY txtMaKH.Text vì SQL tự tạo
				kh.TenKH = txtTenKH.Text.Trim();
				kh.SoDienThoai = txtSDT_KH.Text.Trim();
				kh.DiaChi = txtDiaChi_KH.Text.Trim();

				if (KhachHangBUS.Them(kh))
				{
					MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadData_KH();
					btnLamMoi_KH_Click(sender, e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnSua_KH_Click(object sender, EventArgs e)
		{
			try
			{
				// Kiểm tra xem đã chọn khách hàng nào dưới bảng chưa (thông qua Tag)
				if (txtMaKH.Tag == null)
				{
					MessageBox.Show("Vui lòng chọn khách hàng cần sửa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				KhachHangDTO kh = new KhachHangDTO();

				// THAY VÌ int.Parse(txtMaKH.Text), TÂN LẤY TỪ TAG:
				kh.MaKH = (int)txtMaKH.Tag;

				kh.TenKH = txtTenKH.Text.Trim();
				kh.SoDienThoai = txtSDT_KH.Text.Trim();
				kh.DiaChi = txtDiaChi_KH.Text.Trim();

				if (KhachHangBUS.Sua(kh))
				{
					MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadData_KH();
					btnLamMoi_KH_Click(sender, e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void txtSDT_KH_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Chỉ cho phép nhập số (0-9) và phím xóa (BackSpace)
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true; // Chặn đứng các ký tự không phải số
			}
		}

		private void txtSDT_NCC_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Chỉ cho phép nhập số (0-9) và phím xóa (BackSpace)
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true; // Chặn đứng các ký tự không phải số
			}
		}

		// 1. Hàm Load dữ liệu riêng cho Nhà cung cấp
		private void LoadData_NCC()
		{
			dgvNhaCungCap.AutoGenerateColumns = false;
			dgvNhaCungCap.DataSource = NhaCungCapBUS.LayDanhSach();
		}

		private void btnLamMoi_NCC_Click(object sender, EventArgs e)
		{
			int maMoi = NhaCungCapBUS.LayMaTiepTheo();
			// 2. Dùng class DinhDang để biến số 2 thành chuỗi "NCC002" rồi hiện lên ô Text
			txtMaNCC.Text = DinhDang.MaNhaCungCap(maMoi);

			txtTenNCC.Text = "";
			txtSDT_NCC.Text = "";
			txtDiaChi_NCC.Text = "";

			btnThem_NCC.Enabled = true; // Mở nút Thêm
			btnSua_NCC.Enabled = false; // Khóa nút Sửa
			txtTenNCC.Focus();
		}

		private void dgvNhaCungCap_SelectionChanged(object sender, EventArgs e)
		{
			if (dgvNhaCungCap.SelectedRows.Count > 0)
			{
				NhaCungCapDTO ncc = (NhaCungCapDTO)dgvNhaCungCap.SelectedRows[0].DataBoundItem;
				if (ncc != null)
				{
					txtMaNCC.Text = ncc.MaNCCHienThi; // Hiện NCC001
					txtMaNCC.Tag = ncc.MaNCC;        // Giấu số ID thật vào Tag
					txtTenNCC.Text = ncc.TenNCC;
					txtSDT_NCC.Text = ncc.SoDienThoai;
					txtDiaChi_NCC.Text = ncc.DiaChi;

					btnThem_NCC.Enabled = false; // Khóa Thêm
					btnSua_NCC.Enabled = true;   // Mở Sửa
				}
			}
		}

		private void btnThem_NCC_Click(object sender, EventArgs e)
		{
			try
			{
				NhaCungCapDTO ncc = new NhaCungCapDTO();
				ncc.TenNCC = txtTenNCC.Text.Trim();
				ncc.SoDienThoai = txtSDT_NCC.Text.Trim();
				ncc.DiaChi = txtDiaChi_NCC.Text.Trim();

				if (NhaCungCapBUS.Them(ncc))
				{
					MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadData_NCC();
					btnLamMoi_NCC_Click(sender, e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnSua_NCC_Click(object sender, EventArgs e)
		{
			try
			{
				// Kiểm tra xem đã chọn NCC nào từ bảng chưa
				if (txtMaNCC.Tag == null)
				{
					MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}

				NhaCungCapDTO ncc = new NhaCungCapDTO();

				// THAY VÌ int.Parse(txtMaNCC.Text), TÂN LẤY TỪ TAG NHƯ SAU:
				ncc.MaNCC = (int)txtMaNCC.Tag;

				ncc.TenNCC = txtTenNCC.Text.Trim();
				ncc.SoDienThoai = txtSDT_NCC.Text.Trim();
				ncc.DiaChi = txtDiaChi_NCC.Text.Trim();

				if (NhaCungCapBUS.Sua(ncc))
				{
					MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadData_NCC();
					btnLamMoi_NCC_Click(sender, e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void txtTimKiem_KH_TextChanged(object sender, EventArgs e)
		{
			string tuKhoa = txtTimKiem_KH.Text.Trim();

			if (string.IsNullOrEmpty(tuKhoa))
			{
				// Nếu ô trống thì load lại toàn bộ danh sách khách hàng
				LoadData_KH();
			}
			else
			{
				// Có chữ thì gọi hàm tìm kiếm và đổ vào DataGridView
				dgvKhachHang.DataSource = KhachHangBUS.TimKiem(tuKhoa);
			}
		}
	}
}
