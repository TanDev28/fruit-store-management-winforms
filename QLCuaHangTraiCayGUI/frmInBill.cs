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
	public partial class frmInBill : Form
	{
		// Khai báo 2 biến để hứng dữ liệu truyền qua
		DataTable dtThongTinChung;
		DataTable dtChiTiet;
		// Sửa lại hàm khởi tạo (Constructor) để nhận 2 cái DataTable
		public frmInBill(DataTable dtChung, DataTable dtCT)
		{
			InitializeComponent();
			this.dtThongTinChung = dtChung;
			this.dtChiTiet = dtCT;
		}

		private void frmInBill_Load(object sender, EventArgs e)
		{

			// Xóa sạch dữ liệu cũ (nếu có)
			reportViewer1.LocalReport.DataSources.Clear();

			// Bơm bảng 1 vào Report (LƯU Ý: Tên "DataSet_ThongTinChung" phải gõ y chang tên Tân đã đặt lúc làm RDLC)
			ReportDataSource rds1 = new ReportDataSource("DataSet_ThongTinChung", dtThongTinChung);
			reportViewer1.LocalReport.DataSources.Add(rds1);

			// Bơm bảng 2 vào Report
			ReportDataSource rds2 = new ReportDataSource("DataSet_ChiTiet", dtChiTiet);
			reportViewer1.LocalReport.DataSources.Add(rds2);

			// Ra lệnh hiển thị
			this.reportViewer1.RefreshReport();
		}
    }
}
