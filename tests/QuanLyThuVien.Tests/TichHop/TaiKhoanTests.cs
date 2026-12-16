using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class TaiKhoanTests : KiemThuCsdl
{
    private readonly TaiKhoanBUS bus = new();
    private readonly int maThuThu;

    public TaiKhoanTests()
    {
        bus.DangNhap("admin", "123456");
        maThuThu = Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MaVaiTro FROM VAITRO WHERE TenVaiTro = N'Thủ thư'"));
    }

    private int MaVaiTro(string ten) =>
        bus.LayVaiTro().Single(v => v.TenVaiTro == ten).MaVaiTro;

    [Fact]
    public void TaoTaiKhoan_DangNhapDuocVaKhongConTrongDanhSachChuaCoTaiKhoan()
    {
        var maNV = DuLieuMau.ThemNhanVien();
        Assert.Contains(bus.LayNhanVienChuaCoTaiKhoan(), nv => nv.MaNhanVien == maNV);

        Assert.True(bus.TaoTaiKhoan(new TaiKhoanDTO { MaNhanVien = maNV, TenDangNhap = "thuthu.lan", MaVaiTro = maThuThu }, "matkhau1", "matkhau1"));

        Assert.DoesNotContain(bus.LayNhanVienChuaCoTaiKhoan(), nv => nv.MaNhanVien == maNV);
        Assert.Equal(2, bus.LayTatCa().Rows.Count);
        Assert.NotNull(new TaiKhoanBUS().DangNhap("thuthu.lan", "matkhau1"));
        Assert.True(PhienLamViec.LaVaiTro(TenVaiTro.ThuThu));
    }

    [Theory]
    [InlineData("admin", "matkhau1", "matkhau1")]
    [InlineData("thủ.thư", "matkhau1", "matkhau1")]
    [InlineData("thuthu.lan", "12345", "12345")]
    [InlineData("thuthu.lan", "matkhau1", "matkhau2")]
    public void TaoTaiKhoan_ViPhamQD9_BiTuChoi(string tenDN, string matKhau, string nhapLai)
    {
        var maNV = DuLieuMau.ThemNhanVien();

        Assert.Throws<NghiepVuException>(() =>
            bus.TaoTaiKhoan(new TaiKhoanDTO { MaNhanVien = maNV, TenDangNhap = tenDN, MaVaiTro = maThuThu }, matKhau, nhapLai));
    }

    [Fact]
    public void MoiNhanVienToiDaMotTaiKhoan()
    {
        Assert.Throws<NghiepVuException>(() =>
            bus.TaoTaiKhoan(new TaiKhoanDTO { MaNhanVien = 1, TenDangNhap = "admin2", MaVaiTro = maThuThu }, "matkhau1", "matkhau1"));
    }

    [Fact]
    public void KhongDoiVaiTroHoacKhoaAdminCuoiCung()
    {
        Assert.Throws<NghiepVuException>(() => bus.DoiVaiTro("admin", maThuThu));
        Assert.NotEqual(string.Empty, bus.KiemTraDoiTrangThai("admin"));
        Assert.Throws<NghiepVuException>(() => bus.DoiTrangThai("admin"));
    }

    [Fact]
    public void CoAdminKhac_DoiVaiTroDuoc_NhungKhongTuKhoaMinh()
    {
        var maNV = DuLieuMau.ThemNhanVien();
        DuLieuMau.ThemTaiKhoan("admin2", "matkhau1", maNV, TenVaiTro.Admin);

        Assert.Equal("Không thể khóa tài khoản đang đăng nhập.", bus.KiemTraDoiTrangThai("admin"));
        Assert.True(bus.DoiVaiTro("admin2", MaVaiTro(TenVaiTro.QuanLy)));
        Assert.Equal(TenVaiTro.QuanLy, bus.LayTatCa().Rows.Cast<DataRow>().Single(d => d.Field<string>("TenDangNhap") == "admin2").Field<string>("TenVaiTro"));
    }

    [Fact]
    public void KhoaRoiMoKhoa_VaKhongMoKhoaNhanVienNghiViec()
    {
        var maNV = DuLieuMau.ThemNhanVien();
        DuLieuMau.ThemTaiKhoan("thuthu.lan", "matkhau1", maNV, TenVaiTro.ThuThu);

        Assert.True(bus.DoiTrangThai("thuthu.lan"));
        Assert.Throws<NghiepVuException>(() => new TaiKhoanBUS().DangNhap("thuthu.lan", "matkhau1"));
        Assert.True(bus.DoiTrangThai("thuthu.lan"));

        bus.DoiTrangThai("thuthu.lan");
        CsdlKiemThu.ThucThi("UPDATE NHANVIEN SET TrangThai = 0 WHERE MaNhanVien = @Ma", new { Ma = maNV });
        Assert.Throws<NghiepVuException>(() => bus.DoiTrangThai("thuthu.lan"));
    }

    [Fact]
    public void DatLaiMatKhau_MatKhauCuHetHieuLuc()
    {
        var maNV = DuLieuMau.ThemNhanVien();
        DuLieuMau.ThemTaiKhoan("thuthu.lan", "matkhau1", maNV, TenVaiTro.ThuThu);

        Assert.Throws<NghiepVuException>(() => bus.DatLaiMatKhau("thuthu.lan", "tam123", "tam124"));
        Assert.True(bus.DatLaiMatKhau("thuthu.lan", "tam123", "tam123"));

        Assert.Null(new TaiKhoanBUS().DangNhap("thuthu.lan", "matkhau1"));
        Assert.NotNull(new TaiKhoanBUS().DangNhap("thuthu.lan", "tam123"));
    }
}
