using QLCuaHangBanTraiCayDTO;
using QLCuaHangTraiCayBUS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLCuaHangTraiCayGUI
{
	public partial class ucNhanVien : UserControl
	{
		// Lưu đường dẫn gốc của ảnh lúc người dùng vừa chọn
		private string duongDanAnhGoc = "";
		// Chỉ lưu tên file (vd: tan.jpg) để cất vào Database
		private string tenFileAnh = "";
		public ucNhanVien()
		{
			InitializeComponent();
		}
		// Hàm dùng chung để tải dữ liệu
		private void LoadData()
		{
			try
			{
				// Gọi BUS lấy danh sách và gán vào DataGridView
				dgvNhanVien.DataSource = NhanVienBUS.LayDanhSach();
				
				dgvNhanVien.CellBorderStyle = DataGridViewCellBorderStyle.Single;
				
				// Tự dãn đều các cột lúc mới load
				dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
				// Sau đó trả về None để người dùng có thể dùng chuột kéo rộng/hẹp tùy ý
				//dgvNhanVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Có lỗi khi tải danh sách: " + ex.Message);
			}
		}

		// Sự kiện Load của UserControl (Nhấp đúp vào chỗ trống trên giao diện thiết kế)
		private void ucNhanVien_Load(object sender, EventArgs e)
		{
			LoadData();
			
			// Mặc định chọn các giá trị đầu cho ComboBox để tránh lỗi
			if (cboVaiTro_NV.Items.Count > 0) cboVaiTro_NV.SelectedIndex = 1; // Mặc định Nhân viên
			if (cboTrangThai_NV.Items.Count > 0) cboTrangThai_NV.SelectedIndex = 0; // Mặc định Đang làm việc
		}

		private void txtTimKiem_NV_TextChanged(object sender, EventArgs e)
		{
			string tuKhoa = txtTimKiem_NV.Text.Trim();
			// Gọi hàm tìm kiếm từ BUS và cập nhật lại bảng ngay lập tức
			dgvNhanVien.DataSource = NhanVienBUS.TimKiem(tuKhoa);
		}

		private void dgvNhanVien_SelectionChanged(object sender, EventArgs e)
		{
			// Kiểm tra xem có dòng nào đang được chọn không
			if (dgvNhanVien.SelectedRows.Count > 0)
			{
				// Lấy đối tượng nhân viên ở dòng đang chọn
				NhanVienDTO nv = (NhanVienDTO)dgvNhanVien.SelectedRows[0].DataBoundItem;

				if (nv != null)
				{
					// Đổ dữ liệu vào các ô TextBox
					txtMaNV_NV.Text = nv.MaNV;
					txtTenNV_NV.Text = nv.TenNV;
					txtMatKhau_NV.Text = nv.Password; // Hiện chuỗi mã hóa lên luôn như Tân muốn
					txtSDT_NV.Text = nv.SoDienThoai;
					txtDiaChi_NV.Text = nv.DiaChi;

					// Chọn đúng mục trong ComboBox
					cboVaiTro_NV.Text = nv.VaiTro;
					if (nv.TrangThai == true)
						cboTrangThai_NV.SelectedIndex = 0; // Đang làm việc
					else
						cboTrangThai_NV.SelectedIndex = 1; // Đã nghỉ việc
					// Xử lý load hình ảnh
					tenFileAnh = nv.HinhAnh;
					if (!string.IsNullOrEmpty(tenFileAnh))
					{
						// Sử dụng đúng thư mục HinhAnh của Tân
						string duongDan = Application.StartupPath + "\\HinhAnh\\NhanVien\\" + tenFileAnh;

						if (System.IO.File.Exists(duongDan))
						{
							// Dùng cách này để tránh việc file ảnh bị "khóa" khi đang hiển thị
							using (FileStream fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read))
							{
								picHinhAnh_NV.Image = Image.FromStream(fs);
							}
						}
						else
						{
							picHinhAnh_NV.Image = null;
						}
					}
					// Khóa ô Mã NV lại, làm mờ luôn để người dùng khỏi click vào
					txtMaNV_NV.Enabled = false;
					// --- THÊM 2 DÒNG NÀY ---
					btnThem_NV.Enabled = false; // Khóa nút Thêm để tránh thêm bừa
					btnSua_NV.Enabled = true;   // Mở nút Sửa
				}
			}
		}

		private void btnLamMoi_NV_Click(object sender, EventArgs e)
		{
			txtMaNV_NV.Text = "";
			txtTenNV_NV.Text = "";
			txtMatKhau_NV.Text = "";
			txtSDT_NV.Text = "";
			txtDiaChi_NV.Text = "";
			cboVaiTro_NV.SelectedIndex = 1;
			cboTrangThai_NV.SelectedIndex = 0;

			// Mở khóa ô Mã NV để người dùng gõ mã mới
			txtMaNV_NV.Enabled = true;
			// --- THÊM 2 DÒNG NÀY ---
			btnThem_NV.Enabled = true;  // MỞ lại nút Thêm khi form đã sạch
			btnSua_NV.Enabled = false;  // KHÓA nút Sửa (vì form mới làm gì có ai để sửa)

			// Sẵn tiện Tân xóa luôn cái ảnh cũ trên PictureBox cho nó sạch form nhé
			picHinhAnh_NV.Image = null;
			tenFileAnh = ""; // Biến này mình sẽ khai báo ở phần 2
							 // Reset luôn đường dẫn gốc để không bị copy nhầm ảnh của người trước
			duongDanAnhGoc = "";
			txtMaNV_NV.Focus(); // Đưa con trỏ chuột vào ô Mã luôn cho tiện
		}

		private void btnThem_NV_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Tạo đối tượng DTO và lấy dữ liệu từ giao diện vào
				NhanVienDTO nv = new NhanVienDTO();
				nv.MaNV = txtMaNV_NV.Text.Trim();
				nv.TenNV = txtTenNV_NV.Text.Trim();
				nv.Password = txtMatKhau_NV.Text; // Chỗ này BUS sẽ lo vụ mã hóa MD5 cho Tân
				nv.SoDienThoai = txtSDT_NV.Text.Trim();
				nv.DiaChi = txtDiaChi_NV.Text.Trim();

				// Lấy giá trị từ ComboBox
				nv.VaiTro = cboVaiTro_NV.Text;

				// Trạng thái: Nếu chọn dòng đầu (Đang làm việc) thì là true, ngược lại false
				if (cboTrangThai_NV.SelectedIndex == 0)
				{
					nv.TrangThai = true;
				}
				else
				{
					nv.TrangThai = false;
				}
				// Gán tên file ảnh vào đối tượng DTO
				nv.HinhAnh = tenFileAnh;

				if (!string.IsNullOrEmpty(duongDanAnhGoc))
				{
					// Trỏ đúng vào thư mục Tân đã có
					string folderPath = Application.StartupPath + "\\HinhAnh\\NhanVien\\";

					// Nếu lỡ tay xóa thư mục thì code này tự tạo lại cho an toàn
					if (!System.IO.Directory.Exists(folderPath))
					{
						System.IO.Directory.CreateDirectory(folderPath);
					}

					string destPath = folderPath + tenFileAnh;

					// Copy ảnh vào thư mục HinhAnh\NhanVien
					if (!System.IO.File.Exists(destPath))
					{
						System.IO.File.Copy(duongDanAnhGoc, destPath);
					}
				}

				// 2. Gọi tầng BUS để xử lý (BUS đã có hàm kiểm tra trống và mã hóa mật khẩu rồi)
				if (NhanVienBUS.Them(nv))
				{
					MessageBox.Show("Thêm nhân viên mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

					// 3. Cập nhật lại bảng và làm mới các ô nhập
					LoadData();
					btnLamMoi_NV_Click(sender, e); // Tận dụng hàm làm mới Tân đã viết
				}
				else
				{
					MessageBox.Show("Thêm thất bại, vui lòng kiểm tra lại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
			catch (Exception ex)
			{
				// Hiện lỗi từ BUS (ví dụ: "Mã nhân viên không được để trống!")
				MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}

		private void btnChonAnh_NV_Click(object sender, EventArgs e)
		{
			OpenFileDialog open = new OpenFileDialog();
			// Chỉ cho phép chọn các file hình ảnh
			open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
			open.Title = "Chọn ảnh đại diện nhân viên";

			if (open.ShowDialog() == DialogResult.OK)
			{
				// Hiển thị ảnh vừa chọn lên PictureBox
				picHinhAnh_NV.Image = Image.FromFile(open.FileName);

				// Lưu lại đường dẫn để lát nữa bấm nút THÊM mình sẽ copy nó
				duongDanAnhGoc = open.FileName;

				// Cắt lấy mỗi cái tên file (ví dụ: "anh_the.png")
				tenFileAnh = System.IO.Path.GetFileName(open.FileName);
			}
		}

		private void btnSua_NV_Click(object sender, EventArgs e)
		{
			try
			{
				// Phải chọn ít nhất 1 dòng trên bảng mới cho sửa
				if (dgvNhanVien.SelectedRows.Count > 0)
				{
					NhanVienDTO nv = new NhanVienDTO();
					// Lấy mã để BUS và DAO biết đang sửa ai (dù ô text đang bị Enabled = false)
					nv.MaNV = txtMaNV_NV.Text.Trim();
					nv.TenNV = txtTenNV_NV.Text.Trim();
					nv.Password = txtMatKhau_NV.Text;
					nv.SoDienThoai = txtSDT_NV.Text.Trim();
					nv.DiaChi = txtDiaChi_NV.Text.Trim();
					nv.VaiTro = cboVaiTro_NV.Text;
					nv.TrangThai = (cboTrangThai_NV.SelectedIndex == 0);

					// Lấy tên file ảnh (có thể là tên ảnh cũ hoặc tên ảnh vừa được chọn mới)
					nv.HinhAnh = tenFileAnh;

					// XỬ LÝ ẢNH: Nếu đường dẫn gốc khác rỗng nghĩa là họ vừa bấm nút "Chọn Ảnh" để đổi hình mới
					if (!string.IsNullOrEmpty(duongDanAnhGoc))
					{
						string folderPath = Application.StartupPath + "\\HinhAnh\\NhanVien\\";
						if (!System.IO.Directory.Exists(folderPath))
							System.IO.Directory.CreateDirectory(folderPath);

						string destPath = folderPath + tenFileAnh;
						// Nếu ảnh chưa có trong thư mục thì copy vào
						if (!System.IO.File.Exists(destPath))
						{
							System.IO.File.Copy(duongDanAnhGoc, destPath);
						}
					}

					// Gọi BUS để cập nhật
					if (NhanVienBUS.Sua(nv))
					{
						MessageBox.Show("Cập nhật thông tin nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
						// Tìm Form cha đang chứa cái UserControl này
						Form formCha = this.FindForm();

						// Kiểm tra xem form cha có đúng là Form chính không
						if (formCha is frmTrangChu)
						{
							frmTrangChu f = (frmTrangChu)formCha;					
							// KIỂM TRA LOGIC NGHIỆP VỤ: 
							// Chỉ cập nhật góc trái NẾU mã nhân viên đang sửa TRÙNG với mã đang đăng nhập
							if (nv.MaNV == f.LlayMaNhanVienDangNhap())
							{
								// Cập nhật hình
								f.CapNhatAvatarGoc(tenFileAnh);

								// THÊM DÒNG NÀY: Cập nhật luôn Tên và Vai trò
								f.CapNhatThongTinGoc(nv.TenNV, nv.VaiTro);
							}
						}
						LoadData(); // Cập nhật lại bảng
						btnLamMoi_NV_Click(sender, e); // Xóa trắng form, reset biến ảnh, mở lại ô Mã
					}
					else
					{
						MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					}
				}
				else
				{
					MessageBox.Show("Vui lòng chọn nhân viên cần sửa từ danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Yêu cầu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			}
		}
	}
}
