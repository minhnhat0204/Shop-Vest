use master
drop database QLY_SHOPVEST
go
CREATE DATABASE[QLY_SHOPVEST]
 CONTAINMENT = NONE
GO
ALTER DATABASE [QLY_SHOPVEST] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [QLY_SHOPVEST].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [QLY_SHOPVEST] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET ARITHABORT OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [QLY_SHOPVEST] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [QLY_SHOPVEST] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [QLY_SHOPVEST] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET  ENABLE_BROKER 
GO
ALTER DATABASE [QLY_SHOPVEST] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [QLY_SHOPVEST] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [QLY_SHOPVEST] SET  MULTI_USER 
GO
ALTER DATABASE [QLY_SHOPVEST] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [QLY_SHOPVEST] SET DB_CHAINING OFF 
GO
ALTER DATABASE [QLY_SHOPVEST] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [QLY_SHOPVEST] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [QLY_SHOPVEST] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [QLY_SHOPVEST] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [QLY_SHOPVEST] SET QUERY_STORE = ON
GO
ALTER DATABASE [QLY_SHOPVEST] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [QLY_SHOPVEST]
GO
/****** Object:  Table [dbo].[CHITIETHOADON]    Script Date: 22-10-2025 10:50:07 PM ******/
CREATE TABLE [dbo].[CHITIETHOADON](
    [MAHD] int,
    [MAKH] int, -- Thêm cột này nếu code của bạn có lưu MAKH vào chi tiết
    [MASP] int,
    [GIASP] [decimal](18, 0) NULL,
    [SOLUONG] [int] NULL,
    [TONGTIEN] [decimal](18, 0) NULL,
 CONSTRAINT [PK_CHITIETHOADON] PRIMARY KEY CLUSTERED 
(
    [MAHD] ASC,
    [MASP] ASC
)
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DANHMUC]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
USE QLY_SHOPVEST
GO

CREATE TABLE [dbo].[DANHMUC](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[MADM]  AS (CONVERT([varchar](10),'DM'+right('000'+CONVERT([varchar](3),[ID]),(3)))) PERSISTED NOT NULL,
	[TENDANHMUC] [nvarchar](50) NULL,
PRIMARY KEY CLUSTERED 
(
	[MADM] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[DATLICH]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[DATLICH](
	[MADL] [varchar](10) NOT NULL,
	[MAKH] INT NULL,
	[NGAYHEN] [date] NULL,
PRIMARY KEY CLUSTERED 
(
	[MADL] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[HOADON]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[HOADON](
    [MAHD] [int] IDENTITY(1,1), 
    [MAKH] int, -- Đảm bảo khớp độ dài với bảng Khách hàng
    [MASP] int,
    [NGAYBAN] [datetime] NULL,
    [TRANGTHAI] [nvarchar](50) NULL,
    [THANHTOAN] [decimal](18, 0) NULL, -- Nên dùng decimal thay cho money để ít lỗi hơn
    [DIACHI] [nvarchar](MAX) NULL,
 CONSTRAINT [PK_HOADON] PRIMARY KEY CLUSTERED 
(
    [MAHD] ASC
)
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[KHACHHANG]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[KHACHHANG](
	[MAKH]  [int] IDENTITY(1,1) NOT NULL,
	[TENKH] [nvarchar](50) NULL,
	[DIACHI] [nvarchar](500) NULL,
	[SDT] [varchar](10) NULL,
	[EMAIL] [varchar](40) NULL,
	[GIOITINH] [nvarchar](4) NULL,
PRIMARY KEY CLUSTERED 
(
	[MAKH] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[LIENHE]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[LIENHE](
	[MALH] [varchar](10) NOT NULL,
	[THONGTIN] [nvarchar](50) NULL,
	[LOGO] [varchar](20) NULL,
PRIMARY KEY CLUSTERED 
(
	[MALH] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SANPHAM]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SANPHAM](
	[MASP]  [int] IDENTITY(1,1),
	[TENSP] [nvarchar](50) NULL,
	[XUATXU] [nvarchar](50) NULL,
	[CHATLIEU] [nvarchar](50) NULL,
	[GIA] [money] NULL,
	[MADM] [varchar](10) NULL,
	[HINHANH] [varchar](100) NULL,
	[MOTA] [nvarchar](200) NULL,
PRIMARY KEY CLUSTERED 
(
	[MASP] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SIZE]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SIZE](
	[MASIZE] [int] IDENTITY(1,1) NOT NULL,
	[SIZE] [nvarchar](5) NULL,
	[SOKG] [nvarchar](40) NULL,
	[CHIEUCAO] [nvarchar](30) NULL,
PRIMARY KEY CLUSTERED 
(
	[MASIZE] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SUKIEN]    Script Date: 22-10-2025 10:50:07 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SUKIEN](
	[MASK] [varchar](10) NOT NULL,
	[TENSK] [nvarchar](50) NULL,
	[HINHANH] [nvarchar](20) NULL,
	[MOTA] [nvarchar](max) NULL,
	[GIAMGIA] [float] NULL,

PRIMARY KEY CLUSTERED 
(
	[MASK] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[SANPHAM]  WITH CHECK ADD  CONSTRAINT [FK_SANPHAM] FOREIGN KEY([MADM])
REFERENCES [dbo].[DANHMUC] ([MADM])
GO
ALTER TABLE [dbo].[SANPHAM] CHECK CONSTRAINT [FK_SANPHAM]
GO
USE [master]
GO
ALTER DATABASE [QLY_SHOPVEST] SET  READ_WRITE 
use QLY_SHOPVEST
-----------------đăng nhập---------------------------
CREATE TABLE DANGNHAP
(	
	MADN INT IDENTITY PRIMARY KEY,
	EMAIL NVARCHAR(50),
	MATKHAU VARCHAR(50),
	QUYEN NVARCHAR(50)
)
GO
use QLY_SHOPVEST
----------------------DỮ LIỆU BẢNG DANH MỤC
INSERT INTO DANHMUC(TENDANHMUC) VALUES
( N'Phong cách Mỹ'),
(N'Phong cách Anh'),
(N'Phong cách Ý'),
(N'Two-piece suit'),
(N'Three-piece suit'),
(N'Blazer'),
(N'Tuxedo')


select * from DANHMUC
----------------------DỮ LIỆU BẢNG KHÁCH HÀNG
INSERT INTO KHACHHANG(TENKH,DIACHI,SDT,EMAIL,GIOITINH) VALUES
(N'Lê Quốc Huy',N'111 khu phố abc, thành phố Buôn Mê Thuột,tỉnh Lâm Đồng','0901023100','lequochuyu@gmail.com',N'Nam'),
(N'Nguyễn Thị Thùy Dương',N'111 khu phố xyz, thành phố Sa Đéc,tỉnh Đồng Tháp','0901012345','nguyenthithuyduong@gmail.com',N'Nữ'),
(N'Cao Thị Kim Chi',N'111 khu phố aaac,t,tỉnh Quảng Ngãi','0901054321','caothikimchi@gmail.com',N'Nữ'),
(N'Nguyễn Hoài Nam',N' 15523 khu phố aa, tỉnh Bình Dương','0902001982','nguyenhoainam@gmail.com',N'Nam')
SELECT * FROM KHACHHANG
--------------DỮ LIỆU BẢNG SIZE
SELECT * FROM SIZE
INSERT INTO SIZE (SIZE,SOKG,CHIEUCAO) VALUES
('XS','50-55KG','1m5 - 1m6'),
('S','60-70KG','1m6 - 1m7'),
('M','75-80KG','1m65 - 1m72'),
('L','75-85KG','1m7 - 1m8'),
('XL','80-90KG','1m72 - 1m8'),
('xXL','80-90KG',N'trên 1m8')
--------------DỮ LIỆU BẢNG ĐẶT LỊCH
set dateformat dmy
INSERT INTO DATLICH VALUES
('DL001','KH005','5-7-2025'),
('DL002','KH001','11-8-2025'),
('DL003','KH004','1-9-2025'),
('DL004','KH003','15-9-2025'),
('DL005','KH002','29-9-2025'),
('DL006','KH008','23-10-2025')
select * from DATLICH
--------------DỮ LIỆU BẢNG SỰ KIỆN
INSERT INTO SUKIEN VALUES
('SK001',N'MÙA HÈ RỰC CHÁY','skienhe.png',N'Xuân Hạ Thu Đông, một năm bốn mùa với Thu nhẹ nhàng, Đông se lạnh, Xuân ấm áp, Hè rực lửa bên cạnh những ánh nắng chói chan thì thời tiết phù hợp cho nhiều sự kiện, lễ hội trang trọng như lễ cưới, hội nghị hoặc đơn giản là một buổi chụp hình kỉ niệm. Để mang lại cho mọi người một ngày đáng nhớ với sự trang trọng cửa hàng sẽ giảm giá 8% cho tổng bill',0.08),
('SK002',N'Kỉ NIỆM 5 NĂM','skien5nam.png',N'Nhân dịp kỉ niệm 5 năm ngày thành lập cửa hàng, chúng tôi xin cảm ơn sự đồng hành, tin tưởng mà khách hàng dành cho chúng tôi, để bày tỏ sự cảm kích cửa hàng xin giảm giá 15% tổng bill',0.15),
('SK003',N'NGÀY CỦA CHA','skienngaycuacha.png',N'Nhân dịp ngày của cha, những người nuôi dưỡng chúng ta nên người, không ngại gian khó giữa trưa hè oi bức, những đêm mưa giông đem cho ta những bữa cơm, quyển tập để ta trưởng thành, cửa hàng giảm giá 10% tổng bill',0.1)
----------DỮ LIỆU BẢNG HOADON
SELECT * FROM HOADON
set dateformat dmy
INSERT INTO HOADON(MAKH,MASP,NGAYBAN,DIACHI,TRANGTHAI,THANHTOAN) VALUES
('1','2','21-01-2025',N' 111 khu phố abc, thành phố Buôn Mê Thuột,tỉnh Lâm Đồng',N'Hoàn Thành',2500000),
('2','5','21-07-2025',N'111 khu phố xyz, thành phố Sa Đéc,tỉnh Đồng Tháp',N'Hoàn Thành',2500000),
('3','4','21-06-2025',N'111 khu phố aaac,t,tỉnh Quảng Ngãi',N'Hoàn Thành',2500000),
('4','8','30-05-2025',N' 15523 khu phố aa, tỉnh Bình Dương',N'Hoàn Thành',2500000)

--------DỮ LIỆU BẢNG CHI TIẾT HÓA ĐƠN
INSERT INTO CHITIETHOADON VALUES
-- HD001 - KH001
('1', '1', '1', 2500000, 1, 2500000),
('1', '1', '2', 3200000, 1, 3200000),
-- HD002 - KH002
('2', '2', '3', 3200000, 1, 3200000),
('2', '2', '4', 3200000, 1, 3200000),
-- HD003 - KH003
('3', '3', '5', 3200000, 1, 3200000),
('3', '3', '6', 3200000, 2, 6400000),
-- HD004 - KH004
('4', '4', '7', 3200000, 1, 3200000),
('4', '4', '8', 3200000, 1, 3200000),
-- HD005 - KH001
('5', '1', '9', 4200000, 1, 4200000),
('5', '1', '10', 4200000, 1, 4200000),
-- HD006 - KH002
('6', '2', '11', 4200000, 1, 4200000),
('6', '2', '12', 4200000, 1, 4200000),
-- HD007 - KH003
('7', '3', '13', 4800000, 1, 4800000),
('7', '3', '14', 4200000, 1, 4200000)

--------DỮ LIỆU BẢNG SẢN PHẨM
INSERT INTO [dbo].[SANPHAM] ([TENSP], [XUATXU], [CHATLIEU], [GIA], [MADM], [HINHANH], [MOTA]) VALUES
(N'Vest 2 mảnh đen cổ điển', N'Việt Nam', N'Vải Wool pha', 2500000, 'DM001', 'vest2manh_codien.jpg', N'Bộ vest 2 mảnh màu đen, phong cách công sở.'),
(N'Vest 2 mảnh xanh rêu', N'Anh', N'Vải Tweed', 3200000, 'DM001', 'vest2manh_xanhreu.jfif', N'Bộ vest 2 mảnh chất Tweed, màu xanh rêu.'),
(N'Vest 2 mảnh dark burnt orange', N'Anh', N'Vải Tweed', 3200000, 'DM001', 'vest2manh_darkburnt_orange.jfif', N'Bộ vest 2 mảnh chất lượng cao từ Anh.'),
(N'Vest 2 mảnh trắng', N'Anh', N'Vải Cotton', 3200000, 'DM001', 'vest2manh_trang.jfif', N'Bộ vest 2 mảnh trắng cho các bữa tiệc sang trọng, đám cưới.'),
-- Vest 3 mảnh
(N'Vest 3 mảnh than chì', N'Anh', N'Vải Wool', 3200000, 'DM005', 'vest3manh_thanchi.jfif', N'Bộ vest 3 mảnh màu than chì'),
(N'Vest 3 mảnh xám xanh', N'Pháp', N'Vải Wool 100%', 3200000, 'DM005', 'vest3manh_xamxanh.jpg', N'Bộ vest 3 mảnh màu xám tro'),
(N'Vest 3 mảnh nâu đất', N'Ý', N'Vải Cotton', 3200000, 'DM005', 'vest3manh_naudat.jfif', N'Bộ vest 3 mảnh màu nâu đất'),
(N'Vest 3 mảnh đen', N'Anh', N'Vải Tweed', 3200000, 'DM005', 'vest3manh_den.jpg', N'Bộ vest 3 mảnh màu đen'),
-- Gile
(N'Gile đen', N'Pháp', N'Vải Wool pha', 4200000, 'DM002', 'gile_den.jpg', N'Gile màu kem sang trọng, dễ phối đồ.'),
(N'Gile màu xám nhạt', N'Ý', N'Vải Cotton', 4200000, 'DM002', 'gile_mauxamnhat.jpg', N'Gile màu be quý phái.'),
(N'Gile màu xanh navy', N'Anh', N'Vải Wool pha', 4200000, 'DM002', 'gile_xanhnavy.jfif', N'Gile xanh navy nhẹ, dễ phối đồ.'),
(N'Gile màu xám tro', N'Pháp', N'Vải Wool', 4200000, 'DM002', 'gile_xamtro.jfif', N'Gile xám tro lịch lãm cho các bữa tiệc.'),
-- Tuxedo
(N'Tuxedo đen bóng', N'Pháp', N'Vải Satin bóng', 4800000, 'DM007', 'tuxedo_denbong.jpg', N'Tuxedo đen cổ shawl'),
(N'Tuxedo trắng viền đen', N'Pháp', N'Vải Satin', 4200000, 'DM007', 'tuxedotrang_vienden.jpg', N'Tuxedo trắng dành cho tiệc tối'),
(N'Tuxedo xanh navy', N'Ý', N'Vải Satin', 4200000, 'DM007', 'tuxedo_xanhnavy.jfif', N'Tuxedo xanh navy thoáng mát'),
(N'Tuxedo đen', N'Anh', N'Vải Wool', 4200000, 'DM007', 'tuxedo_den.jpg', N'Tuxedo đen tinh tế'),
-- Blazer
(N'Blazer xanh navy', N'Ý', N'Vải Linen', 2900000, 'DM006', 'blazer_xanhnavy.jfif', N'Blazer xanh navy nhẹ'),
(N'Blazer đen', N'Mỹ', N'Vải Linen', 2900000, 'DM006', 'blazer_den.jfif', N'Blazer đen trang trọng'),
(N'Blazer xám đậm', N'Anh', N'Vải Cotton', 2900000, 'DM006', 'blazer_xamdam.jpg', N'Blazer xám đậm quý phái'),
(N'Blazer nâu', N'Ý', N'Vải Linen', 2900000, 'DM006', 'blazer_nau.png', N'Blazer nâu tao nhã');
GO
-----bảng đăng nhập
INSERT INTO DANGNHAP(EMAIL,MATKHAU,QUYEN) VALUES
('buixuanhieu@gmail.com','xuanhieu123','Admin'),
('huynhminhquan@gmail.com','minhquan456','Nhân Viên'),
('duongminhnghia@gmail.com','minhnghia789','Admin'),
('duongminhnhat@gmail.com','minhnhat199',N'Nhân viên'),
('lequochuyu@gmail.com','quochuy000',N'Khách hàng'),
('nguyenthithuyduong@gmail.com','123456',N'Khách hàng'),
('caothikimchi@gmail.com','687911',N'Khách hàng'),
('nguyenhoainam@gmail.com','abcxyz',N'Khách hàng')

go
select *   from DANGNHAP
USE QLY_SHOPVEST
alter table CHITIETHOADON
ADD CONSTRAINT FK_CTSP FOREIGN KEY(MASP) REFERENCES SANPHAM(MASP),
	CONSTRAINT FK_CTKH FOREIGN KEY(MAKH) REFERENCES KHACHHANG(MAKH)
	
	USE QLY_SHOPVEST
alter table HOADON
ADD CONSTRAINT FK_HD FOREIGN KEY(MAKH) REFERENCES KHACHHANG(MAKH)
  
  alter table DATLICH
ADD CONSTRAINT FK_DL FOREIGN KEY(MAKH) REFERENCES KHACHHANG(MAKH)

use master 
drop database QLY_SHOPVEST