namespace QLCuaHangTraiCayGUI
{
	partial class frmDoiMatKhau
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
			this.guna2GroupBox1 = new Guna.UI2.WinForms.Guna2GroupBox();
			this.btnHuy = new Guna.UI2.WinForms.Guna2Button();
			this.btnLuu = new Guna.UI2.WinForms.Guna2Button();
			this.txtXacNhanMatKhau = new Guna.UI2.WinForms.Guna2TextBox();
			this.txtMatKhauMoi = new Guna.UI2.WinForms.Guna2TextBox();
			this.txtMatKhauCu = new Guna.UI2.WinForms.Guna2TextBox();
			this.guna2HtmlLabel3 = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
			this.guna2Elipse1 = new Guna.UI2.WinForms.Guna2Elipse(this.components);
			this.guna2GroupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// guna2GroupBox1
			// 
			this.guna2GroupBox1.BorderColor = System.Drawing.Color.Black;
			this.guna2GroupBox1.BorderThickness = 3;
			this.guna2GroupBox1.Controls.Add(this.btnHuy);
			this.guna2GroupBox1.Controls.Add(this.btnLuu);
			this.guna2GroupBox1.Controls.Add(this.txtXacNhanMatKhau);
			this.guna2GroupBox1.Controls.Add(this.txtMatKhauMoi);
			this.guna2GroupBox1.Controls.Add(this.txtMatKhauCu);
			this.guna2GroupBox1.Controls.Add(this.guna2HtmlLabel3);
			this.guna2GroupBox1.Controls.Add(this.guna2HtmlLabel2);
			this.guna2GroupBox1.Controls.Add(this.guna2HtmlLabel1);
			this.guna2GroupBox1.CustomBorderColor = System.Drawing.Color.MediumSeaGreen;
			this.guna2GroupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.guna2GroupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.guna2GroupBox1.ForeColor = System.Drawing.Color.White;
			this.guna2GroupBox1.Location = new System.Drawing.Point(0, 0);
			this.guna2GroupBox1.Name = "guna2GroupBox1";
			this.guna2GroupBox1.Size = new System.Drawing.Size(752, 434);
			this.guna2GroupBox1.TabIndex = 0;
			this.guna2GroupBox1.Text = "Đổi mật khẩu";
			this.guna2GroupBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnHuy
			// 
			this.btnHuy.BorderRadius = 8;
			this.btnHuy.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnHuy.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnHuy.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnHuy.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnHuy.FillColor = System.Drawing.Color.Red;
			this.btnHuy.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnHuy.ForeColor = System.Drawing.Color.White;
			this.btnHuy.Location = new System.Drawing.Point(430, 338);
			this.btnHuy.Name = "btnHuy";
			this.btnHuy.Size = new System.Drawing.Size(150, 45);
			this.btnHuy.TabIndex = 7;
			this.btnHuy.Text = "Thoát";
			this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);
			// 
			// btnLuu
			// 
			this.btnLuu.BorderRadius = 8;
			this.btnLuu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
			this.btnLuu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
			this.btnLuu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
			this.btnLuu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
			this.btnLuu.FillColor = System.Drawing.Color.Blue;
			this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLuu.ForeColor = System.Drawing.Color.White;
			this.btnLuu.Location = new System.Drawing.Point(188, 338);
			this.btnLuu.Name = "btnLuu";
			this.btnLuu.Size = new System.Drawing.Size(150, 45);
			this.btnLuu.TabIndex = 6;
			this.btnLuu.Text = "Lưu thay đổi";
			this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
			// 
			// txtXacNhanMatKhau
			// 
			this.txtXacNhanMatKhau.BorderRadius = 10;
			this.txtXacNhanMatKhau.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtXacNhanMatKhau.DefaultText = "";
			this.txtXacNhanMatKhau.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.txtXacNhanMatKhau.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.txtXacNhanMatKhau.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.txtXacNhanMatKhau.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.txtXacNhanMatKhau.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.txtXacNhanMatKhau.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtXacNhanMatKhau.ForeColor = System.Drawing.Color.Black;
			this.txtXacNhanMatKhau.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.txtXacNhanMatKhau.Location = new System.Drawing.Point(269, 233);
			this.txtXacNhanMatKhau.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtXacNhanMatKhau.Name = "txtXacNhanMatKhau";
			this.txtXacNhanMatKhau.PlaceholderText = "";
			this.txtXacNhanMatKhau.SelectedText = "";
			this.txtXacNhanMatKhau.Size = new System.Drawing.Size(406, 50);
			this.txtXacNhanMatKhau.TabIndex = 5;
			this.txtXacNhanMatKhau.UseSystemPasswordChar = true;
			// 
			// txtMatKhauMoi
			// 
			this.txtMatKhauMoi.BorderRadius = 10;
			this.txtMatKhauMoi.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMatKhauMoi.DefaultText = "";
			this.txtMatKhauMoi.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.txtMatKhauMoi.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.txtMatKhauMoi.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.txtMatKhauMoi.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.txtMatKhauMoi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.txtMatKhauMoi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtMatKhauMoi.ForeColor = System.Drawing.Color.Black;
			this.txtMatKhauMoi.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.txtMatKhauMoi.Location = new System.Drawing.Point(269, 157);
			this.txtMatKhauMoi.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtMatKhauMoi.Name = "txtMatKhauMoi";
			this.txtMatKhauMoi.PlaceholderText = "";
			this.txtMatKhauMoi.SelectedText = "";
			this.txtMatKhauMoi.Size = new System.Drawing.Size(406, 50);
			this.txtMatKhauMoi.TabIndex = 4;
			this.txtMatKhauMoi.UseSystemPasswordChar = true;
			// 
			// txtMatKhauCu
			// 
			this.txtMatKhauCu.BorderRadius = 10;
			this.txtMatKhauCu.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtMatKhauCu.DefaultText = "";
			this.txtMatKhauCu.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
			this.txtMatKhauCu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
			this.txtMatKhauCu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.txtMatKhauCu.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
			this.txtMatKhauCu.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.txtMatKhauCu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.txtMatKhauCu.ForeColor = System.Drawing.Color.Black;
			this.txtMatKhauCu.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
			this.txtMatKhauCu.Location = new System.Drawing.Point(269, 83);
			this.txtMatKhauCu.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
			this.txtMatKhauCu.Name = "txtMatKhauCu";
			this.txtMatKhauCu.PlaceholderText = "";
			this.txtMatKhauCu.SelectedText = "";
			this.txtMatKhauCu.Size = new System.Drawing.Size(406, 50);
			this.txtMatKhauCu.TabIndex = 3;
			this.txtMatKhauCu.UseSystemPasswordChar = true;
			// 
			// guna2HtmlLabel3
			// 
			this.guna2HtmlLabel3.BackColor = System.Drawing.Color.Transparent;
			this.guna2HtmlLabel3.ForeColor = System.Drawing.Color.Black;
			this.guna2HtmlLabel3.Location = new System.Drawing.Point(71, 247);
			this.guna2HtmlLabel3.Name = "guna2HtmlLabel3";
			this.guna2HtmlLabel3.Size = new System.Drawing.Size(187, 23);
			this.guna2HtmlLabel3.TabIndex = 2;
			this.guna2HtmlLabel3.Text = "Xác nhận mật khẩu mới:";
			// 
			// guna2HtmlLabel2
			// 
			this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
			this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.Black;
			this.guna2HtmlLabel2.Location = new System.Drawing.Point(71, 171);
			this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
			this.guna2HtmlLabel2.Size = new System.Drawing.Size(113, 23);
			this.guna2HtmlLabel2.TabIndex = 1;
			this.guna2HtmlLabel2.Text = "Mật khẩu mới:";
			// 
			// guna2HtmlLabel1
			// 
			this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
			this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.Black;
			this.guna2HtmlLabel1.Location = new System.Drawing.Point(71, 97);
			this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
			this.guna2HtmlLabel1.Size = new System.Drawing.Size(141, 23);
			this.guna2HtmlLabel1.TabIndex = 0;
			this.guna2HtmlLabel1.Text = "Mật khẩu hiện tại:";
			// 
			// guna2Elipse1
			// 
			this.guna2Elipse1.BorderRadius = 10;
			this.guna2Elipse1.TargetControl = this;
			// 
			// frmDoiMatKhau
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(752, 434);
			this.Controls.Add(this.guna2GroupBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "frmDoiMatKhau";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "frmDoiMatKhau";
			this.guna2GroupBox1.ResumeLayout(false);
			this.guna2GroupBox1.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private Guna.UI2.WinForms.Guna2GroupBox guna2GroupBox1;
		private Guna.UI2.WinForms.Guna2TextBox txtXacNhanMatKhau;
		private Guna.UI2.WinForms.Guna2TextBox txtMatKhauMoi;
		private Guna.UI2.WinForms.Guna2TextBox txtMatKhauCu;
		private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel3;
		private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
		private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
		private Guna.UI2.WinForms.Guna2Elipse guna2Elipse1;
		private Guna.UI2.WinForms.Guna2Button btnHuy;
		private Guna.UI2.WinForms.Guna2Button btnLuu;
	}
}