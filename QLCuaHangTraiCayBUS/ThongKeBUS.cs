using QLCuaHangBanTraiCayDAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangTraiCayBUS
{
	public class ThongKeBUS
	{
		public static DataTable LayDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
		{
			return ThongKeDAO.LayDoanhThuTheoNgay(tuNgay, denNgay);
		}

		public static DataTable LayTopBanChay(DateTime tuNgay, DateTime denNgay)
		{
			return ThongKeDAO.LayTopBanChay(tuNgay, denNgay);
		}

		public static double LayTongDoanhThu(DateTime tuNgay, DateTime denNgay)
		{
			return ThongKeDAO.LayTongDoanhThu(tuNgay, denNgay);
		}

		public static int LayTongSoDon(DateTime tuNgay, DateTime denNgay)
		{
			return ThongKeDAO.LayTongSoDon(tuNgay, denNgay);
		}

		public static string LayMonBanChayNhat(DateTime tuNgay, DateTime denNgay)
		{
			return ThongKeDAO.LayMonBanChayNhat(tuNgay, denNgay);
		}
	}
}
