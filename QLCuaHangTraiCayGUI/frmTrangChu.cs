using QLCuaHangBanTraiCayDTO;
using System;
using System.Windows.Forms;
using System.Drawing;
using System.IO; // Thêm cái này để xử lý file ảnh

namespace QLCuaHangTraiCayGUI
{
	public partial class frmTrangChu : Form
	{
		private NhanVienDTO nhanVienDangNhap;
		// TẠO THÊM ĐOẠN NÀY ĐỂ UCNHANVIEN CÓ THỂ LẤY MÃ RA KIỂM TRA
		public string LlayMaNhanVienDangNhap()
		{
			if (nhanVienDangNhap != null)
				return nhanVienDangNhap.MaNV;
			return "";
		}
		public frmTrangChu(NhanVienDTO nv)
		{
			InitializeComponent();
			this.nhanVienDangNhap = nv;

			// Bỏ viền để dùng Guna Control Box cho đẹp
			this.FormBorderStyle = FormBorderStyle.None;

			// Chống đè Taskbar
			this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
			this.WindowState = FormWindowState.Maximized;
		}

		private void frmTrangChu_Load(object sender, EventArgs e)
		{
			if (nhanVienDangNhap != null)
			{
				// 1. Hiển thị chữ
				lblTenNhanVien.Text = nhanVienDangNhap.TenNV;
				lblChucVu.Text = nhanVienDangNhap.VaiTro;

				// 2. Hiển thị hình ảnh (Nếu có)
				LoadAnhDaiDien();

				// --- GỌI HÀM PHÂN QUYỀN Ở ĐÂY ---
				PhanQuyen();

				// 3. Căn giữa lại các nhãn
				CanGiuaControl(lblTenNhanVien);
				CanGiuaControl(lblChucVu);
			}
		}

		private void PhanQuyen()
		{
			// Kiểm tra nếu vai trò KHÔNG PHẢI là Quản lý (hoặc Admin tùy Tân đặt trong DB)
			if (nhanVienDangNhap.VaiTro != "Quản lý")
			{
				// 1. Nhân viên thường thì không được xem Thống kê (Doanh thu)
				btnThongKe.Enabled = false;

				// 2. Nhân viên thường không được quản lý Nhân sự
				btnNhanVien.Enabled = false;

				btnSanPham.Enabled = false;

				// 3. Nếu Tân muốn nhân viên vẫn thấy nút nhưng không bấm được (để họ biết là có chức năng đó)
				// thì dùng thuộc tính Enabled thay vì Visible:
				// btnThongKe.Enabled = false;
			}
		}

		private void LoadAnhDaiDien()
		{
			try
			{
				if (!string.IsNullOrEmpty(nhanVienDangNhap.HinhAnh))
				{
					// SỬA: Đường dẫn mới trỏ thẳng vào thư mục HinhAnh/NhanVien
					string path = Path.Combine(Application.StartupPath, "HinhAnh", "NhanVien", nhanVienDangNhap.HinhAnh);

					if (File.Exists(path))
					{
						// MẸO: Dùng FileStream thay vì Image.FromFile để tránh việc Windows khóa file ảnh, 
						// gây lỗi nếu sau này Tân viết chức năng đổi ảnh đại diện.
						using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
						{
							picAvatar.Image = Image.FromStream(fs);
						}
					}
				}
			}
			catch
			{
				// Nếu lỗi thì thôi, cứ để ảnh mặc định đã set trong Design
			}
		}

		private void CanGiuaControl(Control c)
		{
			if (pnlSidebar != null)
			{
				c.Left = (pnlSidebar.Width - c.Width) / 2;
			}
		}

		// Hàm để nhúng UserControl vào vùng nội dung (như đã nói ở trên)
		public void ShowUserControl(UserControl uc)
		{
			pnlDesktop.Controls.Clear();
			uc.Dock = DockStyle.Fill;
			uc.Width = pnlDesktop.Width;
			uc.Height = pnlDesktop.Height;
			pnlDesktop.Controls.Add(uc);
			uc.BringToFront();
		}

		private void btnDangXuat_Click(object sender, EventArgs e)
		{

			// 1. Hỏi lại cho chắc (tránh bấm nhầm)
			DialogResult dr = MessageBox.Show("Bạn có muốn đăng xuất không?", "Xác nhận",
											 MessageBoxButtons.YesNo, MessageBoxIcon.Question);

			if (dr == DialogResult.Yes)
			{
				// 2. Đóng Form hiện tại
				this.Close();

				// Lưu ý: Vì ở Form Đăng Nhập mình dùng f.ShowDialog(), 
				// nên khi gọi this.Close() ở đây, nó sẽ tự động quay về dòng "this.Show()" bên Form Đăng Nhập.
			}
		}
		// Khai báo sẵn ở trên đầu class
		private ucSanPham ucSP;

		private void btnSanPham_Click(object sender, EventArgs e)
		{
			if (ucSP == null) ucSP = new ucSanPham(); // Chỉ tạo mới nếu chưa có
			ShowUserControl(ucSP);
		}

		private void timThoiGian_Tick(object sender, EventArgs e)
		{
			// Lấy giờ hiện tại theo định dạng: Giờ:Phút:Giây  Ngày/Tháng/Năm
			lblClock.Text = DateTime.Now.ToString("HH:mm:ss  -  dd/MM/yyyy");
		}

		ucNhanVien ucNV;
		private void btnNhanVien_Click(object sender, EventArgs e)
		{
			// Nếu biến ucNV chưa được tạo thì mới tạo (để tiết kiệm bộ nhớ)
			if (ucNV == null)
			{
				ucNV = new ucNhanVien();
			}

			// Gọi hàm hiển thị đã viết ở trên
			HienThiControl(ucNV);
		}

		private void HienThiControl(UserControl uc)
		{
			// Xóa bỏ các Control đang hiển thị trong Panel nội dung
			pnlDesktop.Controls.Clear();

			// Thiết lập cho UC mới tràn đầy cái Panel
			uc.Dock = DockStyle.Fill;

			// Thêm UC vào Panel và mang nó lên phía trước
			pnlDesktop.Controls.Add(uc);
			uc.BringToFront();
		}

		// Tân dán hàm này vào Form chính nhé
		public void CapNhatAvatarGoc(string tenFileAnhMoi)
		{
			if (!string.IsNullOrEmpty(tenFileAnhMoi))
			{
				string duongDan = Application.StartupPath + "\\HinhAnh\\NhanVien\\" + tenFileAnhMoi;
				if (System.IO.File.Exists(duongDan))
				{
					// Dùng FileStream để ảnh không bị khóa
					using (FileStream fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read))
					{
						picAvatar.Image = Image.FromStream(fs);
					}
				}
			}
		}

		// Hàm này dùng để UserControl gọi sang khi có sự thay đổi Tên hoặc Vai trò
		public void CapNhatThongTinGoc(string tenMoi, string vaiTroMoi)
		{
			// 1. Cập nhật chữ trên giao diện
			lblTenNhanVien.Text = tenMoi;
			lblChucVu.Text = vaiTroMoi;

			// 2. Căn giữa lại chữ (Phòng trường hợp tên mới dài hoặc ngắn hơn tên cũ)
			CanGiuaControl(lblTenNhanVien);
			CanGiuaControl(lblChucVu);

			// 3. Cập nhật luôn vào biến hệ thống để phần mềm "nhớ" thông tin mới nhất
			if (nhanVienDangNhap != null)
			{
				nhanVienDangNhap.TenNV = tenMoi;
				nhanVienDangNhap.VaiTro = vaiTroMoi;
			}
		}

		ucDoiTac ucDT;
		private void btnDoiTac_Click(object sender, EventArgs e)
		{
			if (ucDT == null)
			{
				ucDT = new ucDoiTac();
			}
			HienThiControl(ucDT);
		}

		ucNhapKho ucNK;

		private void btnNhapKho_Click(object sender, EventArgs e)
		{
			if (ucNK == null)
			{
				// Truyền thẳng cái biến nhanVienDangNhap của Form Chủ sang cho ucNhapKho
				ucNK = new ucNhapKho(nhanVienDangNhap);
			}
			HienThiControl(ucNK);
		}

		ucBanHang ucBH;
		private void btnBanHang_Click(object sender, EventArgs e)
		{
			if (ucBH == null)
			{
				// Phải truyền nhanVienDangNhap vào để lát nữa cái Hóa Đơn biết ai là người thu tiền
				ucBH = new ucBanHang(nhanVienDangNhap);
			}
			HienThiControl(ucBH);
		}

		private void lblDoiMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			// Kiểm tra xem có thông tin nhân viên chưa (phòng hờ lỗi null)
			if (nhanVienDangNhap != null)
			{
				// Truyền biến nhanVienDangNhap (đã khai báo ở đầu frmTrangChu) vào Form Đổi mật khẩu
				frmDoiMatKhau frm = new frmDoiMatKhau(nhanVienDangNhap);

				// Hiển thị dạng hộp thoại (không cho bấm ra ngoài khi chưa xong)
				frm.ShowDialog();
			}
		}

		ucThongKe ucTK;
		private void btnThongKe_Click(object sender, EventArgs e)
		{
			if (ucTK == null)
			{
				ucTK = new ucThongKe();
			}
			HienThiControl(ucTK);
		}
	}
}