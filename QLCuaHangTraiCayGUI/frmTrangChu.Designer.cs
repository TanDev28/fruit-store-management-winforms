namespace QLCuaHangTraiCayGUI
{
	partial class frmTrangChu
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
			this.lblDoiMatKhau = new System.Windows.Forms.LinkLabel();
			this.guna2Separator2 = new Guna.UI2.WinForms.Guna2Separator();
			this.btnNhapKho = new Guna.UI2.WinForms.Guna2Button();
			this.guna2Separator1 = new Guna.UI2.WinForms.Guna2Separator();
			this.lblChucVu = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.lblTenNhanVien = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.picAvatar = new Guna.UI2.WinForms.Guna2CirclePictureBox();
			this.btnDangXuat = new Guna.UI2.WinForms.Guna2Button();
			this.btnThongKe = new Guna.UI2.WinForms.Guna2Button();
			this.btnNhanVien = new Guna.UI2.WinForms.Guna2Button();
			this.btnDoiTac = new Guna.UI2.WinForms.Guna2Button();
			this.btnSanPham = new Guna.UI2.WinForms.Guna2Button();
			this.btnBanHang = new Guna.UI2.WinForms.Guna2Button();
			this.pnlHeader = new Guna.UI2.WinForms.Guna2Panel();
			this.lblClock = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.pnlDesktop = new Guna.UI2.WinForms.Guna2Panel();
			this.timThoiGian = new System.Windows.Forms.Timer(this.components);
			this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.pnlSidebar.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.picAvatar)).BeginInit();
			this.pnlHeader.SuspendLayout();
			this.SuspendLayout();
			// 
			// pnlSidebar
			// 
			this.pnlSidebar.Controls.Add(this.lblDoiMatKhau);
			this.pnlSidebar.Controls.Add(this.guna2Separator2);
			this.pnlSidebar.Controls.Add(this.btnNhapKho);
			this.pnlSidebar.Controls.Add(this.guna2Separator1);
			this.pnlSidebar.Controls.Add(this.lblChucVu);
			this.pnlSidebar.Controls.Add(this.lblTenNhanVien);
			this.pnlSidebar.Controls.Add(this.picAvatar);
			this.pnlSidebar.Controls.Add(this.btnDangXuat);
			this.pnlSidebar.Controls.Add(this.btnThongKe);
			this.pnlSidebar.Controls.Add(this.btnNhanVien);
			this.pnlSidebar.Controls.Add(this.btnDoiTac);
			this.pnlSidebar.Controls.Add(this.btnSanPham);
			this.pnlSidebar.Controls.Add(this.btnBanHang);
			this.pnlSidebar.Cursor = System.Windows.Forms.Cursors.Hand;
			this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlSidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
			this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
			this.pnlSidebar.Name = "pnlSidebar";
			this.pnlSidebar.Size = new System.Drawing.Size(250, 749);
			this.pnlSidebar.TabIndex = 0;
			// 
			// lblDoiMatKhau
			// 
			this.lblDoiMatKhau.AutoSize = true;
			this.lblDoiMatKhau.BackColor = System.Drawing.Color.Transparent;
			this.lblDoiMatKhau.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblDoiMatKhau.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
			this.lblDoiMatKhau.Location = new System.Drawing.Point(78, 208);
			this.lblDoiMatKhau.Name = "lblDoiMatKhau";
			this.lblDoiMatKhau.Size = new System.Drawing.Size(92, 15);
			this.lblDoiMatKhau.TabIndex = 1;
			this.lblDoiMatKhau.TabStop = true;
			this.lblDoiMatKhau.Text = "Đổi mật khẩu";
			this.lblDoiMatKhau.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lblDoiMatKhau_LinkClicked);
			// 
			// guna2Separator2
			// 
			this.guna2Separator2.Location = new System.Drawing.Point(24, 635);
			this.guna2Separator2.Name = "guna2Separator2";
			this.guna2Separator2.Size = new System.Drawing.Size(200, 10);
			this.guna2Separator2.TabIndex = 11;
			// 
			// btnNhapKho
			// 
			this.btnNhapKho.BorderRadius = 8;
			this.btnNhapKho.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
			this.btnNhapKho.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnNhapKho.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnNhapKho.CheckedState.ForeColor = System.Drawing.Color.White;
			this.btnNhapKho.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnNhapKho.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnNhapKho.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnNhapKho.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnNhapKho.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnNhapKho.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnNhapKho.ForeColor = System.Drawing.Color.White;
			this.btnNhapKho.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(82)))), ((int)(((byte)(100)))));
			this.btnNhapKho.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.delivery;
			this.btnNhapKho.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnNhapKho.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnNhapKho.ImageSize = new System.Drawing.Size(24, 24);
			this.btnNhapKho.Location = new System.Drawing.Point(12, 504);
			this.btnNhapKho.Name = "btnNhapKho";
			this.btnNhapKho.Size = new System.Drawing.Size(224, 50);
			this.btnNhapKho.TabIndex = 10;
			this.btnNhapKho.Text = "Nhập kho";
			this.btnNhapKho.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnNhapKho.TextOffset = new System.Drawing.Point(15, 0);
			this.btnNhapKho.Click += new System.EventHandler(this.btnNhapKho_Click);
			// 
			// guna2Separator1
			// 
			this.guna2Separator1.Location = new System.Drawing.Point(24, 244);
			this.guna2Separator1.Name = "guna2Separator1";
			this.guna2Separator1.Size = new System.Drawing.Size(200, 10);
			this.guna2Separator1.TabIndex = 9;
			// 
			// lblChucVu
			// 
			this.lblChucVu.BackColor = System.Drawing.Color.Transparent;
			this.lblChucVu.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblChucVu.ForeColor = System.Drawing.Color.Green;
			this.lblChucVu.Location = new System.Drawing.Point(69, 170);
			this.lblChucVu.Name = "lblChucVu";
			this.lblChucVu.Size = new System.Drawing.Size(64, 20);
			this.lblChucVu.TabIndex = 8;
			this.lblChucVu.Text = "Chức vụ";
			// 
			// lblTenNhanVien
			// 
			this.lblTenNhanVien.BackColor = System.Drawing.Color.Transparent;
			this.lblTenNhanVien.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTenNhanVien.ForeColor = System.Drawing.Color.Red;
			this.lblTenNhanVien.Location = new System.Drawing.Point(54, 129);
			this.lblTenNhanVien.Name = "lblTenNhanVien";
			this.lblTenNhanVien.Size = new System.Drawing.Size(141, 26);
			this.lblTenNhanVien.TabIndex = 7;
			this.lblTenNhanVien.Text = "Tên Nhân viên";
			// 
			// picAvatar
			// 
			this.picAvatar.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.user;
			this.picAvatar.ImageRotate = 0F;
			this.picAvatar.Location = new System.Drawing.Point(74, 16);
			this.picAvatar.Name = "picAvatar";
			this.picAvatar.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
			this.picAvatar.Size = new System.Drawing.Size(100, 100);
			this.picAvatar.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.picAvatar.TabIndex = 6;
			this.picAvatar.TabStop = false;
			// 
			// btnDangXuat
			// 
			this.btnDangXuat.BorderRadius = 8;
			this.btnDangXuat.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnDangXuat.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnDangXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnDangXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnDangXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnDangXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnDangXuat.FillColor = System.Drawing.Color.Silver;
			this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDangXuat.ForeColor = System.Drawing.Color.Black;
			this.btnDangXuat.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
			this.btnDangXuat.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.logout;
			this.btnDangXuat.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnDangXuat.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnDangXuat.ImageSize = new System.Drawing.Size(24, 24);
			this.btnDangXuat.Location = new System.Drawing.Point(12, 658);
			this.btnDangXuat.Name = "btnDangXuat";
			this.btnDangXuat.Size = new System.Drawing.Size(224, 50);
			this.btnDangXuat.TabIndex = 5;
			this.btnDangXuat.Text = "Đăng xuất";
			this.btnDangXuat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnDangXuat.TextOffset = new System.Drawing.Point(15, 0);
			this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
			// 
			// btnThongKe
			// 
			this.btnThongKe.BorderRadius = 8;
			this.btnThongKe.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
			this.btnThongKe.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnThongKe.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnThongKe.CheckedState.ForeColor = System.Drawing.Color.White;
			this.btnThongKe.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnThongKe.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnThongKe.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnThongKe.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnThongKe.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnThongKe.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnThongKe.ForeColor = System.Drawing.Color.White;
			this.btnThongKe.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(82)))), ((int)(((byte)(100)))));
			this.btnThongKe.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.statistics;
			this.btnThongKe.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnThongKe.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnThongKe.ImageSize = new System.Drawing.Size(24, 24);
			this.btnThongKe.Location = new System.Drawing.Point(12, 564);
			this.btnThongKe.Name = "btnThongKe";
			this.btnThongKe.Size = new System.Drawing.Size(224, 50);
			this.btnThongKe.TabIndex = 4;
			this.btnThongKe.Text = "Thống kê";
			this.btnThongKe.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnThongKe.TextOffset = new System.Drawing.Point(15, 0);
			this.btnThongKe.Click += new System.EventHandler(this.btnThongKe_Click);
			// 
			// btnNhanVien
			// 
			this.btnNhanVien.BorderRadius = 8;
			this.btnNhanVien.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
			this.btnNhanVien.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnNhanVien.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnNhanVien.CheckedState.ForeColor = System.Drawing.Color.White;
			this.btnNhanVien.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnNhanVien.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnNhanVien.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnNhanVien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnNhanVien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnNhanVien.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnNhanVien.ForeColor = System.Drawing.Color.White;
			this.btnNhanVien.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(82)))), ((int)(((byte)(100)))));
			this.btnNhanVien.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.identification_card;
			this.btnNhanVien.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnNhanVien.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnNhanVien.ImageSize = new System.Drawing.Size(24, 24);
			this.btnNhanVien.Location = new System.Drawing.Point(12, 444);
			this.btnNhanVien.Name = "btnNhanVien";
			this.btnNhanVien.Size = new System.Drawing.Size(224, 50);
			this.btnNhanVien.TabIndex = 3;
			this.btnNhanVien.Text = "Nhân viên";
			this.btnNhanVien.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnNhanVien.TextOffset = new System.Drawing.Point(15, 0);
			this.btnNhanVien.Click += new System.EventHandler(this.btnNhanVien_Click);
			// 
			// btnDoiTac
			// 
			this.btnDoiTac.BorderRadius = 8;
			this.btnDoiTac.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
			this.btnDoiTac.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnDoiTac.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnDoiTac.CheckedState.ForeColor = System.Drawing.Color.White;
			this.btnDoiTac.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnDoiTac.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnDoiTac.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnDoiTac.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnDoiTac.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnDoiTac.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDoiTac.ForeColor = System.Drawing.Color.White;
			this.btnDoiTac.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(82)))), ((int)(((byte)(100)))));
			this.btnDoiTac.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.team;
			this.btnDoiTac.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnDoiTac.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnDoiTac.ImageSize = new System.Drawing.Size(24, 24);
			this.btnDoiTac.Location = new System.Drawing.Point(12, 384);
			this.btnDoiTac.Name = "btnDoiTac";
			this.btnDoiTac.Size = new System.Drawing.Size(224, 50);
			this.btnDoiTac.TabIndex = 2;
			this.btnDoiTac.Text = "Đối tác";
			this.btnDoiTac.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnDoiTac.TextOffset = new System.Drawing.Point(15, 0);
			this.btnDoiTac.Click += new System.EventHandler(this.btnDoiTac_Click);
			// 
			// btnSanPham
			// 
			this.btnSanPham.BorderRadius = 8;
			this.btnSanPham.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
			this.btnSanPham.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnSanPham.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnSanPham.CheckedState.ForeColor = System.Drawing.Color.White;
			this.btnSanPham.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnSanPham.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnSanPham.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnSanPham.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnSanPham.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnSanPham.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSanPham.ForeColor = System.Drawing.Color.White;
			this.btnSanPham.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(82)))), ((int)(((byte)(100)))));
			this.btnSanPham.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.apple;
			this.btnSanPham.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnSanPham.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnSanPham.ImageSize = new System.Drawing.Size(24, 24);
			this.btnSanPham.Location = new System.Drawing.Point(12, 324);
			this.btnSanPham.Name = "btnSanPham";
			this.btnSanPham.Size = new System.Drawing.Size(224, 50);
			this.btnSanPham.TabIndex = 1;
			this.btnSanPham.Text = "Quản lý Trái Cây";
			this.btnSanPham.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnSanPham.TextOffset = new System.Drawing.Point(15, 0);
			this.btnSanPham.Click += new System.EventHandler(this.btnSanPham_Click);
			// 
			// btnBanHang
			// 
			this.btnBanHang.BorderRadius = 8;
			this.btnBanHang.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
			this.btnBanHang.CheckedState.CustomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
			this.btnBanHang.CheckedState.FillColor = System.Drawing.Color.MediumSeaGreen;
			this.btnBanHang.CheckedState.ForeColor = System.Drawing.Color.White;
			this.btnBanHang.CustomBorderThickness = new System.Windows.Forms.Padding(4, 0, 0, 0);
			this.btnBanHang.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnBanHang.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnBanHang.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnBanHang.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnBanHang.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnBanHang.ForeColor = System.Drawing.Color.White;
			this.btnBanHang.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(82)))), ((int)(((byte)(100)))));
			this.btnBanHang.Image = global::QLCuaHangTraiCayGUI.Properties.Resources.cash_machine;
			this.btnBanHang.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnBanHang.ImageOffset = new System.Drawing.Point(10, 0);
			this.btnBanHang.ImageSize = new System.Drawing.Size(24, 24);
			this.btnBanHang.Location = new System.Drawing.Point(12, 264);
			this.btnBanHang.Name = "btnBanHang";
			this.btnBanHang.Size = new System.Drawing.Size(224, 50);
			this.btnBanHang.TabIndex = 0;
			this.btnBanHang.Text = "Bán hàng";
			this.btnBanHang.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.btnBanHang.TextOffset = new System.Drawing.Point(15, 0);
			this.btnBanHang.Click += new System.EventHandler(this.btnBanHang_Click);
			// 
			// pnlHeader
			// 
			this.pnlHeader.Controls.Add(this.guna2HtmlLabel1);
			this.pnlHeader.Controls.Add(this.lblClock);
			this.pnlHeader.CustomBorderColor = System.Drawing.Color.Black;
			this.pnlHeader.CustomBorderThickness = new System.Windows.Forms.Padding(1);
			this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
			this.pnlHeader.Location = new System.Drawing.Point(250, 0);
			this.pnlHeader.Name = "pnlHeader";
			this.pnlHeader.Size = new System.Drawing.Size(934, 50);
			this.pnlHeader.TabIndex = 1;
			// 
			// lblClock
			// 
			this.lblClock.BackColor = System.Drawing.Color.Transparent;
			this.lblClock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblClock.ForeColor = System.Drawing.Color.DarkGoldenrod;
			this.lblClock.Location = new System.Drawing.Point(696, 15);
			this.lblClock.Name = "lblClock";
			this.lblClock.Size = new System.Drawing.Size(144, 22);
			this.lblClock.TabIndex = 0;
			this.lblClock.Text = "guna2HtmlLabel1";
			// 
			// pnlDesktop
			// 
			this.pnlDesktop.CustomBorderThickness = new System.Windows.Forms.Padding(1);
			this.pnlDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
			this.pnlDesktop.Location = new System.Drawing.Point(250, 50);
			this.pnlDesktop.Name = "pnlDesktop";
			this.pnlDesktop.Size = new System.Drawing.Size(934, 699);
			this.pnlDesktop.TabIndex = 2;
			// 
			// timThoiGian
			// 
			this.timThoiGian.Enabled = true;
			this.timThoiGian.Interval = 1000;
			this.timThoiGian.Tick += new System.EventHandler(this.timThoiGian_Tick);
			// 
			// guna2HtmlLabel1
			// 
			this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
			this.guna2HtmlLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2HtmlLabel1.Location = new System.Drawing.Point(27, 16);
			this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
			this.guna2HtmlLabel1.Size = new System.Drawing.Size(337, 22);
			this.guna2HtmlLabel1.TabIndex = 1;
			this.guna2HtmlLabel1.Text = "Quản lý thông minh - Kinh doanh hiệu quả";
			// 
			// frmTrangChu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1184, 749);
			this.Controls.Add(this.pnlDesktop);
			this.Controls.Add(this.pnlHeader);
			this.Controls.Add(this.pnlSidebar);
			this.Name = "frmTrangChu";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmTrangChu";
			this.Load += new System.EventHandler(this.frmTrangChu_Load);
			this.pnlSidebar.ResumeLayout(false);
			this.pnlSidebar.PerformLayout();
			((System.ComponentModel.ISupportInitialize)(this.picAvatar)).EndInit();
			this.pnlHeader.ResumeLayout(false);
			this.pnlHeader.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
		private Guna.UI2.WinForms.Guna2Panel pnlHeader;
		private Guna.UI2.WinForms.Guna2Button btnDangXuat;
		private Guna.UI2.WinForms.Guna2Button btnThongKe;
		private Guna.UI2.WinForms.Guna2Button btnNhanVien;
		private Guna.UI2.WinForms.Guna2Button btnDoiTac;
		private Guna.UI2.WinForms.Guna2Button btnSanPham;
		private Guna.UI2.WinForms.Guna2Button btnBanHang;
		private Guna.UI2.WinForms.Guna2HtmlLabel lblTenNhanVien;
		private Guna.UI2.WinForms.Guna2CirclePictureBox picAvatar;
		private Guna.UI2.WinForms.Guna2Separator guna2Separator1;
		private Guna.UI2.WinForms.Guna2HtmlLabel lblChucVu;
		public Guna.UI2.WinForms.Guna2Panel pnlDesktop;
		private Guna.UI2.WinForms.Guna2HtmlLabel lblClock;
		private System.Windows.Forms.Timer timThoiGian;
		private Guna.UI2.WinForms.Guna2Button btnNhapKho;
		private Guna.UI2.WinForms.Guna2Separator guna2Separator2;
		private System.Windows.Forms.LinkLabel lblDoiMatKhau;
		private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
	}
}