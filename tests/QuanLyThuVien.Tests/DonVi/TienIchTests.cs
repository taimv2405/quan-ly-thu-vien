using QuanLyThuVien.BUS;

namespace QuanLyThuVien.Tests.DonVi;

public class TienIchTests
{
    [Fact]
    public void BamMatKhau_KhopVoiMatKhauAdminKhoiTao()
    {
        Assert.Equal("8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92", TaiKhoanBUS.BamMatKhau("123456"));
    }

    [Theory]
    [InlineData(MaHienThi.NhanVien, 3, "NV03")]
    [InlineData(MaHienThi.DocGia, 128, "DG0128")]
    [InlineData(MaHienThi.TheLoai, 1, "TL01")]
    [InlineData(MaHienThi.PhieuNhap, 42, "PN0042")]
    public void DinhMa_TheoMockup(string tienTo, int ma, string mongDoi)
    {
        Assert.Equal(mongDoi, MaHienThi.Dinh(tienTo, ma));
    }

    [Theory]
    [InlineData("DG0128", 128)]
    [InlineData("dg128", 128)]
    [InlineData(" 128 ", 128)]
    [InlineData("DGx", null)]
    [InlineData("0", null)]
    [InlineData("", null)]
    public void DocMa_ChapNhanCoHoacKhongTienTo(string chuoi, int? mongDoi)
    {
        Assert.Equal(mongDoi, MaHienThi.Doc(MaHienThi.DocGia, chuoi));
    }

    [Theory]
    [InlineData("1998-09-27", "2026-11-11", 28)]
    [InlineData("2008-11-12", "2026-11-11", 17)]
    [InlineData("2008-11-11", "2026-11-11", 18)]
    public void TinhTuoi_TronNam(string ngaySinh, string ngay, int mongDoi)
    {
        Assert.Equal(mongDoi, KiemTraDinhDang.TinhTuoi(DateTime.Parse(ngaySinh), DateTime.Parse(ngay)));
    }

    [Theory]
    [InlineData("lan.nt@thuvien.vn", true)]
    [InlineData("lan.nt@thuvien", false)]
    [InlineData("lan nt@thuvien.vn", false)]
    public void LaEmail(string chuoi, bool mongDoi)
    {
        Assert.Equal(mongDoi, KiemTraDinhDang.LaEmail(chuoi));
    }

    [Theory]
    [InlineData("0903 123 456", true)]
    [InlineData("0903-123-456", false)]
    [InlineData("123", false)]
    public void LaDienThoai(string chuoi, bool mongDoi)
    {
        Assert.Equal(mongDoi, KiemTraDinhDang.LaDienThoai(chuoi));
    }

    [Theory]
    [InlineData(2018, true)]
    [InlineData(2026, true)]
    [InlineData(2017, false)]
    [InlineData(2027, false)]
    public void KiemTraNamXuatBan_QD2(int nam, bool hopLe)
    {
        var loi = QuyTacDauSach.KiemTraNamXuatBan(nam, new DateTime(2026, 11, 11), 8);
        Assert.Equal(hopLe, loi.Length == 0);
    }
}
