using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class DangNhapTests : KiemThuCsdl
{
    private readonly TaiKhoanBUS taiKhoanBUS = new();

    [Fact]
    public void AdminKhoiTao_DangNhapDuoc_VaMoPhien()
    {
        var tk = taiKhoanBUS.DangNhap("admin", "123456");

        Assert.NotNull(tk);
        Assert.True(PhienLamViec.LaVaiTro(TenVaiTro.Admin));
        Assert.Equal(1, PhienLamViec.MaNhanVien);
    }

    [Theory]
    [InlineData("admin", "sai")]
    [InlineData("khongco", "123456")]
    public void SaiTenHoacMatKhau_TraVeNull(string ten, string matKhau)
    {
        Assert.Null(taiKhoanBUS.DangNhap(ten, matKhau));
        Assert.False(PhienLamViec.DaDangNhap);
    }

    [Fact]
    public void BoTrong_BaoLoi()
    {
        Assert.Throws<NghiepVuException>(() => taiKhoanBUS.DangNhap(" ", ""));
    }

    [Fact]
    public void TaiKhoanBiKhoa_KhongDuocDangNhap()
    {
        var maNV = DuLieuMau.ThemNhanVien();
        DuLieuMau.ThemTaiKhoan("thuthu.lan", "matkhau1", maNV, TenVaiTro.ThuThu, hoatDong: false);

        Assert.Throws<NghiepVuException>(() => taiKhoanBUS.DangNhap("thuthu.lan", "matkhau1"));
        Assert.False(PhienLamViec.DaDangNhap);
    }

    [Fact]
    public void NhanVienNghiViec_KhongDuocDangNhap()
    {
        var maNV = DuLieuMau.ThemNhanVien(dangLam: false);
        DuLieuMau.ThemTaiKhoan("thuthu.bao", "matkhau1", maNV, TenVaiTro.ThuThu);

        Assert.Throws<NghiepVuException>(() => taiKhoanBUS.DangNhap("thuthu.bao", "matkhau1"));
    }
}
