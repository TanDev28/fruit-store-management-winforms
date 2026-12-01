using Microsoft.Reporting.WinForms;
using QLCuaHangBanTraiCayDTO;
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
	public partial class frmInPhieu : Form
	{
		public frmInPhieu()
		{
			InitializeComponent();
		}

		private void frmInPhieu_Load(object sender, EventArgs e)
		{

            this.rvPhieuNhap.RefreshReport();
        }

		// HÀM CHÍNH ĐỂ ĐỔ DỮ LIỆU TỪ FORM NHẬP KHO SANG
		public void InPhieu(PhieuNhapDTO pn, List<ChiTietPhieuNhapDTO> gioHang, string tenNhaCungCap, string tenNhanVien)
		{
			try
			{
				// 1. Chỉ định đường dẫn tới file mẫu in
				rvPhieuNhap.LocalReport.ReportPath = "rptPhieuNhap.rdlc";

				// 2. TRUYỀN PARAMETER (Các dòng chữ rời rạc)
				ReportParameter[] param = new ReportParameter[5];
				param[0] = new ReportParameter("paMaPhieu", pn.MaPhieuNhap);
				param[1] = new ReportParameter("paNgayNhap", pn.NgayNhap.ToString("dd/MM/yyyy HH:mm"));
				param[2] = new ReportParameter("paNhaCungCap", tenNhaCungCap);
				param[3] = new ReportParameter("paNhanVien", tenNhanVien);
				param[4] = new ReportParameter("paTongTien", pn.TongTien.ToString("N0") + " VNĐ");

				rvPhieuNhap.LocalReport.SetParameters(param);

				// 3. TRUYỀN DATASET (Bảng danh sách trái cây)
				// Lưu ý: Chữ "DataSetChiTiet" phải gõ Y CHANG cái tên DataSet mà Tân đã add vào file Report lúc nãy!
				ReportDataSource rds = new ReportDataSource("DataSetChiTiet", gioHang);

				rvPhieuNhap.LocalReport.DataSources.Clear();
				rvPhieuNhap.LocalReport.DataSources.Add(rds);

				// 4. Làm mới lại bản in
				rvPhieuNhap.RefreshReport();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Lỗi hiển thị phiếu in: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
