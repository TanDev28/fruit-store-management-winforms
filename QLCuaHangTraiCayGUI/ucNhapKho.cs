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
	public partial class ucNhapKho : UserControl
	{
		// 1. Tạo một biến toàn cục trong ucNhapKho để chứa thông tin người đăng nhập
		private NhanVienDTO nvLapPhieu;
		// Khai báo một giỏ hàng rỗng để chứa các món chuẩn bị nhập
		private List<ChiTietPhieuNhapDTO> gioHang = new List<ChiTietPhieuNhapDTO>();
		// 2. Sửa lại hàm khởi tạo để ép nó phải nhận vào thông tin nhân viên
		public ucNhapKho(NhanVienDTO nv)
		{
			InitializeComponent();
			this.nvLapPhieu = nv; // Nhận dữ liệu từ form chủ truyền sang và cất đi
		}

		private void ucNhapKho_Load(object sender, EventArgs e)
		{
			// THAY ĐỔI ĐOẠN NÀY ĐỂ MẶC ĐỊNH LÀ ĐẦU THÁNG ĐẾN HÔM NAY
			dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
			dtpDenNgay.Value = DateTime.Now;
			// 1. Tự động sinh mã phiếu
			txtMaPN.Text = PhieuNhapBUS.LayMaTuDong();

			// 2. Set ngày hiện tại
			dtpNgayNhap.Value = DateTime.Now;

			// 3. THAY VÌ GÁN CỨNG, BÂY GIỜ LẤY TÊN TỪ BIẾN nvLapPhieu RA
			if (nvLapPhieu != null)
			{
				txtNhanVien.Text = nvLapPhieu.TenNV;
			}

			// TẮT TÍNH NĂNG TỰ ĐỘNG ĐẺ CỘT CHO CẢ 4 BẢNG
			dgvTimKiemTraiCay.AutoGenerateColumns = false;
			dgvChiTietPhieuNhap.AutoGenerateColumns = false;

			// THÊM 2 DÒNG NÀY CHO TAB LỊCH SỬ:
			dgvLichSuPhieuNhap.AutoGenerateColumns = false;
			dgvChiTietLichSu.AutoGenerateColumns = false;
			dgvTimKiemTraiCay.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			dgvChiTietPhieuNhap.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			dgvLichSuPhieuNhap.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			dgvChiTietLichSu.CellBorderStyle = DataGridViewCellBorderStyle.Single;


			// Load danh sách Nhà Cung Cấp vào ComboBox
			cboNhaCungCap.DataSource = NhaCungCapBUS.LayDanhSach();
			cboNhaCungCap.DisplayMember = "TenNCC"; // Chữ hiển thị ra màn hình cho người ta chọn
			cboNhaCungCap.ValueMember = "MaNCC";    // Giá trị ngầm bên dưới (để lát nữa lấy mã lưu SQL)
			// Thêm dòng này để form vừa mở lên là có trái cây để chọn luôn
			LoadTraiCayTimKiem();
		}

		private void LoadTraiCayTimKiem()
		{
			// Gọi hàm lấy tất cả trái cây từ BUS (Hàm mà hồi trước Tân đã viết)
			// Truyền true hoặc false tùy vào việc Tân muốn hiện cả trái cây đã ngưng bán hay không. 
			// Nhập kho thì nên lấy tất cả (true) lỡ muốn nhập lại hàng cũ.
			List<TraiCayDTO> lstTraiCay = TraiCayBUS.LayDanhSachTraiCay(true);

			// Đổ dữ liệu vào DataGridView bên trái
			dgvTimKiemTraiCay.DataSource = lstTraiCay;
		}

		private void txtTimKiemSanPham_TextChanged(object sender, EventArgs e)
		{
			string tuKhoa = txtTimKiemSanPham.Text.Trim();

			if (string.IsNullOrEmpty(tuKhoa))
			{
				// Nếu xóa hết chữ, load lại toàn bộ
				LoadTraiCayTimKiem();
			}
			else
			{
				// Nếu có chữ, gọi hàm tìm kiếm và đổ lại vào bảng
				dgvTimKiemTraiCay.DataSource = TraiCayBUS.TimKiem(tuKhoa);
			}
		}

		private void btnThemVaoPhieu_Click(object sender, EventArgs e)
		{
			if (dgvTimKiemTraiCay.CurrentRow == null)
			{
				MessageBox.Show("Vui lòng chọn một trái cây từ danh sách để nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// LẤY ĐỐI TƯỢNG ĐANG CHỌN (Khắc phục hoàn toàn lỗi Format)
			TraiCayDTO tcChon = dgvTimKiemTraiCay.CurrentRow.DataBoundItem as TraiCayDTO;

			if (tcChon == null) return;

			int maTC = tcChon.MaTraiCay; // Lấy ra đúng số nguyên (1, 2, 3...) không bị dính chữ "TC"
			string tenTC = tcChon.TenTraiCay;

			int soLuong = (int)nudSoLuong.Value;
			double giaNhap = (double)nudGiaNhap.Value;

			// === PHẦN LOGIC GIỎ HÀNG GIỮ NGUYÊN ===
			var monHang = gioHang.FirstOrDefault(x => x.MaTraiCay == maTC);
			if (monHang != null)
			{
				monHang.SoLuong += soLuong;
				monHang.GiaNhap = giaNhap;
			}
			else
			{
				ChiTietPhieuNhapDTO chiTietMoi = new ChiTietPhieuNhapDTO();
				chiTietMoi.MaTraiCay = maTC;
				chiTietMoi.TenTraiCay = tenTC;
				chiTietMoi.SoLuong = soLuong;
				chiTietMoi.GiaNhap = giaNhap;

				gioHang.Add(chiTietMoi);
			}

			// Cập nhật giao diện
			dgvChiTietPhieuNhap.DataSource = null;
			dgvChiTietPhieuNhap.DataSource = gioHang;
			TinhTongTien();

			// Reset Label và Numeric
			txtTimKiemSanPham.Clear();
			lblMaTC_Chon.Text = "Mã: ...";
			lblTenTC_Chon.Text = "Tên trái cây: ...";
			nudSoLuong.Value = 1;
			nudGiaNhap.Value = 0;
		}

		private void TinhTongTien()
		{
			// Dùng LINQ để cộng tất cả Thành Tiền trong giỏ hàng lại
			double tongTien = gioHang.Sum(x => x.ThanhTien);

			// Hiển thị lên TextBox, định dạng "N0" để có dấu phẩy (VD: 1,500,000)
			txtTongTien.Text = tongTien.ToString("N0") + " VNĐ";
		}

		private void dgvTimKiemTraiCay_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			// Bỏ qua nếu click vào tiêu đề cột (dòng -1)
			if (e.RowIndex < 0) return;

			// LẤY TRỰC TIẾP ĐỐI TƯỢNG DTO TỪ DÒNG ĐƯỢC CHỌN (Tuyệt chiêu DataBoundItem)
			TraiCayDTO tcChon = dgvTimKiemTraiCay.CurrentRow.DataBoundItem as TraiCayDTO;

			if (tcChon != null)
			{
				// Hiển thị lên 2 cái Label cho người dùng xem
				lblMaTC_Chon.Text = "Mã: " + tcChon.MaTCHienThi;
				lblTenTC_Chon.Text = "Tên trái cây: " + tcChon.TenTraiCay;

				// Gợi ý luôn cái Giá Bán hiện tại cho họ (Nếu Tân muốn họ tham khảo)
				//nudGiaNhap.Value = (decimal)tcChon.GiaBan; // Mở comment nếu muốn dùng
			}
		}

		private void dgvChiTietPhieuNhap_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			// 1. Kiểm tra xem người dùng có nhấn đúng vào cột "Xóa" không
			// (colXoa là tên Tân đặt cho cột nút bấm)
			if (dgvChiTietPhieuNhap.Columns[e.ColumnIndex].Name == "colXoa" && e.RowIndex >= 0)
			{
				// 2. Lấy đối tượng đang chọn ở dòng đó
				ChiTietPhieuNhapDTO itemXoa = dgvChiTietPhieuNhap.Rows[e.RowIndex].DataBoundItem as ChiTietPhieuNhapDTO;

				if (itemXoa != null)
				{
					// 3. Hỏi xác nhận cho chắc ăn (tránh bấm nhầm)
					DialogResult dr = MessageBox.Show($"Bạn có chắc muốn xóa '{itemXoa.TenTraiCay}' khỏi danh sách?",
													  "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

					if (dr == DialogResult.Yes)
					{
						// 4. Xóa khỏi danh sách gioHang (biến List toàn cục)
						gioHang.Remove(itemXoa);

						// 5. Cập nhật lại DataGridView
						dgvChiTietPhieuNhap.DataSource = null;
						dgvChiTietPhieuNhap.DataSource = gioHang;

						// 6. Tính lại tổng tiền
						TinhTongTien();
					}
				}
			}
		}

		private void btnXacNhanLuu_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Đóng gói thông tin Phiếu Nhập chung
				PhieuNhapDTO pnMoi = new PhieuNhapDTO();
				pnMoi.MaPhieuNhap = txtMaPN.Text;
				pnMoi.NgayNhap = dtpNgayNhap.Value;
				pnMoi.MaNCC = Convert.ToInt32(cboNhaCungCap.SelectedValue);
				pnMoi.MaNV = nvLapPhieu.MaNV; // Lấy từ biến truyền vào lúc đăng nhập
				pnMoi.TongTien = gioHang.Sum(x => x.ThanhTien);

				// 2. Gọi BUS để lưu Phiếu Nhập + Giỏ Hàng
				if (PhieuNhapBUS.ThemPhieuNhap(pnMoi, gioHang))
				{
					// BÁO THÀNH CÔNG VÀ HỎI IN PHIẾU
					DialogResult dr = MessageBox.Show("Đã lưu Phiếu Nhập thành công!\nBạn có muốn in phiếu này không?",
													  "In hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

					if (dr == DialogResult.Yes)
					{
						frmInPhieu frm = new frmInPhieu();
						// Truyền dữ liệu sang Form In
						string tenNCC = cboNhaCungCap.Text; // Lấy chữ đang hiển thị trên ComboBox
						string tenNV = txtNhanVien.Text;    // Lấy chữ trên TextBox nhân viên

						frm.InPhieu(pnMoi, gioHang, tenNCC, tenNV);
						frm.ShowDialog(); // Hiện form in lên
					}

					// 3. LÀM MỚI LẠI TOÀN BỘ GIAO DIỆN SAU KHI LƯU
					gioHang.Clear(); // Đổ bỏ giỏ hàng
					dgvChiTietPhieuNhap.DataSource = null; // Xóa bảng chi tiết
					txtTongTien.Text = "0 VNĐ";

					// Sinh mã phiếu mới cho lần nhập tiếp theo (VD: PN...002)
					txtMaPN.Text = PhieuNhapBUS.LayMaTuDong();

					// Load lại bảng trái cây bên trái (Vì lúc này số lượng tồn kho đã được cộng thêm)
					LoadTraiCayTimKiem();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Lỗi Nhập Kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnTimKiem_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Lấy ngày từ 2 cái DatePicker
				DateTime tuNgay = dtpTuNgay.Value;
				DateTime denNgay = dtpDenNgay.Value;

				// 2. Gọi BUS để lấy danh sách
				List<PhieuNhapDTO> dsLichSu = PhieuNhapBUS.LayDanhSachLichSu(tuNgay, denNgay);

				// 3. Đổ vào Bảng Trên
				dgvLichSuPhieuNhap.DataSource = dsLichSu;

				// 4. Mẹo UX: Xóa trắng Bảng Dưới mỗi khi tìm kiếm mới để người dùng không bị nhầm
				dgvChiTietLichSu.DataSource = null;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải lịch sử: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void dgvLichSuPhieuNhap_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				// e.RowIndex >= 0 để đảm bảo người ta không click nhầm vào cái thanh Tiêu đề cột
				if (e.RowIndex >= 0)
				{
					// 1. Lấy ra cái Mã Phiếu Nhập ở dòng vừa click
					// Lưu ý: Chữ "colLS_MaPN" phải GÕ Y CHANG cái Name cột mà Tân đã đặt lúc nãy
					string maPN = dgvLichSuPhieuNhap.Rows[e.RowIndex].Cells["colLS_MaPN"].Value.ToString();

					// 2. Gọi BUS lấy chi tiết của đúng cái mã phiếu đó
					List<ChiTietPhieuNhapDTO> dsChiTiet = ChiTietPhieuNhapBUS.LayChiTietTheoMaPhieu(maPN);

					// 3. Đổ dữ liệu xuống Bảng Dưới
					dgvChiTietLichSu.DataSource = dsChiTiet;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải chi tiết phiếu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnInLaiPhieu_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Kiểm tra xem người dùng đã chọn dòng nào trên bảng Lịch sử chưa
				if (dgvLichSuPhieuNhap.CurrentRow == null || dgvLichSuPhieuNhap.CurrentRow.Index < 0)
				{
					MessageBox.Show("Vui lòng chọn một phiếu nhập ở bảng trên để in!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}

				// 2. Lấy dữ liệu từ dòng đang được bôi đen ở bảng trên
				DataGridViewRow row = dgvLichSuPhieuNhap.CurrentRow;

				// CẢNH BÁO: Tân nhớ check lại mấy cái chữ trong ngoặc kép ["..."] 
				// xem có khớp 100% với cái (Name) của cột Tân đặt hồi nãy không nhé!
				string maPN = row.Cells["colLS_MaPN"].Value.ToString();
				DateTime ngayNhap = Convert.ToDateTime(row.Cells["colLS_NgayNhap"].Value);
				string tenNCC = row.Cells["colLS_TenNCC"].Value.ToString();
				string tenNV = row.Cells["colLS_TenNV"].Value.ToString();
				double tongTien = Convert.ToDouble(row.Cells["colLS_TongTien"].Value);

				// 3. Tạo một DTO "giả" để đóng gói dữ liệu truyền sang Form In
				PhieuNhapDTO pn = new PhieuNhapDTO();
				pn.MaPhieuNhap = maPN;
				pn.NgayNhap = ngayNhap;
				pn.TongTien = tongTien;
				// (Form in chỉ cần lấy Tên NCC và Tên NV để in ra giấy, nên không cần gán Mã ID nữa)

				// 4. Lấy danh sách Trái Cây của cái phiếu đó từ Database
				List<ChiTietPhieuNhapDTO> dsChiTiet = ChiTietPhieuNhapBUS.LayChiTietTheoMaPhieu(maPN);

				if (dsChiTiet == null || dsChiTiet.Count == 0)
				{
					MessageBox.Show("Phiếu này bị lỗi hoặc không có hàng hóa bên trong!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				// 5. Mở Form In thần thánh lên và truyền đạn vào
				frmInPhieu frm = new frmInPhieu();
				frm.InPhieu(pn, dsChiTiet, tenNCC, tenNV);
				frm.ShowDialog();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi in phiếu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
