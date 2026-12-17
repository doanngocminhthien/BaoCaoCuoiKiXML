-- Cơ sở dữ liệu cho bài Quản lý cửa hàng bán giày. Mở bằng SSMS rồi bấm F5.
IF DB_ID(N'QuanLyGiay') IS NOT NULL
BEGIN
    RAISERROR(N'Database QuanLyGiay đã tồn tại, script dừng lại để không ghi đè.', 16, 1);
    SET NOEXEC ON;
END
GO
CREATE DATABASE QuanLyGiay;
GO
USE QuanLyGiay;
GO

CREATE TABLE DanhMuc (
    MaDM  NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenDM NVARCHAR(100) NOT NULL,
    MoTa  NVARCHAR(255) NOT NULL DEFAULT N''
);
CREATE TABLE SanPham (
    MaSP       NVARCHAR(10)  NOT NULL PRIMARY KEY,
    TenSP      NVARCHAR(150) NOT NULL,
    MaDM       NVARCHAR(10)  NOT NULL REFERENCES DanhMuc(MaDM),
    Hang       NVARCHAR(50)  NOT NULL,
    Size       INT           NOT NULL CHECK (Size BETWEEN 15 AND 50),
    MauSac     NVARCHAR(50)  NOT NULL,
    Gia        DECIMAL(18,0) NOT NULL CHECK (Gia > 0),
    SoLuongTon INT           NOT NULL CHECK (SoLuongTon >= 0)
);
CREATE TABLE NhanVien (
    MaNV        NVARCHAR(10)  NOT NULL PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(10)   NOT NULL,
    ChucVu      NVARCHAR(100) NOT NULL,
    TaiKhoan    NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau     VARCHAR(64)   NOT NULL,
    Quyen       VARCHAR(10)   NOT NULL CHECK (Quyen IN ('QuanLy', 'NhanVien'))
);
CREATE TABLE HoaDon (
    MaHD         NVARCHAR(10)  NOT NULL PRIMARY KEY,
    NgayLap      DATE          NOT NULL,
    MaNV         NVARCHAR(10)  NOT NULL REFERENCES NhanVien(MaNV),
    TenKhachHang NVARCHAR(100) NOT NULL,
    TongTien     DECIMAL(18,0) NOT NULL CHECK (TongTien > 0)
);
CREATE TABLE ChiTietHoaDon (
    MaHD    NVARCHAR(10)  NOT NULL REFERENCES HoaDon(MaHD),
    MaSP    NVARCHAR(10)  NOT NULL REFERENCES SanPham(MaSP),
    SoLuong INT           NOT NULL CHECK (SoLuong > 0),
    DonGia  DECIMAL(18,0) NOT NULL CHECK (DonGia > 0),
    PRIMARY KEY (MaHD, MaSP)
);
GO

INSERT INTO DanhMuc (MaDM, TenDM, MoTa) VALUES
(N'DM01', N'Giày thể thao', N'Giày chạy bộ, tập gym và vận động hằng ngày'),
(N'DM02', N'Giày tây', N'Giày da công sở và dự tiệc'),
(N'DM03', N'Sandal', N'Dép quai hậu thoáng mát, đi học và đi chơi'),
(N'DM04', N'Giày boot', N'Giày cổ cao thời trang và đi phượt');
GO

INSERT INTO SanPham (MaSP, TenSP, MaDM, Hang, Size, MauSac, Gia, SoLuongTon) VALUES
(N'SP01', N'Giày chạy bộ Pegasus 40', N'DM01', N'Nike', 41, N'Đen trắng', 2850000, 15),
(N'SP02', N'Giày thể thao Ultraboost Light', N'DM01', N'Adidas', 42, N'Xanh navy', 3200000, 10),
(N'SP03', N'Giày tây Oxford da bò', N'DM02', N'Biti''s', 40, N'Nâu', 1450000, 8),
(N'SP04', N'Sandal quai ngang Hunter', N'DM03', N'Biti''s', 39, N'Xám', 520000, 25),
(N'SP05', N'Giày boot Chelsea da lộn', N'DM04', N'Dr. Martens', 41, N'Đen', 4100000, 5);
GO

INSERT INTO NhanVien (MaNV, HoTen, SoDienThoai, ChucVu, TaiKhoan, MatKhau, Quyen) VALUES
(N'NV01', N'Nguyễn Văn An', N'0901234567', N'Quản lý cửa hàng', N'admin', N'240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', N'QuanLy'),
(N'NV02', N'Trần Thị Bình', N'0912345678', N'Nhân viên bán hàng', N'nhanvien', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien'),
(N'NV03', N'Lê Hoàng Cường', N'0987654321', N'Nhân viên kho', N'kho', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien');
GO

INSERT INTO HoaDon (MaHD, NgayLap, MaNV, TenKhachHang, TongTien) VALUES
(N'HD01', N'2026-12-10', N'NV02', N'Phạm Minh Đức', 3370000),
(N'HD02', N'2026-12-12', N'NV01', N'Hoàng Lan Anh', 6400000),
(N'HD03', N'2026-12-15', N'NV02', N'Vũ Quốc Huy', 5550000);
GO

INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES
(N'HD01', N'SP01', 1, 2850000),
(N'HD01', N'SP04', 1, 520000),
(N'HD02', N'SP02', 2, 3200000),
(N'HD03', N'SP03', 1, 1450000),
(N'HD03', N'SP05', 1, 4100000);
GO

SET NOEXEC OFF;
GO
