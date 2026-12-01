using Microsoft.Reporting.WinForms;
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
	public partial class frmInBaoCao : Form
	{
		string loaiBaoCao;
		DataTable dtDuLieu;
		DateTime tuNgay;
		DateTime denNgay;

		// Chỉnh sửa lại hàm khởi tạo để nhận dữ liệu từ ucThongKe truyền sang
		public frmInBaoCao(string loai, DataTable dt, DateTime tu, DateTime den)
		{
			InitializeComponent();
			this.loaiBaoCao = loai;
			this.dtDuLieu = dt;
			this.tuNgay = tu;
			this.denNgay = den;
		}

		private void frmInBaoCao_Load(object sender, EventArgs e)
		{

			// Xóa rác cũ trước khi nạp giấy
			reportViewer1.LocalReport.DataSources.Clear();

			if (loaiBaoCao == "DoanhThu")
			{
				// Chọn tờ giấy Doanh Thu
				reportViewer1.LocalReport.ReportEmbeddedResource = "QLCuaHangTraiCayGUI.rptDoanhThu.rdlc";

				// Đổ dữ liệu vào bảng
				ReportDataSource rds = new ReportDataSource("DataSetDoanhThu", dtDuLieu);
				reportViewer1.LocalReport.DataSources.Add(rds);

				// THÊM ĐOẠN NÀY ĐỂ TRUYỀN NGÀY THÁNG VÀO TỜ DOANH THU
				ReportParameter[] p = new ReportParameter[2];
				p[0] = new ReportParameter("paTuNgay", tuNgay.ToString("dd/MM/yyyy"));
				p[1] = new ReportParameter("paDenNgay", denNgay.ToString("dd/MM/yyyy"));
				reportViewer1.LocalReport.SetParameters(p);
			}
			else if (loaiBaoCao == "BanChay")
			{
				// Chọn tờ giấy Bán Chạy
				reportViewer1.LocalReport.ReportEmbeddedResource = "QLCuaHangTraiCayGUI.rptBanChay.rdlc";

				ReportDataSource rds = new ReportDataSource("DataSetBanChay", dtDuLieu);
				reportViewer1.LocalReport.DataSources.Add(rds);

				// TRUYỀN NGÀY THÁNG VÀO TỜ GIẤY
				ReportParameter[] p = new ReportParameter[2];
				p[0] = new ReportParameter("paTuNgay", tuNgay.ToString("dd/MM/yyyy"));
				p[1] = new ReportParameter("paDenNgay", denNgay.ToString("dd/MM/yyyy"));
				reportViewer1.LocalReport.SetParameters(p);
			}

			// Lệnh bắt buộc để vẽ tờ giấy ra màn hình
			this.reportViewer1.RefreshReport();
		}

    }
}
