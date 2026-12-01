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
	public partial class ucSanPham : UserControl
	{
		private List<TraiCayDTO> danhSachTraiCay;
		private string tenFileAnhDuocChon = ""; // Lưu tạm tên file ảnh để xíu nữa lưu vào DB
		public ucSanPham()
		{
			InitializeComponent();
			// Gõ dòng dưới đây để ép nó phải chạy hàm Load
			this.Load += new System.EventHandler(this.ucSanPham_Load);
		}
		// Sau đó tự gõ cái hàm này ở phía dưới
		private void ucSanPham_Load(object sender, EventArgs e)
		{
			LoadLoaiTraiCay();
			LoadDanhSach();
			// Gọi tải dữ liệu Tab 2
			LoadDGVLoaiTraiCay();
			dgvLoaiTraiCay.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			dgvTraiCay.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			// Tự động mồi nút Làm mới để có sẵn Mã Loại mới cho Tab 2
			btnLamMoiLoai_Click(null, null);
			// THÊM ĐÚNG 1 DÒNG NÀY ĐỂ ÉP KẾT NỐI SỰ KIỆN:
			this.dgvLoaiTraiCay.SelectionChanged += new System.EventHandler(this.dgvLoaiTraiCay_SelectionChanged);
		}
		// Hàm dùng để đổ danh sách từ SQL lên bảng DataGridView
		private void LoadDanhSach()
		{
			try
			{
				// Gán dữ liệu vào biến Global
				danhSachTraiCay = TraiCayBUS.LayDanhSachTraiCay(true);
				// Tắt tính năng tự sinh cột (Chỉ hiện những cột mình đã thiết kế bằng tay)
				dgvTraiCay.AutoGenerateColumns = false;
				dgvTraiCay.DataSource = danhSachTraiCay;				
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải danh sách: " + ex.Message);
			}
		}

		// Hàm đổ loại trái cây vào ComboBox
		private void LoadLoaiTraiCay()
		{
			try
			{
				// 1. Lấy danh sách loại từ BUS
				List<LoaiTraiCayDTO> dsLoai = LoaiTraiCayBUS.LayDanhSachLoaiTraiCay();

				// 2. Đổ vào ComboBox nhập liệu (Cái ô Tân kéo ở trên)
				cboLoai.DataSource = dsLoai;
				cboLoai.DisplayMember = "TenLoai";
				cboLoai.ValueMember = "MaLoai";

				// 3. ĐỔ VÀO CỘT TRONG DATAGRIDVIEW (Cực kỳ quan trọng)
				// Lưu ý: "colLoai" là tên (Name) của cột Tân đặt trong Edit Columns
				DataGridViewComboBoxColumn col = (DataGridViewComboBoxColumn)dgvTraiCay.Columns["colLoai"];
				col.DataSource = dsLoai;
				col.DisplayMember = "TenLoai"; // Cái hiện lên cho người ta xem
				col.ValueMember = "MaLoai";    // Cái giá trị thật bên dưới
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải loại trái cây: " + ex.Message);
			}
		}

		private void btnThem_Click(object sender, EventArgs e)
		{
			try
			{
				TraiCayDTO tc = new TraiCayDTO();

				// 1. Kiểm tra Tên (đã có bên BUS nhưng rào trước cho chắc)
				tc.TenTraiCay = txtTenTraiCay.Text.Trim();
				// ==========================================
				// THÊM ĐOẠN NÀY: RÀO LỖI KHÔNG NHẬP TÊN
				// ==========================================
				if (string.IsNullOrEmpty(tc.TenTraiCay))
				{
					MessageBox.Show("Vui lòng nhập tên trái cây!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtTenTraiCay.Focus();
					return; // Dừng lại ngay, không chạy tiếp xuống dưới
				}
				// ==========================================
				// 2. Kiểm tra Giá Bán (Bắt lỗi nếu nhập chữ hoặc để trống)
				tc.GiaBan = (float)nudGiaBan.Value;

				// 3. KIỂM TRA LỖI NGUY HIỂM NHẤT: ComboBox Loại Trái Cây
				if (cboLoai.SelectedValue == null)
				{
					MessageBox.Show("Vui lòng chọn Loại trái cây!\n(Nếu danh sách trống, bạn phải vào SQL Server thêm dữ liệu cho bảng LoaiTraiCay trước)", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					return;
				}
				tc.MaLoai = (int)cboLoai.SelectedValue;

				// 4. Các thông tin chuỗi (Text)
				tc.DonViTinh = txtDonViTinh.Text.Trim();
				tc.XuatXu = txtXuatXu.Text.Trim();
				tc.HanSuDung = dtpHanSuDung.Value;

				// 5. Kiểm tra ComboBox Trạng Thái
				if (cboTrangThai.SelectedIndex < 0)
				{
					MessageBox.Show("Vui lòng chọn Trạng thái kinh doanh!", "Thông báo");
					return;
				}
				tc.TrangThai = (cboTrangThai.SelectedIndex == 0);

				// 6. Kiểm tra Số lượng tồn (Bắt lỗi nếu nhập chữ)
				int sl;
				if (string.IsNullOrWhiteSpace(txtSoLuongTon.Text))
				{
					sl = 0; // Nếu để trống thì mặc định là 0
				}
				else if (!int.TryParse(txtSoLuongTon.Text, out sl))
				{
					MessageBox.Show("Số lượng tồn phải là số nguyên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtSoLuongTon.Focus();
					return;
				}
				tc.SoLuongTon = sl;

				// 7. Xử lý Copy file ảnh vào thư mục của phần mềm
				if (picHinhAnh.Tag != null && !string.IsNullOrEmpty(tenFileAnhDuocChon))
				{
					string duongDanGoc = picHinhAnh.Tag.ToString();

					// Tạo đường dẫn tới thư mục: bin/Debug/HinhAnh/TraiCay
					string thuMucDich = Path.Combine(Application.StartupPath, "HinhAnh", "TraiCay");

					// Nếu thư mục này chưa tồn tại thì tự động tạo mới
					if (!Directory.Exists(thuMucDich))
					{
						Directory.CreateDirectory(thuMucDich);
					}

					// MẸO PRO: Gắn thêm Mã Trái Cây vào trước tên file để tránh trùng tên
					// Ví dụ: Nhập 2 loại táo khác nhau cùng chọn ảnh tên "tao.png" sẽ bị lỗi đè file
					// Đổi thành: "1_tao.png" và "2_tao.png"
					string tenFileMoi = txtMaTraiCay.Text + "_" + tenFileAnhDuocChon;
					string duongDanDich = Path.Combine(thuMucDich, tenFileMoi);

					// Lệnh copy file ảnh (true = cho phép ghi đè nếu trùng)
					File.Copy(duongDanGoc, duongDanDich, true);

					// Gán tên file mới này cho đối tượng để lưu xuống SQL
					tc.HinhAnh = tenFileMoi;
				}
				else
				{
					tc.HinhAnh = ""; // Không chọn ảnh thì lưu rỗng
				}

				// 8. Đẩy xuống BUS
				if (TraiCayBUS.ThemTraiCay(tc))
				{
					MessageBox.Show("Thêm trái cây mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadDanhSach(); // Cập nhật lại bảng
					btnLamMoi_Click(sender, e); // Xóa trắng các ô nhập
				}
			}
			catch (Exception ex)
			{
				// Nếu lỗi từ SQL (như sai kiểu dữ liệu, thiếu cột) sẽ hiện rõ ở đây
				MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		private void btnLamMoi_Click(object sender, EventArgs e)
		{
			// 1. Dọn dẹp giao diện (Đoạn này giữ nguyên của Tân)
			dgvTraiCay.ClearSelection();
			txtTenTraiCay.Clear();
			nudGiaBan.Value = 0;
			txtDonViTinh.Clear();
			txtXuatXu.Clear();
			txtSoLuongTon.Text = "0";
			dtpHanSuDung.Value = DateTime.Now;

			if (cboLoai.Items.Count > 0) cboLoai.SelectedIndex = 0;
			if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;

			picHinhAnh.Image = null;
			tenFileAnhDuocChon = "";

			// ==========================================
			// 2. LẤY MÃ MỚI Y CHANG NHƯ KHÁCH HÀNG (Chuẩn 3 lớp)
			// ==========================================

			// Gọi tầng BUS xuống SQL hỏi xem số tiếp theo là mấy
			int maMoi = TraiCayBUS.LayMaTiepTheo(); // (Hoặc TraiCayBUS.LayMaTiepTheo() tùy Tân đặt)

			// Dùng class DinhDang ép số đó thành chữ TC001
			txtMaTraiCay.Text = DinhDang.MaTraiCay(maMoi);

			// Khóa ô mã lại
			txtMaTraiCay.ReadOnly = true;
			// THÊM 2 DÒNG NÀY SAU KHI GÁN MÃ
			btnThem.Enabled = true;  // Form sạch -> Cho phép Thêm
			btnSua.Enabled = false;  // Form sạch -> Khóa Sửa
			txtTenTraiCay.Focus();
		}

		private void dgvTraiCay_SelectionChanged(object sender, EventArgs e)
		{
			if (dgvTraiCay.SelectedRows.Count > 0)
			{
				TraiCayDTO tc = dgvTraiCay.SelectedRows[0].DataBoundItem as TraiCayDTO;

				if (tc != null)
				{
					// Lấy cái thuộc tính "HienThi" gán vào TextBox
					txtMaTraiCay.Text = tc.MaTCHienThi;
					txtMaTraiCay.Tag = tc.MaTraiCay;    // Giấu số ID thật vào Tag
					txtTenTraiCay.Text = tc.TenTraiCay;
					nudGiaBan.Value = (decimal)tc.GiaBan;
					txtDonViTinh.Text = tc.DonViTinh;
					txtXuatXu.Text = tc.XuatXu;
					txtSoLuongTon.Text = tc.SoLuongTon.ToString();
					dtpHanSuDung.Value = tc.HanSuDung;
					cboLoai.SelectedValue = tc.MaLoai;
					cboTrangThai.SelectedIndex = tc.TrangThai ? 0 : 1;
					// THÊM 2 DÒNG NÀY VÀO CUỐI KHỐI IF
					btnThem.Enabled = false; // Đang chọn trái cây cũ -> Khóa Thêm
					btnSua.Enabled = true;   // Mở Sửa
											 // XỬ LÝ LOAD HÌNH ẢNH
					tenFileAnhDuocChon = tc.HinhAnh;
					if (!string.IsNullOrEmpty(tc.HinhAnh))
					{
						// SỬA LẠI ĐƯỜNG DẪN THEO ĐÚNG Ý TÂN LÀ HinhAnh/TraiCay
						string duongDanAnh = Path.Combine(Application.StartupPath, "HinhAnh", "TraiCay", tc.HinhAnh);

						if (File.Exists(duongDanAnh))
						{
							using (FileStream fs = new FileStream(duongDanAnh, FileMode.Open, FileAccess.Read))
							{
								picHinhAnh.Image = Image.FromStream(fs);
							}
							// Gắn lại Tag để lỡ người dùng bấm Sửa mà không đổi ảnh thì không bị lỗi
							picHinhAnh.Tag = duongDanAnh;
						}
						else
						{
							picHinhAnh.Image = null;
						}
					}
					else
					{
						picHinhAnh.Image = null;
						picHinhAnh.Tag = null;
					}
				}
			}
		}

		private void btnChonAnh_Click(object sender, EventArgs e)
		{
			OpenFileDialog ofd = new OpenFileDialog();
			ofd.Title = "Chọn hình ảnh sản phẩm";
			ofd.Filter = "Image Files(*.jpg; *.jpeg; *.png)|*.jpg; *.jpeg; *.png";

			if (ofd.ShowDialog() == DialogResult.OK)
			{
				// Hiển thị lên PictureBox
				using (FileStream fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read))
				{
					picHinhAnh.Image = Image.FromStream(fs);
				}

				// Lưu lại đường dẫn gốc để lúc bấm nút THÊM mình copy vào thư mục Images của phần mềm
				picHinhAnh.Tag = ofd.FileName;
				tenFileAnhDuocChon = Path.GetFileName(ofd.FileName); // Chỉ lấy tên file (VD: tao.png)
			}
		}

		private void btnSua_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Kiểm tra xem người dùng đã chọn dòng nào thông qua Tag chưa
				if (txtMaTraiCay.Tag == null)
				{
					MessageBox.Show("Vui lòng chọn một trái cây trong danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}

				TraiCayDTO tc = new TraiCayDTO();

				// QUAN TRỌNG: Lấy mã ID số nguyên từ túi Tag thay vì ép kiểu từ Text
				tc.MaTraiCay = (int)txtMaTraiCay.Tag;

				// 2. Lấy các thông tin từ giao diện
				tc.TenTraiCay = txtTenTraiCay.Text.Trim();
				if (string.IsNullOrEmpty(tc.TenTraiCay))
				{
					MessageBox.Show("Vui lòng nhập tên trái cây!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
					txtTenTraiCay.Focus();
					return;
				}

				tc.GiaBan = (float)nudGiaBan.Value;

				if (cboLoai.SelectedValue == null)
				{
					MessageBox.Show("Vui lòng chọn Loại trái cây!", "Cảnh báo");
					return;
				}
				tc.MaLoai = (int)cboLoai.SelectedValue;

				tc.DonViTinh = txtDonViTinh.Text.Trim();
				tc.XuatXu = txtXuatXu.Text.Trim();
				tc.HanSuDung = dtpHanSuDung.Value;

				if (cboTrangThai.SelectedIndex < 0)
				{
					MessageBox.Show("Vui lòng chọn Trạng thái!", "Cảnh báo");
					return;
				}
				tc.TrangThai = (cboTrangThai.SelectedIndex == 0);

				// Số lượng tồn
				tc.SoLuongTon = int.Parse(txtSoLuongTon.Text);

				// ==========================================
				// 3. LOGIC XỬ LÝ HÌNH ẢNH
				// ==========================================

				// Lấy lại đối tượng cũ đang chọn trên bảng để lấy tên file ảnh cũ
				TraiCayDTO tcCu = (TraiCayDTO)dgvTraiCay.SelectedRows[0].DataBoundItem;
				tc.HinhAnh = tcCu.HinhAnh;

				// Nếu có chọn ảnh mới (Tân dùng picHinhAnh.Tag để giữ đường dẫn file vừa chọn)
				if (picHinhAnh.Tag != null)
				{
					string duongDanGoc = picHinhAnh.Tag.ToString();
					string thuMucDich = Path.Combine(Application.StartupPath, "HinhAnh", "TraiCay");

					if (!duongDanGoc.StartsWith(thuMucDich))
					{
						if (!Directory.Exists(thuMucDich)) Directory.CreateDirectory(thuMucDich);

						// Dùng mã số nguyên (ID thật) để đặt tên file cho chuẩn
						string tenFileMoi = tc.MaTraiCay + "_" + Path.GetFileName(duongDanGoc);
						string duongDanDich = Path.Combine(thuMucDich, tenFileMoi);

						File.Copy(duongDanGoc, duongDanDich, true);
						tc.HinhAnh = tenFileMoi;
					}
				}

				// 4. Gọi tầng BUS thực thi
				if (TraiCayBUS.SuaTraiCay(tc))
				{
					MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					LoadDanhSach();
					btnLamMoi_Click(sender, e);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnThemLoai_Click(object sender, EventArgs e)
		{
			frmLoaiTraiCay frm = new frmLoaiTraiCay();

			// Mở form nhỏ lên, chờ người dùng thao tác. 
			// Nếu họ lưu thành công (DialogResult.OK) thì mình Load lại cái ComboBox
			if (frm.ShowDialog() == DialogResult.OK)
			{
				LoadLoaiTraiCay(); // Hàm Tân đã viết sẵn từ trước
								   // 2. THÊM DÒNG NÀY: Cập nhật luôn cái bảng ở Tab 2
				LoadDGVLoaiTraiCay();

				// 3. (Tùy chọn) Gọi luôn hàm lấy mã mới cho Tab 2 để nó đồng bộ
				btnLamMoiLoai_Click(null, null);
			}
		}

		// Hàm này để gọi mỗi khi cần làm mới lại bảng
		private void LoadDGVLoaiTraiCay()
		{
			try
			{
				// THÊM 1 DÒNG NÀY ĐỂ ÉP CHỌN NGUYÊN DÒNG
				dgvLoaiTraiCay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

				dgvLoaiTraiCay.DataSource = LoaiTraiCayBUS.LayDanhSachLoaiTraiCay();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		// Click vào bảng -> Bắn dữ liệu lên TextBox
		private void dgvLoaiTraiCay_SelectionChanged(object sender, EventArgs e)
		{
			try
			{
				if (dgvLoaiTraiCay.SelectedRows.Count > 0)
				{
					LoaiTraiCayDTO loaiDuocChon = dgvLoaiTraiCay.SelectedRows[0].DataBoundItem as LoaiTraiCayDTO;
					if (loaiDuocChon != null)
					{
						txtMaLoai.Text = loaiDuocChon.MaLoai.ToString();
						txtTenLoai.Text = loaiDuocChon.TenLoai;
						// THÊM 2 DÒNG NÀY VÀO ĐÂY
						btnThemLoai2.Enabled = false; // Khóa Thêm (Lưu ý: nút này Tân đặt tên là btnThemLoai2)
						btnSuaLoai.Enabled = true;    // Mở Sửa
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi: " + ex.Message);
			}
		}

		private void btnLamMoiLoai_Click(object sender, EventArgs e)
		{
			try
			{
				// Tự động lấy mã tiếp theo dán vào ô Mã
				txtMaLoai.Text = LoaiTraiCayBUS.LayMaMoi().ToString();

				// Xóa rỗng ô Tên và đưa con trỏ chuột vào đó
				txtTenLoai.Clear();
				// THÊM 2 DÒNG NÀY VÀO ĐÂY
				btnThemLoai2.Enabled = true;  // Form sạch -> Mở Thêm
				btnSuaLoai.Enabled = false;   // Khóa Sửa
				txtTenLoai.Focus();


				// Bỏ chọn dưới bảng cho sạch sẽ
				dgvLoaiTraiCay.ClearSelection();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnThemLoai2_Click(object sender, EventArgs e)
		{
			try
			{
				// Tạo đối tượng chứa dữ liệu
				LoaiTraiCayDTO loaiMoi = new LoaiTraiCayDTO();
				loaiMoi.TenLoai = txtTenLoai.Text.Trim(); // Bỏ tên vào đối tượng

				// Quăng cả đối tượng xuống BUS
				if (LoaiTraiCayBUS.ThemLoaiTraiCay(loaiMoi))
				{
					MessageBox.Show("Thêm thành công!");
					LoadDGVLoaiTraiCay();
					LoadLoaiTraiCay();    // <--- THÊM DÒNG NÀY ĐỂ CẬP NHẬT TAB 1
					btnLamMoiLoai_Click(null, null);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnSuaLoai_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrEmpty(txtMaLoai.Text))
				{
					MessageBox.Show("Vui lòng chọn loại để sửa!"); return;
				}

				// Tạo đối tượng và nhét cả Mã lẫn Tên vào
				LoaiTraiCayDTO loaiSua = new LoaiTraiCayDTO();
				loaiSua.MaLoai = int.Parse(txtMaLoai.Text);
				loaiSua.TenLoai = txtTenLoai.Text.Trim();

				// Quăng đối tượng xuống BUS
				if (LoaiTraiCayBUS.SuaLoaiTraiCay(loaiSua))
				{
					MessageBox.Show("Cập nhật thành công!");
					LoadDGVLoaiTraiCay();
					LoadLoaiTraiCay(); // <--- TÂN THÊM DÒNG NÀY VÀO LÀ XONG
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void txtTimKiem_TextChanged(object sender, EventArgs e)
		{
			string tuKhoa = txtTimKiem.Text.Trim();

			// Nếu xóa hết chữ trong ô tìm kiếm thì load lại bảng như bình thường
			if (string.IsNullOrEmpty(tuKhoa))
			{
				dgvTraiCay.DataSource = TraiCayBUS.LayDanhSachTraiCay();
			}
			else
			{
				// Có chữ thì gọi hàm tìm kiếm
				dgvTraiCay.DataSource = TraiCayBUS.TimKiem(tuKhoa);
			}
		}
	}
}
