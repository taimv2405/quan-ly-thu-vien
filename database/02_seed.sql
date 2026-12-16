USE QLThuVien;
GO

INSERT INTO VAITRO (TenVaiTro) VALUES
(N'Admin'),
(N'Quản lý thư viện'),
(N'Thủ thư');

INSERT INTO NHANVIEN (HoTen, NgaySinh, DiaChi, DienThoai, Email, NgayVaoLam, TrangThai) VALUES
(N'Quản Trị Hệ Thống', NULL, NULL, NULL, NULL, CAST(GETDATE() AS DATE), 1);

INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, MaNhanVien, MaVaiTro, TrangThai) VALUES
('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 1, 1, 1);

INSERT INTO LOAIDOCGIA (TenLoaiDocGia) VALUES (N'X'), (N'Y');
INSERT INTO THELOAI (TenTheLoai) VALUES (N'A'), (N'B'), (N'C');

DECLARE @i INT = 1;
WHILE @i <= 100
BEGIN
    INSERT INTO TACGIA (TenTacGia) VALUES (N'Tác giả ' + CAST(@i AS NVARCHAR(10)));
    SET @i = @i + 1;
END;

INSERT INTO THAMSO (TenThamSo, GiaTri, NgayQuyDinh) VALUES
('TuoiToiThieu', 18, CAST(GETDATE() AS DATE)),
('TuoiToiDa', 55, CAST(GETDATE() AS DATE)),
('ThoiHanThe', 6, CAST(GETDATE() AS DATE)),
('KhoangCachNamXuatBan', 8, CAST(GETDATE() AS DATE)),
('SoSachMuonToiDa', 5, CAST(GETDATE() AS DATE)),
('SoNgayMuonToiDa', 4, CAST(GETDATE() AS DATE));
GO
