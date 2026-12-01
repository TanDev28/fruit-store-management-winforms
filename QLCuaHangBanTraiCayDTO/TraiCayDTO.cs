using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLCuaHangBanTraiCayDTO
{
	public class TraiCayDTO
	{
		// Khai báo kiểu dữ liệu khớp hoàn toàn với SQL
		public int MaTraiCay { get; set; }        
		public string TenTraiCay { get; set; }    
		public int MaLoai { get; set; }           
		public float GiaBan { get; set; }         
		public int SoLuongTon { get; set; }       
		public string DonViTinh { get; set; }     
		public string XuatXu { get; set; }        
		public DateTime HanSuDung { get; set; }   
		public string HinhAnh { get; set; }       
		public bool TrangThai { get; set; }

		// Thuộc tính hiển thị lên bảng:
		public string MaTCHienThi
		{
			get
			{
				return "TC" + MaTraiCay.ToString("D3"); // D3 là 3 số: TC001, TC002
			}
		}
	}
}