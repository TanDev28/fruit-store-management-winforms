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
	public partial class ucThongKe : UserControl
	{
		string cheDoHienTai = "DoanhThu"; // Mặc định vừa vào là Doanh Thu
		public ucThongKe()
		{
			InitializeComponent();
		}

		private void ucThongKe_SizeChanged(object sender, EventArgs e)
		{
			// Lấy chiều rộng tổng thể chia cho 3, trừ đi khoảng cách Margin
			int chieuRongMoi = (pnlSummary.Width / 3) - 30;

			// Áp dụng cho 3 cái Card
			pnlCardDoanhThu.Width = chieuRongMoi;
			pnlCardDonHang.Width = chieuRongMoi;
			pnlCardBanChay.Width = chieuRongMoi;
		}

		// ========================================================
		// HÀM 2: TỰ ĐỘNG THAY ĐỔI CỘT CHO BẢNG DATAGRIDVIEW
		// ========================================================
		private void ThietLapCotChoBang(string loaiBaoCao)
		{
			dgvBaoCao_TK.Columns.Clear();
			dgvBaoCao_TK.AutoGenerateColumns = false;

			if (loaiBaoCao == "DoanhThu")
			{
				dgvBaoCao_TK.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Ngày Bán", DataPropertyName = "Ngay", Name = "colNgay" });
				dgvBaoCao_TK.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Đơn Hàng", DataPropertyName = "SoDonHang", Name = "colSoDon" });
				dgvBaoCao_TK.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Doanh Thu", DataPropertyName = "DoanhThu", Name = "colDoanhThu" });

				/// --- ĐỊNH DẠNG DỮ LIỆU TẠI ĐÂY ---
				// 1. Cột Ngày: Định dạng dd/MM/yyyy
				dgvBaoCao_TK.Columns["colNgay"].DefaultCellStyle.Format = "dd/MM/yyyy";

				// 2. Cột Tiền: Định dạng chuẩn có chữ VNĐ
				dgvBaoCao_TK.Columns["colDoanhThu"].DefaultCellStyle.Format = "#,##0 'VNĐ'";
			}
			else if (loaiBaoCao == "BanChay")
			{
				dgvBaoCao_TK.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên Trái Cây", DataPropertyName = "TenTraiCay" });
				dgvBaoCao_TK.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Số Lượng Bán", DataPropertyName = "TongSoLuong" });
				dgvBaoCao_TK.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tổng Tiền", DataPropertyName = "TongTien", Name = "colTongTien" });

				// --- ĐỊNH DẠNG DỮ LIỆU TẠI ĐÂY ---
				// Cột Tiền: Định dạng chuẩn có chữ VNĐ
				dgvBaoCao_TK.Columns["colTongTien"].DefaultCellStyle.Format = "#,##0 'VNĐ'";
			}
		}

		// ========================================================
		// HÀM 1: CẬP NHẬT 3 CÁI CARD TỔNG QUÁT (MÀU XANH, CAM, TÍM)
		// ========================================================
		private void LoadThongTinTongQuat(DateTime tuNgay, DateTime denNgay)
		{
			try
			{
				// Gọi BUS lấy số liệu
				double tongDoanhThu = ThongKeBUS.LayTongDoanhThu(tuNgay, denNgay);
				int tongSoDon = ThongKeBUS.LayTongSoDon(tuNgay, denNgay);
				string monBanChay = ThongKeBUS.LayMonBanChayNhat(tuNgay, denNgay);

				// Gán lên giao diện
				lblSoTongDoanhThu.Text = tongDoanhThu.ToString("N0") + " VNĐ";
				lblSoTongDonHang.Text = tongSoDon.ToString() + " Đơn";
				lblSoSPBanChay.Text = monBanChay;
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi tải thông tin tổng quát: " + ex.Message);
			}
		}

		private void btnDoanhThu_TK_Click(object sender, EventArgs e)
		{
			DateTime tuNgay = dtpTuNgay_TK.Value;
			DateTime denNgay = dtpDenNgay_TK.Value;
			dgvBaoCao_TK.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			// 1. Cập nhật 3 cái Card
			LoadThongTinTongQuat(tuNgay, denNgay);

			// 2. Chỉnh lại tên cột cho bảng
			ThietLapCotChoBang("DoanhThu");

			// 3. Gọi BUS móc dữ liệu đổ vào bảng
			DataTable dt = ThongKeBUS.LayDoanhThuTheoNgay(tuNgay, denNgay);
			dgvBaoCao_TK.DataSource = dt;
			cheDoHienTai = "DoanhThu";
		}

		private void btnBanChay_TK_Click(object sender, EventArgs e)
		{
			DateTime tuNgay = dtpTuNgay_TK.Value;
			DateTime denNgay = dtpDenNgay_TK.Value;
			dgvBaoCao_TK.CellBorderStyle = DataGridViewCellBorderStyle.Single;
			// 1. Cập nhật 3 cái Card
			LoadThongTinTongQuat(tuNgay, denNgay);

			// 2. Chỉnh lại tên cột cho bảng
			ThietLapCotChoBang("BanChay");

			// 3. Gọi BUS móc dữ liệu đổ vào bảng
			DataTable dt = ThongKeBUS.LayTopBanChay(tuNgay, denNgay);
			dgvBaoCao_TK.DataSource = dt;
			cheDoHienTai = "BanChay";
		}

		private void ucThongKe_Load(object sender, EventArgs e)
		{
			// 2. Lấy mặc định từ ngày 1 đầu tháng đến ngày hiện tại
			dtpTuNgay_TK.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
			dtpDenNgay_TK.Value = DateTime.Now;

			// Mẹo nhỏ: Khi vừa mở lên, tự động cho máy nó "bấm dùm" nút Doanh Thu 
			// để màn hình không bị trống trơn.
			btnDoanhThu_TK.PerformClick();
			
		}

		private void btnInBaoCao_TK_Click(object sender, EventArgs e)
		{
			// Kiểm tra xem bảng có dữ liệu chưa
			if (dgvBaoCao_TK.DataSource == null)
			{
				MessageBox.Show("Chưa có dữ liệu để in!");
				return;
			}

			// Lấy nguyên cái bảng dữ liệu đang hiện trên lưới ép kiểu về DataTable
			DataTable dt = (DataTable)dgvBaoCao_TK.DataSource;
			DateTime tu = dtpTuNgay_TK.Value;
			DateTime den = dtpDenNgay_TK.Value;

			// Khởi tạo Form in và truyền đủ 4 món đồ sang cho nó
			frmInBaoCao f = new frmInBaoCao(cheDoHienTai, dt, tu, den);
			f.ShowDialog(); // Hiện lên ở giữa màn hình
		}
	}
}
