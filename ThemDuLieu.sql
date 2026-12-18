-- Dữ liệu bổ sung cho bài Quản lý cửa hàng bán giày: +5 danh mục, +15 sản phẩm, +5 nhân viên, +5 hóa đơn.
-- Chạy SAU KHI đã chạy QuanLyGiay.sql (script này không tạo database). Mở bằng SSMS rồi bấm F5.
-- Mật khẩu của 5 nhân viên mới đều là 123456 (đã băm SHA-256, giống cách chương trình kiểm tra).
-- Số lượng tồn kho của sản phẩm mới đã được tính sau khi trừ số lượng bán trong 5 hóa đơn mới.
USE QuanLyGiay;
GO
IF EXISTS (SELECT 1 FROM DanhMuc WHERE MaDM = N'DM05')
BEGIN
    RAISERROR(N'Dữ liệu bổ sung đã được chèn trước đó, script dừng lại để không bị trùng mã.', 16, 1);
    SET NOEXEC ON;
END
GO

INSERT INTO DanhMuc (MaDM, TenDM, MoTa) VALUES
(N'DM05', N'Giày sneaker', N'Giày sneaker thời trang, đi học và đi chơi'),
(N'DM06', N'Giày lười', N'Giày lười da, tiện lợi đi làm và đi phố'),
(N'DM07', N'Dép tông và dép lê', N'Dép đi trong nhà, đi biển và đi bơi'),
(N'DM08', N'Giày cao gót', N'Giày nữ cao gót công sở và dự tiệc'),
(N'DM09', N'Giày trẻ em', N'Giày và sandal cho bé từ 3 đến 12 tuổi');
GO

INSERT INTO SanPham (MaSP, TenSP, MaDM, Hang, Size, MauSac, Gia, SoLuongTon) VALUES
(N'SP06', N'Giày sneaker Air Force 1', N'DM05', N'Nike', 42, N'Trắng', 2929000, 12),
(N'SP07', N'Giày sneaker Stan Smith', N'DM05', N'Adidas', 41, N'Trắng xanh lá', 2800000, 14),
(N'SP08', N'Giày sneaker Chuck Taylor All Star', N'DM05', N'Converse', 40, N'Đen', 1450000, 18),
(N'SP09', N'Giày lười da nam Penny Loafer', N'DM06', N'Biti''s', 41, N'Nâu đậm', 1290000, 9),
(N'SP10', N'Giày lười da Bradley', N'DM06', N'Clarks', 42, N'Đen', 3290000, 6),
(N'SP11', N'Dép tông Havaianas Top', N'DM07', N'Havaianas', 38, N'Xanh dương', 250000, 38),
(N'SP12', N'Dép lê Adilette', N'DM07', N'Adidas', 43, N'Đen', 650000, 29),
(N'SP13', N'Giày cao gót mũi nhọn 7cm', N'DM08', N'Vascara', 37, N'Đỏ', 890000, 9),
(N'SP14', N'Giày cao gót block heel 5cm', N'DM08', N'Juno', 36, N'Be', 750000, 12),
(N'SP15', N'Giày bé gái Hunter Kids', N'DM09', N'Biti''s', 30, N'Hồng', 480000, 16),
(N'SP16', N'Giày thể thao trẻ em Revolution', N'DM09', N'Nike', 32, N'Xanh dương', 1190000, 9),
(N'SP17', N'Giày chạy bộ Gel-Kayano 29', N'DM01', N'Asics', 42, N'Xám cam', 4200000, 6),
(N'SP18', N'Giày tây Derby da bóng', N'DM02', N'Pierre Cardin', 41, N'Đen', 1890000, 10),
(N'SP19', N'Sandal Hurricane XLT', N'DM03', N'Teva', 40, N'Xanh rêu', 1650000, 11),
(N'SP20', N'Giày boot 6-Inch Premium', N'DM04', N'Timberland', 43, N'Vàng lúa mạch', 4900000, 3);
GO

INSERT INTO NhanVien (MaNV, HoTen, SoDienThoai, ChucVu, TaiKhoan, MatKhau, Quyen) VALUES
(N'NV04', N'Nguyễn Thị Mai', N'0932111222', N'Nhân viên bán hàng', N'mai.nt', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien'),
(N'NV05', N'Trần Quốc Bảo', N'0945222333', N'Nhân viên bán hàng', N'bao.tq', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien'),
(N'NV06', N'Lê Thu Hà', N'0356333444', N'Thu ngân', N'ha.lt', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien'),
(N'NV07', N'Phạm Gia Huy', N'0778444555', N'Nhân viên kho', N'huy.pg', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien'),
(N'NV08', N'Đặng Ngọc Trâm', N'0869555666', N'Nhân viên bán hàng', N'tram.dn', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'NhanVien');
GO

INSERT INTO HoaDon (MaHD, NgayLap, MaNV, TenKhachHang, TongTien) VALUES
(N'HD04', N'2026-12-11', N'NV04', N'Nguyễn Thanh Tùng', 3429000),
(N'HD05', N'2026-12-13', N'NV05', N'Võ Thị Kim Ngân', 4850000),
(N'HD06', N'2026-12-16', N'NV06', N'Bùi Anh Thư', 2530000),
(N'HD07', N'2026-12-17', N'NV07', N'Trương Minh Khôi', 7800000),
(N'HD08', N'2026-12-18', N'NV08', N'Đỗ Hải Yến', 3800000);
GO

INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES
(N'HD04', N'SP06', 1, 2929000),
(N'HD04', N'SP11', 2, 250000),
(N'HD05', N'SP17', 1, 4200000),
(N'HD05', N'SP12', 1, 650000),
(N'HD06', N'SP13', 2, 890000),
(N'HD06', N'SP14', 1, 750000),
(N'HD07', N'SP20', 1, 4900000),
(N'HD07', N'SP08', 2, 1450000),
(N'HD08', N'SP15', 2, 480000),
(N'HD08', N'SP16', 1, 1190000),
(N'HD08', N'SP19', 1, 1650000);
GO

SET NOEXEC OFF;
GO
