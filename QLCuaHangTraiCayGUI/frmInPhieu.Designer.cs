namespace QLCuaHangTraiCayGUI
{
	partial class frmInPhieu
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
			this.rvPhieuNhap = new Microsoft.Reporting.WinForms.ReportViewer();
			this.SuspendLayout();
			// 
			// rvPhieuNhap
			// 
			this.rvPhieuNhap.Dock = System.Windows.Forms.DockStyle.Fill;
			this.rvPhieuNhap.Location = new System.Drawing.Point(0, 0);
			this.rvPhieuNhap.Name = "rvPhieuNhap";
			this.rvPhieuNhap.ServerReport.BearerToken = null;
			this.rvPhieuNhap.Size = new System.Drawing.Size(800, 450);
			this.rvPhieuNhap.TabIndex = 0;
			// 
			// frmInPhieu
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.rvPhieuNhap);
			this.Name = "frmInPhieu";
			this.Text = "IN PHIẾU";
			this.Load += new System.EventHandler(this.frmInPhieu_Load);
			this.ResumeLayout(false);

		}

		#endregion

		private Microsoft.Reporting.WinForms.ReportViewer rvPhieuNhap;
	}
}