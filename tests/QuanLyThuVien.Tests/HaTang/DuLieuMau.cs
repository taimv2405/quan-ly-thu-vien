using QuanLyThuVien.BUS;

namespace QuanLyThuVien.Tests.HaTang;

public static class DuLieuMau
{
    public static int ThemNhanVien(string hoTen = "Nguyễn Thị Lan", bool dangLam = true)
    {
        CsdlKiemThu.ThucThi(
            "INSERT INTO NHANVIEN (HoTen, NgayVaoLam, TrangThai) VALUES (@HoTen, '2024-09-01', @TrangThai)",
            new { HoTen = hoTen, TrangThai = dangLam });
        return Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MAX(MaNhanVien) FROM NHANVIEN"));
    }

    public static void ThemTaiKhoan(string tenDN, string matKhau, int maNhanVien, string tenVaiTro, bool hoatDong = true)
    {
        CsdlKiemThu.ThucThi(
            """
            INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, MaNhanVien, MaVaiTro, TrangThai)
            SELECT @TenDN, @MatKhau, @MaNhanVien, MaVaiTro, @TrangThai FROM VAITRO WHERE TenVaiTro = @VaiTro
            """,
            new { TenDN = tenDN, MatKhau = TaiKhoanBUS.BamMatKhau(matKhau), MaNhanVien = maNhanVien, VaiTro = tenVaiTro, TrangThai = hoatDong });
    }

    public static int ThemDocGia(string hoTen = "Nguyễn Minh Khang", DateTime? ngayLapThe = null, long tongNo = 0)
    {
        CsdlKiemThu.ThucThi(
            """
            INSERT INTO DOCGIA (HoTen, MaLoaiDocGia, NgaySinh, DiaChi, Email, NgayLapThe, TongNo, TrangThai)
            VALUES (@HoTen, 1, '1998-09-27', N'98 Yên Đỗ', 'khang@example.com', @NgayLapThe, @TongNo, 1)
            """,
            new { HoTen = hoTen, NgayLapThe = ngayLapThe ?? DateTime.Today, TongNo = tongNo });
        return Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MAX(MaDocGia) FROM DOCGIA"));
    }

    public static int ThemDauSach(string ten, int maTheLoai = 1, int maTacGia = 1, int nam = 2023)
    {
        CsdlKiemThu.ThucThi(
            "INSERT INTO DAUSACH (TenDauSach, MaTheLoai, MaTacGia, NamXuatBan, NhaXuatBan) VALUES (@Ten, @TL, @TG, @Nam, N'NXB Trẻ')",
            new { Ten = ten, TL = maTheLoai, TG = maTacGia, Nam = nam });
        return Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MAX(MaDauSach) FROM DAUSACH"));
    }

    public static List<int> NhapCuon(int maDauSach, int soLuong, int maNhanVien = 1)
    {
        CsdlKiemThu.ThucThi(
            """
            IF NOT EXISTS (SELECT 1 FROM NHACUNGCAP) INSERT INTO NHACUNGCAP (TenNhaCungCap) VALUES (N'Nhà sách A');
            INSERT INTO PHIEUNHAP (NgayNhap, MaNhaCungCap, MaNhanVien) SELECT CAST(GETDATE() AS DATE), MIN(MaNhaCungCap), @NV FROM NHACUNGCAP;
            INSERT INTO CT_PHIEUNHAP (MaPhieuNhap, MaDauSach, SoLuong, TriGia) VALUES ((SELECT MAX(MaPhieuNhap) FROM PHIEUNHAP), @DS, @SL, 50000);
            """,
            new { NV = maNhanVien, DS = maDauSach, SL = soLuong });
        var ma = new List<int>();
        for (var i = 0; i < soLuong; i++)
        {
            CsdlKiemThu.ThucThi(
                "INSERT INTO CUONSACH (MaDauSach, MaPhieuNhap, TinhTrang) VALUES (@DS, (SELECT MAX(MaPhieuNhap) FROM PHIEUNHAP), 0)",
                new { DS = maDauSach });
            ma.Add(Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MAX(MaCuonSach) FROM CUONSACH")));
        }

        return ma;
    }

    public static int ChoMuon(int maDocGia, int maCuon, DateTime ngayMuon, int soNgay = 4, int maNhanVien = 1)
    {
        CsdlKiemThu.ThucThi(
            """
            INSERT INTO PHIEUMUON (MaDocGia, NgayMuon, HanTra, MaNhanVien) VALUES (@DG, @Ngay, DATEADD(DAY, @SoNgay, @Ngay), @NV);
            INSERT INTO CT_PHIEUMUON (MaPhieuMuon, MaCuonSach) VALUES ((SELECT MAX(MaPhieuMuon) FROM PHIEUMUON), @Cuon);
            UPDATE CUONSACH SET TinhTrang = 1 WHERE MaCuonSach = @Cuon;
            """,
            new { DG = maDocGia, Ngay = ngayMuon, SoNgay = soNgay, NV = maNhanVien, Cuon = maCuon });
        return Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MAX(MaCTPhieuMuon) FROM CT_PHIEUMUON"));
    }

    public static void ThemThamSo(string ten, int giaTri, DateTime ngay)
    {
        CsdlKiemThu.ThucThi("INSERT INTO THAMSO (TenThamSo, GiaTri, NgayQuyDinh) VALUES (@Ten, @GiaTri, @Ngay)",
            new { Ten = ten, GiaTri = giaTri, Ngay = ngay });
    }

    public static void DangNhapVaiTro(string tenVaiTro)
    {
        var maNV = ThemNhanVien("Người dùng kiểm thử");
        var tenDN = "kt" + maNV;
        ThemTaiKhoan(tenDN, "matkhau1", maNV, tenVaiTro);
        new TaiKhoanBUS().DangNhap(tenDN, "matkhau1");
    }
}
