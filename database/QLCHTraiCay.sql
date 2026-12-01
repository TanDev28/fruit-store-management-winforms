IF DB_ID(N'QLCHTraiCay') IS NULL
    CREATE DATABASE [QLCHTraiCay];
GO
USE [QLCHTraiCay]
GO
/****** Object:  Table [dbo].[ChiTietHoaDon]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietHoaDon](
	[MaCTHD] [int] IDENTITY(1,1) NOT NULL,
	[MaHoaDon] [varchar](15) NULL,
	[MaTraiCay] [int] NULL,
	[SoLuong] [int] NULL,
	[GiaBan] [float] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaCTHD] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[ChiTietPhieuNhap]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ChiTietPhieuNhap](
	[MaCTPN] [int] IDENTITY(1,1) NOT NULL,
	[MaPhieuNhap] [varchar](15) NULL,
	[MaTraiCay] [int] NULL,
	[SoLuong] [int] NULL,
	[GiaNhap] [float] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaCTPN] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HoaDon]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HoaDon](
	[MaHoaDon] [varchar](15) NOT NULL,
	[MaKH] [int] NULL,
	[MaNV] [varchar](10) NULL,
	[NgayLap] [datetime] NULL,
	[TongTien] [float] NULL,
	[ThanhToan] [float] NULL,
	[PhuongThucThanhToan] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaHoaDon] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KhachHang]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KhachHang](
	[MaKH] [int] IDENTITY(1,1) NOT NULL,
	[TenKH] [nvarchar](100) NULL,
	[SoDienThoai] [nvarchar](15) NULL,
	[DiaChi] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaKH] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LoaiTraiCay]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LoaiTraiCay](
	[MaLoai] [int] IDENTITY(1,1) NOT NULL,
	[TenLoai] [nvarchar](100) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[MaLoai] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NhaCungCap]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhaCungCap](
	[MaNCC] [int] IDENTITY(1,1) NOT NULL,
	[TenNCC] [nvarchar](100) NULL,
	[SoDienThoai] [nvarchar](15) NULL,
	[DiaChi] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNCC] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[NhanVien]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[NhanVien](
	[MaNV] [varchar](10) NOT NULL,
	[TenNV] [nvarchar](100) NULL,
	[Password] [nvarchar](100) NULL,
	[VaiTro] [nvarchar](20) NULL,
	[SoDienThoai] [nvarchar](15) NULL,
	[DiaChi] [nvarchar](255) NULL,
	[HinhAnh] [nvarchar](255) NULL,
	[TrangThai] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaNV] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[PhieuNhap]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PhieuNhap](
	[MaPhieuNhap] [varchar](15) NOT NULL,
	[MaNCC] [int] NULL,
	[MaNV] [varchar](10) NULL,
	[NgayNhap] [datetime] NULL,
	[TongTien] [float] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaPhieuNhap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[TraiCay]    Script Date: 01/05/2026 5:17:59 CH ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[TraiCay](
	[MaTraiCay] [int] IDENTITY(1,1) NOT NULL,
	[TenTraiCay] [nvarchar](100) NOT NULL,
	[MaLoai] [int] NULL,
	[GiaBan] [float] NOT NULL,
	[SoLuongTon] [int] NULL,
	[DonViTinh] [nvarchar](20) NULL,
	[XuatXu] [nvarchar](100) NULL,
	[HanSuDung] [date] NULL,
	[HinhAnh] [nvarchar](255) NULL,
	[TrangThai] [bit] NULL,
PRIMARY KEY CLUSTERED 
(
	[MaTraiCay] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[ChiTietHoaDon] ON 

INSERT [dbo].[ChiTietHoaDon] ([MaCTHD], [MaHoaDon], [MaTraiCay], [SoLuong], [GiaBan]) VALUES (1, N'HD260420001', 1, 2, 85000)
INSERT [dbo].[ChiTietHoaDon] ([MaCTHD], [MaHoaDon], [MaTraiCay], [SoLuong], [GiaBan]) VALUES (2, N'HD260420001', 2, 1, 450000)
SET IDENTITY_INSERT [dbo].[ChiTietHoaDon] OFF
GO
SET IDENTITY_INSERT [dbo].[ChiTietPhieuNhap] ON 

INSERT [dbo].[ChiTietPhieuNhap] ([MaCTPN], [MaPhieuNhap], [MaTraiCay], [SoLuong], [GiaNhap]) VALUES (1, N'PN260420001', 2, 20, 300000)
INSERT [dbo].[ChiTietPhieuNhap] ([MaCTPN], [MaPhieuNhap], [MaTraiCay], [SoLuong], [GiaNhap]) VALUES (2, N'PN260420001', 3, 150, 10000)
SET IDENTITY_INSERT [dbo].[ChiTietPhieuNhap] OFF
GO
INSERT [dbo].[HoaDon] ([MaHoaDon], [MaKH], [MaNV], [NgayLap], [TongTien], [ThanhToan], [PhuongThucThanhToan]) VALUES (N'HD260420001', 2, N'0306241402', CAST(N'2026-04-20T14:30:00.000' AS DateTime), 620000, 620000, N'Chuyển khoản')
GO
SET IDENTITY_INSERT [dbo].[KhachHang] ON 

INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [SoDienThoai], [DiaChi]) VALUES (1, N'Khách vãng lai', NULL, NULL)
INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [SoDienThoai], [DiaChi]) VALUES (2, N'Nguyễn Văn An', N'0901234567', N'Quận 1, TP.HCM')
INSERT [dbo].[KhachHang] ([MaKH], [TenKH], [SoDienThoai], [DiaChi]) VALUES (3, N'Trần Thị Bích', N'0912345678', N'Quận 7, TP.HCM')
SET IDENTITY_INSERT [dbo].[KhachHang] OFF
GO
SET IDENTITY_INSERT [dbo].[LoaiTraiCay] ON 

INSERT [dbo].[LoaiTraiCay] ([MaLoai], [TenLoai]) VALUES (1, N'Trái cây nhập khẩu')
INSERT [dbo].[LoaiTraiCay] ([MaLoai], [TenLoai]) VALUES (2, N'Trái cây nội địa')
INSERT [dbo].[LoaiTraiCay] ([MaLoai], [TenLoai]) VALUES (3, N'Trái cây sấy khô')
SET IDENTITY_INSERT [dbo].[LoaiTraiCay] OFF
GO
SET IDENTITY_INSERT [dbo].[NhaCungCap] ON 

INSERT [dbo].[NhaCungCap] ([MaNCC], [TenNCC], [SoDienThoai], [DiaChi]) VALUES (1, N'Vựa trái cây Miền Tây', N'0999888777', N'Cái Bè, Tiền Giang')
INSERT [dbo].[NhaCungCap] ([MaNCC], [TenNCC], [SoDienThoai], [DiaChi]) VALUES (2, N'Công ty XNK Trái cây Tươi', N'0888111222', N'Tân Bình, TP.HCM')
INSERT [dbo].[NhaCungCap] ([MaNCC], [TenNCC], [SoDienThoai], [DiaChi]) VALUES (3, N'Nông trại Đà Lạt sạch', N'0263312345', N'Đà Lạt, Lâm Đồng')
SET IDENTITY_INSERT [dbo].[NhaCungCap] OFF
GO
INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [Password], [VaiTro], [SoDienThoai], [DiaChi], [HinhAnh], [TrangThai]) VALUES (N'001', N'Admin (Test)', N'202CB962AC59075B964B07152D234B70', N'Quản lý', N'', N'', N'', 1)
INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [Password], [VaiTro], [SoDienThoai], [DiaChi], [HinhAnh], [TrangThai]) VALUES (N'002', N'Nhân Viên (test)', N'202CB962AC59075B964B07152D234B70', N'Nhân viên', N'', N'', N'', 1)
INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [Password], [VaiTro], [SoDienThoai], [DiaChi], [HinhAnh], [TrangThai]) VALUES (N'0306241355', N'Hà Nhật Đại', N'E10ADC3949BA59ABBE56E057F20F883E', N'Quản lý', N'', N'', N'', 1)
INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [Password], [VaiTro], [SoDienThoai], [DiaChi], [HinhAnh], [TrangThai]) VALUES (N'0306241402', N'Dương Đình Duy Tân', N'E10ADC3949BA59ABBE56E057F20F883E', N'Quản lý', N'', N'', N'', 1)
INSERT [dbo].[NhanVien] ([MaNV], [TenNV], [Password], [VaiTro], [SoDienThoai], [DiaChi], [HinhAnh], [TrangThai]) VALUES (N'0306241419', N'Nguyễn Văn Truyền', N'E10ADC3949BA59ABBE56E057F20F883E', N'Quản lý', N'', N'', N'', 1)
GO
INSERT [dbo].[PhieuNhap] ([MaPhieuNhap], [MaNCC], [MaNV], [NgayNhap], [TongTien]) VALUES (N'PN260420001', 2, N'001', CAST(N'2026-04-20T08:00:00.000' AS DateTime), 7500000)
GO
SET IDENTITY_INSERT [dbo].[TraiCay] ON 

INSERT [dbo].[TraiCay] ([MaTraiCay], [TenTraiCay], [MaLoai], [GiaBan], [SoLuongTon], [DonViTinh], [XuatXu], [HanSuDung], [HinhAnh], [TrangThai]) VALUES (1, N'Táo Fuji', 1, 85000, 50, N'KG', N'Nhật Bản', CAST(N'2026-05-10' AS Date), NULL, 1)
INSERT [dbo].[TraiCay] ([MaTraiCay], [TenTraiCay], [MaLoai], [GiaBan], [SoLuongTon], [DonViTinh], [XuatXu], [HanSuDung], [HinhAnh], [TrangThai]) VALUES (2, N'Nho Mẫu Đơn', 1, 450000, 15, N'Chùm', N'Hàn Quốc', CAST(N'2026-04-30' AS Date), NULL, 1)
INSERT [dbo].[TraiCay] ([MaTraiCay], [TenTraiCay], [MaLoai], [GiaBan], [SoLuongTon], [DonViTinh], [XuatXu], [HanSuDung], [HinhAnh], [TrangThai]) VALUES (3, N'Dưa Hấu Long An', 2, 15000, 100, N'KG', N'Việt Nam', CAST(N'2026-05-05' AS Date), NULL, 1)
INSERT [dbo].[TraiCay] ([MaTraiCay], [TenTraiCay], [MaLoai], [GiaBan], [SoLuongTon], [DonViTinh], [XuatXu], [HanSuDung], [HinhAnh], [TrangThai]) VALUES (4, N'Thanh Long Ruột Đỏ', 2, 35000, 40, N'KG', N'Bình Thuận', CAST(N'2026-05-02' AS Date), NULL, 1)
INSERT [dbo].[TraiCay] ([MaTraiCay], [TenTraiCay], [MaLoai], [GiaBan], [SoLuongTon], [DonViTinh], [XuatXu], [HanSuDung], [HinhAnh], [TrangThai]) VALUES (5, N'Chà Là Sấy Khô', 3, 120000, 20, N'Hộp', N'UAE', CAST(N'2027-01-01' AS Date), NULL, 1)
SET IDENTITY_INSERT [dbo].[TraiCay] OFF
GO
ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT (getdate()) FOR [NgayLap]
GO
ALTER TABLE [dbo].[HoaDon] ADD  DEFAULT (N'Tiền mặt') FOR [PhuongThucThanhToan]
GO
ALTER TABLE [dbo].[NhanVien] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[PhieuNhap] ADD  DEFAULT (getdate()) FOR [NgayNhap]
GO
ALTER TABLE [dbo].[TraiCay] ADD  DEFAULT ((0)) FOR [SoLuongTon]
GO
ALTER TABLE [dbo].[TraiCay] ADD  DEFAULT ((1)) FOR [TrangThai]
GO
ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD FOREIGN KEY([MaHoaDon])
REFERENCES [dbo].[HoaDon] ([MaHoaDon])
GO
ALTER TABLE [dbo].[ChiTietHoaDon]  WITH CHECK ADD FOREIGN KEY([MaTraiCay])
REFERENCES [dbo].[TraiCay] ([MaTraiCay])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD FOREIGN KEY([MaPhieuNhap])
REFERENCES [dbo].[PhieuNhap] ([MaPhieuNhap])
GO
ALTER TABLE [dbo].[ChiTietPhieuNhap]  WITH CHECK ADD FOREIGN KEY([MaTraiCay])
REFERENCES [dbo].[TraiCay] ([MaTraiCay])
GO
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD FOREIGN KEY([MaKH])
REFERENCES [dbo].[KhachHang] ([MaKH])
GO
ALTER TABLE [dbo].[HoaDon]  WITH CHECK ADD FOREIGN KEY([MaNV])
REFERENCES [dbo].[NhanVien] ([MaNV])
GO
ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD FOREIGN KEY([MaNCC])
REFERENCES [dbo].[NhaCungCap] ([MaNCC])
GO
ALTER TABLE [dbo].[PhieuNhap]  WITH CHECK ADD FOREIGN KEY([MaNV])
REFERENCES [dbo].[NhanVien] ([MaNV])
GO
ALTER TABLE [dbo].[TraiCay]  WITH CHECK ADD FOREIGN KEY([MaLoai])
REFERENCES [dbo].[LoaiTraiCay] ([MaLoai])
GO
