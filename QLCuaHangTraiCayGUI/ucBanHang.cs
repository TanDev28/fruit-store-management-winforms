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
	public partial class ucBanHang : UserControl
	{
		// 1. Khai báo 1 biến để lưu người đang bán hàng
		private NhanVienDTO nhanVienThuNgan;
		// 2. Sửa lại Constructor để nhận dữ liệu từ Form Trang Chủ truyền sang
		public ucBanHang(NhanVienDTO nv)
		{
			InitializeComponent();

			// Gán người truyền vào cho biến của UserControl
			this.nhanVienThuNgan = nv;
		}

		private void ucBanHang_Load(object sender, EventArgs e)
		{
			// 2. Mặc định là từ ngày 1 đầu tháng đến ngày hiện tại
			dtpTuNgay_LS.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
			dtpDenNgay_LS.Value = DateTime.Now;
			try
			{
				// 1. ĐỔ DỮ LIỆU LÊN COMBOBOX "LOẠI TRÁI CÂY"
				List<LoaiTraiCayDTO> dsLoai = LoaiTraiCayBUS.LayDanhSachLoaiTraiCay();

				// Thêm một dòng "Tất cả" lên đầu danh sách cho xịn
				dsLoai.Insert(0, new LoaiTraiCayDTO { MaLoai = 0, TenLoai = "Tất cả" });

				cboBH_LoaiTraiCay.DataSource = dsLoai;
				cboBH_LoaiTraiCay.DisplayMember = "TenLoai"; // Tên biến từ LoaiTraiCayDTO
				cboBH_LoaiTraiCay.ValueMember = "MaLoai";    // Tên biến từ LoaiTraiCayDTO

				dgvBH_DanhSachTraiCay.CellBorderStyle = DataGridViewCellBorderStyle.Single;
				dgvBH_GioHang.CellBorderStyle = DataGridViewCellBorderStyle.Single;
				dgvLichSuHoaDon.CellBorderStyle = DataGridViewCellBorderStyle.Single;
				dgvChiTietHoaDon_LS.CellBorderStyle = DataGridViewCellBorderStyle.Single;
				// 2. ĐỔ DỮ LIỆU LÊN BẢNG TRÁI CÂY
				LoadDanhSachTraiCay();
				LoadKhachHang();

				// Gọi hàm này để hiện tên NV và Mã HD ngay khi vừa mở tab
				ThietLapThongTinBanDau();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
			}
		}

		// Viết riêng một hàm Load để lát dùng lại cho thanh Tìm kiếm
		private void LoadDanhSachTraiCay()
		{
			List<TraiCayDTO> dsTraiCay = TraiCayBUS.LayDanhSachTraiCay();
			dgvBH_DanhSachTraiCay.AutoGenerateColumns = false;
			dgvBH_DanhSachTraiCay.DataSource = dsTraiCay;
		}

		private void dgvBH_DanhSachTraiCay_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
		{
			// 1. Kiểm tra xem có đúng là máy đang vẽ cột Hình Ảnh không
			if (dgvBH_DanhSachTraiCay.Columns[e.ColumnIndex].Name == "colBH_HinhAnh")
			{
				// 2. "Móc" cái DTO ẩn dưới cái dòng hiện tại lên
				var tc = dgvBH_DanhSachTraiCay.Rows[e.RowIndex].DataBoundItem as QLCuaHangBanTraiCayDTO.TraiCayDTO;

				// 3. Nếu dòng đó có dữ liệu và có tên file ảnh
				if (tc != null && tc.HinhAnh != null && tc.HinhAnh != "")
				{
					// Trỏ đường dẫn vào thư mục bin/Debug/HinhAnh/TraiCay
					string fullPath = System.IO.Path.Combine(Application.StartupPath, "HinhAnh", "TraiCay", tc.HinhAnh);

					// Kiểm tra xem hình có thực sự tồn tại trong ổ cứng không
					if (System.IO.File.Exists(fullPath))
					{
						// Tải ảnh gốc -> tạo bản sao -> hủy ảnh gốc (để không bị khóa file)
						System.Drawing.Image anhGoc = System.Drawing.Image.FromFile(fullPath);
						e.Value = new System.Drawing.Bitmap(anhGoc);
						anhGoc.Dispose();
					}
				}
			}
		}

		private void TinhTongTien()
		{
			double tongTien = 0;

			// Duyệt qua từng dòng trong Giỏ Hàng để cộng dồn tiền
			foreach (DataGridViewRow row in dgvBH_GioHang.Rows)
			{
				if (row.Cells["colBH_GH_ThanhTien"].Value != null)
				{
					tongTien += Convert.ToDouble(row.Cells["colBH_GH_ThanhTien"].Value);
				}
			}

			// In ra màn hình, Format "N0" để có dấu phẩy cho đẹp (VD: 150,000)
			lblBH_TongTien.Text = tongTien.ToString("N0");

			// THÊM DÒNG NÀY VÀO CUỐI CÙNG: 
			// Mỗi khi tổng tiền thay đổi (do thêm, sửa, xóa hàng), phải tính lại tiền thối ngay!
			TinhTienTraLai();
		}

		private void dgvBH_DanhSachTraiCay_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			// Bỏ qua nếu nhân viên lỡ click vào thanh tiêu đề cột (Header)

			if (e.RowIndex < 0) return;

			try
			{

				// 1. LẤY THÔNG TIN TỪ DÒNG VỪA BỊ NHẤP ĐÚP (BẢNG TRÁI)
				DataGridViewRow rowSP = dgvBH_DanhSachTraiCay.Rows[e.RowIndex];
				string ma = rowSP.Cells["colBH_MaTC"].Value.ToString();
				// SỬA CHỖ SỐ 1: Moi thêm cái mã gốc (kiểu int) lên
				int maGoc = Convert.ToInt32(rowSP.Cells["colBH_MaTC_Goc"].Value);
				string ten = rowSP.Cells["colBH_TenTC"].Value.ToString();
				double gia = Convert.ToDouble(rowSP.Cells["colBH_DonGia"].Value);
				int tonKho = Convert.ToInt32(rowSP.Cells["colBH_SoLuongTon"].Value);
				// 2. KIỂM TRA XEM MÓN NÀY ĐÃ CÓ TRONG GIỎ HÀNG CHƯA (BẢNG PHẢI)
				bool daCoTrongGio = false;
				foreach (DataGridViewRow rowGH in dgvBH_GioHang.Rows)

				{

					if (rowGH.Cells["colBH_GH_MaTC"].Value != null &&

					rowGH.Cells["colBH_GH_MaTC"].Value.ToString() == ma)

					{

						// NẾU ĐÃ CÓ -> CỘNG THÊM 1 VÀO SỐ LƯỢNG

						int slHienTai = Convert.ToInt32(rowGH.Cells["colBH_GH_SoLuong"].Value);



						// Check tồn kho xem khách mua lố không

						if (slHienTai + 1 > tonKho)

						{

							MessageBox.Show("Không đủ hàng trong kho để bán thêm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

							return;

						}

						// Cập nhật lại số lượng và thành tiền

						rowGH.Cells["colBH_GH_SoLuong"].Value = slHienTai + 1;
						rowGH.Cells["colBH_GH_ThanhTien"].Value = (slHienTai + 1) * gia;
						daCoTrongGio = true;
						break; // Tìm thấy rồi thì thoát vòng lặp cho nhẹ máy

					}
				}

				// 3. NẾU MÓN NÀY HOÀN TOÀN MỚI
				if (daCoTrongGio == false)
				{
					// (Thực ra hàm Load mình đã lọc tồn > 0 rồi, nhưng cứ check lại cho chắc)

					if (tonKho < 1)
					{
						MessageBox.Show("Món này đã hết hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
						return;
					}
					// SỬA CHỖ SỐ 2: Nhét cái maGoc vào đúng vị trí cột thứ 2 (giữa ma và ten)
					// Thứ tự bây giờ khớp 100% hình của Tân: Mã, Mã Gốc, Tên, Giá, SL, Thành Tiền
					dgvBH_GioHang.Rows.Add(ma, maGoc, ten, gia, 1, gia);
				}

				// 4. GỌI HÀM CỘNG TIỀN
				TinhTongTien();
			}

			catch (Exception ex)
			{
				MessageBox.Show("Lỗi khi thêm vào giỏ hàng: " + ex.Message);

			}
		}

		private void dgvBH_GioHang_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			// 1. Kiểm tra xem có đúng là đang sửa cột Số Lượng không
			if (e.RowIndex >= 0 && dgvBH_GioHang.Columns[e.ColumnIndex].Name == "colBH_GH_SoLuong")
			{
				try
				{
					DataGridViewRow rowGH = dgvBH_GioHang.Rows[e.RowIndex];
					string maTC = rowGH.Cells["colBH_GH_MaTC"].Value.ToString();
					int slMoi = Convert.ToInt32(rowGH.Cells["colBH_GH_SoLuong"].Value);
					double donGia = Convert.ToDouble(rowGH.Cells["colBH_GH_DonGia"].Value);

					// 2. TÌM SỐ LƯỢNG TỒN THỰC TẾ
					// Cách dễ nhất: Duyệt bảng bên trái để tìm món này còn bao nhiêu
					int tonKho = 0;
					foreach (DataGridViewRow rowSP in dgvBH_DanhSachTraiCay.Rows)
					{
						if (rowSP.Cells["colBH_MaTC"].Value.ToString() == maTC)
						{
							tonKho = Convert.ToInt32(rowSP.Cells["colBH_SoLuongTon"].Value);
							break;
						}
					}

					// 3. SO SÁNH VÀ CHẶN
					if (slMoi > tonKho)
					{
						MessageBox.Show("Số lượng nhập (" + slMoi + ") vượt quá tồn kho hiện có (" + tonKho + ")!", "Cảnh báo");

						// Nếu quá thì ép nó về số lượng tối đa có thể bán hoặc về 1
						rowGH.Cells["colBH_GH_SoLuong"].Value = tonKho;
						slMoi = tonKho;
					}
					else if (slMoi <= 0)
					{
						MessageBox.Show("Số lượng phải lớn hơn 0!");
						rowGH.Cells["colBH_GH_SoLuong"].Value = 1;
						slMoi = 1;
					}

					// 4. Tính lại tiền sau khi đã kiểm tra xong
					rowGH.Cells["colBH_GH_ThanhTien"].Value = slMoi * donGia;
					TinhTongTien();
				}
				catch
				{
					// Nếu nhân viên gõ bậy bạ không phải số
				}
			}
		}

		private void dgvBH_GioHang_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{
			// Kiểm tra xem có đúng là nhấn vào cột Nút Xóa không
			if (e.RowIndex >= 0 && dgvBH_GioHang.Columns[e.ColumnIndex].Name == "colBH_GH_Xoa")
			{
				// Hỏi lại cho chắc (Tùy Tân, có thể bỏ qua bước hỏi để nhân viên làm cho nhanh)
				DialogResult dr = MessageBox.Show("Xóa món hàng này khỏi giỏ?", "Xác nhận", MessageBoxButtons.YesNo);

				if (dr == DialogResult.Yes)
				{
					// Xóa dòng hiện tại
					dgvBH_GioHang.Rows.RemoveAt(e.RowIndex);

					// Xóa xong phải tính lại tiền liền
					TinhTongTien();
				}
			}
		}

		// Hàm 1: Bắt khoảnh khắc nhân viên nhấp đúp vào ô để bắt đầu gõ
		private void dgvBH_GioHang_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
		{
			// Kiểm tra xem có đúng là nhân viên đang gõ vào cột Số Lượng không
			if (dgvBH_GioHang.CurrentCell.ColumnIndex == dgvBH_GioHang.Columns["colBH_GH_SoLuong"].Index)
			{
				TextBox txt = e.Control as TextBox;
				if (txt != null)
				{
					// Gỡ sự kiện cũ ra (đề phòng bị gọi chồng chéo nhiều lần)
					txt.KeyPress -= Txt_KeyPress_ChiNhapSo;
					// Gắn sự kiện kiểm tra phím bấm vào
					txt.KeyPress += Txt_KeyPress_ChiNhapSo;
				}
			}
		}

		// Hàm 2: Kiểm tra từng phím bấm của nhân viên
		private void Txt_KeyPress_ChiNhapSo(object sender, KeyPressEventArgs e)
		{
			// char.IsControl: Cho phép xài phím Backspace, Delete, mũi tên...
			// char.IsDigit: Cho phép xài phím số từ 0 đến 9

			if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
			{
				e.Handled = true; // NẾU LÀ CHỮ CÁI HOẶC KÝ TỰ ĐẶC BIỆT -> CHẶN LẠI NGAY LẬP TỨC!
			}
		}

		private void txtBH_TienKhachDua_TextChanged(object sender, EventArgs e)
		{
			TinhTienTraLai();
		}

		private void txtBH_TienKhachDua_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		private void btnBH_ThanhToan_Click(object sender, EventArgs e)
		{
			// 1. CHẶN: Giỏ hàng trống
			if (dgvBH_GioHang.Rows.Count == 0)
			{
				MessageBox.Show("Giỏ hàng đang trống! Vui lòng chọn sản phẩm trước.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			// 2. CHẶN: Quên nhập tiền khách đưa
			if (string.IsNullOrWhiteSpace(txtBH_TienKhachDua.Text))
			{
				MessageBox.Show("Vui lòng nhập số tiền khách đưa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				txtBH_TienKhachDua.Focus();
				return;
			}

			// 3. CHẶN: Khách đưa thiếu tiền
			string chuoiTienTraLai = lblBH_TienTraLai.Text.Replace(",", "").Replace(".", "");
			if (string.IsNullOrWhiteSpace(chuoiTienTraLai)) chuoiTienTraLai = "0";

			double tienTraLai = Convert.ToDouble(chuoiTienTraLai);

			if (tienTraLai < 0)
			{
				MessageBox.Show("Khách đưa chưa đủ tiền! Không thể thanh toán.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
				txtBH_TienKhachDua.Focus();
				return;
			}

			// 4. XÁC NHẬN CHỐT ĐƠN
			DialogResult dr = MessageBox.Show("Xác nhận thanh toán hóa đơn này?", "Chốt đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (dr == DialogResult.Yes)
			{
				try
				{
					// --- BƯỚC 1: TẠO ĐỐI TƯỢNG HÓA ĐƠN ---
					QLCuaHangBanTraiCayDTO.HoaDonDTO hdMoi = new QLCuaHangBanTraiCayDTO.HoaDonDTO();
					hdMoi.MaHoaDon = txtBH_MaHD.Text;

					hdMoi.MaKH = cboBH_KhachHang.SelectedValue != null ? Convert.ToInt32(cboBH_KhachHang.SelectedValue) : 1;
					hdMoi.MaNV = nhanVienThuNgan != null ? nhanVienThuNgan.MaNV : "";
					hdMoi.NgayLap = DateTime.Now;

					hdMoi.TongTien = Convert.ToDouble(lblBH_TongTien.Text.Replace(",", "").Replace(".", ""));
					hdMoi.ThanhToan = Convert.ToDouble(txtBH_TienKhachDua.Text.Replace(",", "").Replace(".", ""));
					hdMoi.PhuongThucThanhToan = "Tiền mặt";

					// --- BƯỚC 2: TẠO DANH SÁCH CHI TIẾT HÓA ĐƠN ---
					System.Collections.Generic.List<QLCuaHangBanTraiCayDTO.ChiTietHoaDonDTO> dsChiTiet = new System.Collections.Generic.List<QLCuaHangBanTraiCayDTO.ChiTietHoaDonDTO>();

					foreach (DataGridViewRow row in dgvBH_GioHang.Rows)
					{
						QLCuaHangBanTraiCayDTO.ChiTietHoaDonDTO ct = new QLCuaHangBanTraiCayDTO.ChiTietHoaDonDTO();
						ct.MaHoaDon = hdMoi.MaHoaDon;
						ct.MaTraiCay = Convert.ToInt32(row.Cells["colBH_GH_MaTC_Goc"].Value);
						ct.SoLuong = Convert.ToInt32(row.Cells["colBH_GH_SoLuong"].Value);

						string donGiaStr = row.Cells["colBH_GH_DonGia"].Value.ToString().Replace(",", "").Replace(".", "");
						ct.GiaBan = (float)Convert.ToDouble(donGiaStr);

						dsChiTiet.Add(ct);
					}

					// --- BƯỚC 3: GỌI TẦNG BUS ĐỂ LƯU XUỐNG SQL ---
					bool thanhCong = QLCuaHangTraiCayBUS.HoaDonBUS.ChotDonHangThanhCong(hdMoi, dsChiTiet);

					if (thanhCong)
					{
						MessageBox.Show("Thanh toán và lưu hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

						// =========================================================
						// BƯỚC 4: GỌI FORM IN BILL (Lấy dữ liệu đẩy qua Report)
						// =========================================================

						// 4.1. Tạo bảng 1 chứa thông tin chung (Dùng System.Data.DataTable cho chắc)
						System.Data.DataTable dtChung = new System.Data.DataTable();
						dtChung.Columns.Add("MaHD", typeof(string));
						dtChung.Columns.Add("NgayLap", typeof(string));
						dtChung.Columns.Add("TenNhanVien", typeof(string));
						dtChung.Columns.Add("TenKhachHang", typeof(string));
						dtChung.Columns.Add("TongTien", typeof(double));
						dtChung.Columns.Add("TienKhachDua", typeof(double));
						dtChung.Columns.Add("TienTraLai", typeof(double));

						dtChung.Rows.Add(hdMoi.MaHoaDon, DateTime.Now.ToString("dd/MM/yyyy HH:mm"), txtBH_TenNV.Text, cboBH_KhachHang.Text,
							Convert.ToDouble(lblBH_TongTien.Text.Replace(",", "").Replace(".", "")),
							Convert.ToDouble(txtBH_TienKhachDua.Text.Replace(",", "").Replace(".", "")),
							Convert.ToDouble(lblBH_TienTraLai.Text.Replace(",", "").Replace(".", "")));

						// 4.2. Tạo bảng 2 chứa chi tiết giỏ hàng
						System.Data.DataTable dtChiTiet = new System.Data.DataTable();
						dtChiTiet.Columns.Add("TenTraiCay", typeof(string));
						dtChiTiet.Columns.Add("SoLuong", typeof(int));
						dtChiTiet.Columns.Add("DonGia", typeof(double));
						dtChiTiet.Columns.Add("ThanhTien", typeof(double));

						foreach (DataGridViewRow row in dgvBH_GioHang.Rows)
						{
							string ten = row.Cells["colBH_GH_TenTC"].Value.ToString();
							int sl = Convert.ToInt32(row.Cells["colBH_GH_SoLuong"].Value);
							double gia = Convert.ToDouble(row.Cells["colBH_GH_DonGia"].Value.ToString().Replace(",", "").Replace(".", ""));
							double tt = Convert.ToDouble(row.Cells["colBH_GH_ThanhTien"].Value.ToString().Replace(",", "").Replace(".", ""));

							dtChiTiet.Rows.Add(ten, sl, gia, tt);
						}

						// 4.3. Mở Form In Bill
						// Lưu ý: Tân phải đảm bảo Form frmInBill đã được code hàm nhận 2 DataTable như tôi chỉ ở tin nhắn trước
						frmInBill frm = new frmInBill(dtChung, dtChiTiet);
						frm.ShowDialog();

						// =========================================================

						// --- BƯỚC 5: LÀM SẠCH GIAO DIỆN (Chỉ chạy sau khi tắt Form In) ---
						dgvBH_GioHang.Rows.Clear();
						txtBH_TienKhachDua.Clear();
						lblBH_TongTien.Text = "0";
						lblBH_TienTraLai.Text = "0";

						LoadDanhSachTraiCay();
						ThietLapThongTinBanDau();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}

		private void TinhTienTraLai()
		{
			try
			{
				// 1. Lấy tổng tiền hiện tại
				double tongTien = 0;
				if (lblBH_TongTien.Text != "")
				{
					tongTien = Convert.ToDouble(lblBH_TongTien.Text.Replace(",", ""));
				}

				// 2. Lấy tiền khách đưa
				double tienKhachDua = 0;
				if (txtBH_TienKhachDua.Text.Trim() != "")
				{
					tienKhachDua = Convert.ToDouble(txtBH_TienKhachDua.Text.Replace(",", ""));
				}

				// 3. Tính tiền trả lại và hiển thị
				double tienTraLai = tienKhachDua - tongTien;
				lblBH_TienTraLai.Text = tienTraLai.ToString("N0");

				if (tienTraLai < 0)
				{
					lblBH_TienTraLai.ForeColor = System.Drawing.Color.Red; // Thiếu tiền
				}
				else
				{
					lblBH_TienTraLai.ForeColor = System.Drawing.Color.Blue; // Đủ tiền
				}
			}
			catch
			{
				lblBH_TienTraLai.Text = "0";
			}
		}

		private void txtBH_TimKiem_TextChanged(object sender, EventArgs e)
		{
			string tuKhoa = txtBH_TimKiem.Text.Trim();

			// Nếu xóa hết chữ thì gọi lại hàm Load ban đầu (chỉ hiển thị hàng đang bán)
			if (string.IsNullOrEmpty(tuKhoa))
			{
				LoadDanhSachTraiCay();
			}
			else
			{
				// 1. Gọi hàm tìm kiếm cũ của Tân (Nó sẽ moi cả hàng hết tồn kho lên)
				var dsTimKiem = TraiCayBUS.TimKiem(tuKhoa);

				// 2. Lọc lại: Chỉ lấy những trái đang kinh doanh VÀ tồn kho > 0
				var dsDangBan = new System.Collections.Generic.List<QLCuaHangBanTraiCayDTO.TraiCayDTO>();
				foreach (var tc in dsTimKiem)
				{
					if (tc.TrangThai == true && tc.SoLuongTon > 0)
					{
						dsDangBan.Add(tc);
					}
				}

				// 3. Đổ lên bảng
				dgvBH_DanhSachTraiCay.DataSource = dsDangBan;
			}
		}

		private void cboBH_LoaiTraiCay_SelectedIndexChanged(object sender, EventArgs e)
		{
			// Rào lỗi lúc Form mới mở, ComboBox chưa kịp load dữ liệu
			if (cboBH_LoaiTraiCay.SelectedValue != null && cboBH_LoaiTraiCay.SelectedValue is int)
			{
				int maLoai = Convert.ToInt32(cboBH_LoaiTraiCay.SelectedValue);

				// Nếu nhân viên chọn dòng "Tất cả" (Mã = 0 như lúc mình quy định)
				if (maLoai == 0)
				{
					LoadDanhSachTraiCay(); // Load lại toàn bộ đồ đang bán
				}
				else
				{
					// Lấy danh sách đang bán (truyền false theo hàm DAO của Tân)
					var dsTraiCay = TraiCayBUS.LayDanhSachTraiCay(false);

					// Lọc ra những món thuộc đúng Loại đó VÀ còn hàng
					var dsLoc = new System.Collections.Generic.List<QLCuaHangBanTraiCayDTO.TraiCayDTO>();
					foreach (var tc in dsTraiCay)
					{
						if (tc.MaLoai == maLoai && tc.SoLuongTon > 0)
						{
							dsLoc.Add(tc);
						}
					}

					dgvBH_DanhSachTraiCay.DataSource = dsLoc;
				}
			}
		}

		private void ThietLapThongTinBanDau()
		{
			// 1. Hiển thị tên nhân viên đang trực (nhanVienThuNgan đã nhận từ Form chính)
			if (nhanVienThuNgan != null)
			{
				txtBH_TenNV.Text = nhanVienThuNgan.TenNV;
			}

			// 2. Tạo Mã Hóa Đơn Tự Động
			string ngayHienTai = DateTime.Now.ToString("yyMMdd"); // VD: 260419

			// Gọi BUS lấy số lượng hóa đơn đã có trong ngày
			int stt = HoaDonBUS.LaySoHoaDonTrongNgay(ngayHienTai) + 1;

			// Ghép mã: HD + 260419 + 001 (D3 là định dạng 3 chữ số)
			txtBH_MaHD.Text = "HD" + ngayHienTai + stt.ToString("D3");
		}

		private void LoadKhachHang()
		{
			try
			{
				var dsKhach = KhachHangBUS.LayDanhSach();

				cboBH_KhachHang.DataSource = dsKhach;

				// ĐÃ CHỈNH LẠI CHUẨN XÁC THEO DTO
				cboBH_KhachHang.DisplayMember = "TenKH";
				cboBH_KhachHang.ValueMember = "MaKH";
				cboBH_KhachHang.DropDownStyle = ComboBoxStyle.DropDown;
				cboBH_KhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
				cboBH_KhachHang.AutoCompleteSource = AutoCompleteSource.ListItems;

				if (dsKhach.Count > 0)
				{
					cboBH_KhachHang.SelectedIndex = 0; // Mặc định chọn người đầu tiên (Khách vãng lai)
				}
			}
			catch (System.Exception ex)
			{
				System.Windows.Forms.MessageBox.Show("Lỗi load khách hàng: " + ex.Message);
			}
		}

		private void btnBH_ThemKhach_Click(object sender, EventArgs e)
		{
			// 1. Mở form thêm khách
			frmThemKhachNhanh frm = new frmThemKhachNhanh();
			frm.ShowDialog();

			// 2. Nếu Form kia đóng lại và báo OK (thêm thành công)
			if (frm.DialogResult == DialogResult.OK)
			{
				// Load lại danh sách để kéo ông khách mới từ DB lên
				LoadKhachHang();

				// Ép cái ComboBox chọn ngay lập tức cái ông vừa được thêm
				cboBH_KhachHang.SelectedValue = frm.MaKhachMoi;
			}
		}

		private void btnTimKiem_LS_Click(object sender, EventArgs e)
		{
			try
			{
				DateTime tuNgay = dtpTuNgay_LS.Value;
				DateTime denNgay = dtpDenNgay_LS.Value;

				// Gọi BUS lấy danh sách Hóa Đơn
				List<HoaDonDTO> dsLichSu = HoaDonBUS.LayDanhSachLichSu(tuNgay, denNgay);

				// Đổ vào Bảng Trên (Tắt tự động đẻ cột)
				dgvLichSuHoaDon.AutoGenerateColumns = false;
				dgvLichSuHoaDon.DataSource = dsLichSu;

				// UX: Xóa trắng Bảng Dưới khi tìm kiếm mới
				dgvChiTietHoaDon_LS.DataSource = null;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải lịch sử bán hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void dgvLichSuHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			try
			{
				if (e.RowIndex >= 0)
				{
					// Móc DTO từ dòng vừa click lên (Cách này không sợ sai tên cột)
					HoaDonDTO hdChon = dgvLichSuHoaDon.Rows[e.RowIndex].DataBoundItem as HoaDonDTO;

					if (hdChon != null)
					{
						// Gọi BUS lấy chi tiết
						List<ChiTietHoaDonDTO> dsChiTiet = ChiTietHoaDonBUS.LayChiTietTheoMaHoaDon(hdChon.MaHoaDon);

						// Đổ dữ liệu xuống Bảng Dưới
						dgvChiTietHoaDon_LS.AutoGenerateColumns = false;
						dgvChiTietHoaDon_LS.DataSource = dsChiTiet;
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}

		private void btnInLaiHoaDon_Click(object sender, EventArgs e)
		{
			try
			{
				// 1. Kiểm tra xem Tân đã chọn hóa đơn nào trên bảng chưa
				if (dgvLichSuHoaDon.CurrentRow == null)
				{
					MessageBox.Show("Vui lòng chọn một hóa đơn từ danh sách để in lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
					return;
				}

				// 2. Móc cái DTO của dòng đang chọn lên (Lấy toàn bộ thông tin ẩn bên dưới)
				HoaDonDTO hd = dgvLichSuHoaDon.CurrentRow.DataBoundItem as HoaDonDTO;

				if (hd != null)
				{
					// 3. Lấy lại danh sách trái cây của hóa đơn này từ Database (Gọi BUS mình vừa làm)
					List<ChiTietHoaDonDTO> dsChiTiet = ChiTietHoaDonBUS.LayChiTietTheoMaHoaDon(hd.MaHoaDon);

					// 4. Chuẩn bị 2 cái bảng (DataTable) đúng cấu trúc để ném vào Report
					// --- Bảng 1: Thông tin chung ---
					DataTable dtChung = new DataTable();
					dtChung.Columns.Add("MaHD", typeof(string));
					dtChung.Columns.Add("NgayLap", typeof(string));
					dtChung.Columns.Add("TenNhanVien", typeof(string));
					dtChung.Columns.Add("TenKhachHang", typeof(string));
					dtChung.Columns.Add("TongTien", typeof(double));
					dtChung.Columns.Add("TienKhachDua", typeof(double));
					dtChung.Columns.Add("TienTraLai", typeof(double));

					// Đổ dữ liệu từ DTO vào dòng của bảng
					dtChung.Rows.Add(
						hd.MaHoaDon,
						hd.NgayLap.ToString("dd/MM/yyyy HH:mm"),
						hd.TenNhanVien,
						hd.TenKhachHang,
						hd.TongTien,
						hd.ThanhToan,
						hd.ThanhToan - hd.TongTien // Tiền trả lại = Khách đưa - Tổng tiền
					);

					// --- Bảng 2: Chi tiết các món ---
					DataTable dtCT = new DataTable();
					dtCT.Columns.Add("TenTraiCay", typeof(string));
					dtCT.Columns.Add("SoLuong", typeof(int));
					dtCT.Columns.Add("DonGia", typeof(double));
					dtCT.Columns.Add("ThanhTien", typeof(double));

					foreach (var item in dsChiTiet)
					{
						dtCT.Rows.Add(item.TenTraiCay, item.SoLuong, item.GiaBan, item.ThanhTien);
					}

					// 5. Mở Form In Bill và truyền 2 bảng dữ liệu sang
					frmInBill frm = new frmInBill(dtChung, dtCT);
					frm.ShowDialog();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Có lỗi khi chuẩn bị in lại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
