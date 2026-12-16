using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class NhanVienTests : KiemThuCsdl
{
    private readonly NhanVienBUS bus = new();

    public NhanVienTests()
    {
        new TaiKhoanBUS().DangNhap("admin", "123456");
    }

    private static NhanVienDTO Mau() => new()
    {
        HoTen = " Nguyễn Thị Lan ",
        NgaySinh = new DateTime(1995, 3, 14),
        DiaChi = "12 Lê Lợi, Quận 1",
        DienThoai = "0903 123 456",
        Email = "lan.nt@thuvien.vn",
        NgayVaoLam = new DateTime(2024, 9, 1)
    };

    [Fact]
    public void Them_ChuanHoaVaTimDuocTheoMa()
    {
        var ma = bus.Them(Mau());

        var nv = bus.LayTheoMa(ma)!;
        Assert.Equal("Nguyễn Thị Lan", nv.HoTen);
        Assert.Equal("0903123456", nv.DienThoai);
        Assert.True(nv.TrangThai);
        Assert.Single(bus.Tim(MaHienThi.Dinh(MaHienThi.NhanVien, ma)).Rows);
        Assert.Single(bus.Tim("thị lan").Rows);
    }

    [Theory]
    [InlineData("", "lan@thuvien.vn", "0903123456")]
    [InlineData("Lan", "lan@thuvien", "0903123456")]
    [InlineData("Lan", "lan@thuvien.vn", "09-03")]
    public void Them_ThongTinSai_BiTuChoi(string hoTen, string email, string dienThoai)
    {
        var nv = Mau();
        nv.HoTen = hoTen;
        nv.Email = email;
        nv.DienThoai = dienThoai;

        Assert.Throws<NghiepVuException>(() => bus.Them(nv));
    }

    [Fact]
    public void CapNhat_GiuNguyenTrangThai()
    {
        var ma = bus.Them(Mau());
        var nv = bus.LayTheoMa(ma)!;
        nv.DiaChi = "98 Yên Đỗ";

        Assert.True(bus.CapNhat(nv));
        Assert.Equal("98 Yên Đỗ", bus.LayTheoMa(ma)!.DiaChi);
    }

    [Fact]
    public void Xoa_ChuaCoGiaoDich_XoaCaTaiKhoan()
    {
        var ma = bus.Them(Mau());
        DuLieuMau.ThemTaiKhoan("thuthu.lan", "matkhau1", ma, TenVaiTro.ThuThu);

        Assert.True(bus.Xoa(ma));
        Assert.Null(bus.LayTheoMa(ma));
        Assert.Null(CsdlKiemThu.LayGiaTri("SELECT 1 FROM TAIKHOAN WHERE TenDangNhap = 'thuthu.lan'"));
    }

    [Fact]
    public void DaCoGiaoDich_KhongXoaDuoc_ChuyenNghiViecVaKhoaTaiKhoan()
    {
        var ma = bus.Them(Mau());
        DuLieuMau.ThemTaiKhoan("thuthu.lan", "matkhau1", ma, TenVaiTro.ThuThu);
        DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Sách A"), 1, ma);

        Assert.True(bus.CoGiaoDich(ma));
        Assert.Throws<NghiepVuException>(() => bus.Xoa(ma));
        Assert.True(bus.ChuyenNghiViec(ma));
        Assert.False(bus.LayTheoMa(ma)!.TrangThai);
        Assert.Equal(false, CsdlKiemThu.LayGiaTri("SELECT TrangThai FROM TAIKHOAN WHERE TenDangNhap = 'thuthu.lan'"));
    }

    [Fact]
    public void KhongTacDongLenChinhMinh()
    {
        Assert.Throws<NghiepVuException>(() => bus.ChuyenNghiViec(PhienLamViec.MaNhanVien));
    }

    [Fact]
    public void KhongXoaAdminHoatDongCuoiCung()
    {
        var ma = bus.Them(Mau());
        DuLieuMau.ThemTaiKhoan("admin2", "matkhau1", ma, TenVaiTro.Admin);
        CsdlKiemThu.ThucThi("UPDATE TAIKHOAN SET TrangThai = 0 WHERE TenDangNhap = 'admin'");

        Assert.Throws<NghiepVuException>(() => bus.Xoa(ma));
    }

    [Fact]
    public void ThuThu_KhongDuocQuanLyNhanVien()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);

        Assert.Throws<NghiepVuException>(() => bus.Tim(null));
    }
}
