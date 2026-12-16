using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class ThamSoTests : KiemThuCsdl
{
    private readonly ThamSoBUS thamSoBUS = new();

    [Fact]
    public void GiaTriHienHanh_TheoDuLieuKhoiTao()
    {
        var giaTri = thamSoBUS.LayGiaTriHienHanh();

        Assert.Equal(18, giaTri[TenThamSo.TuoiToiThieu]);
        Assert.Equal(55, giaTri[TenThamSo.TuoiToiDa]);
        Assert.Equal(6, giaTri[TenThamSo.ThoiHanThe]);
        Assert.Equal(8, giaTri[TenThamSo.KhoangCachNamXuatBan]);
        Assert.Equal(5, giaTri[TenThamSo.SoSachMuonToiDa]);
        Assert.Equal(4, giaTri[TenThamSo.SoNgayMuonToiDa]);
    }

    [Fact]
    public void LayGiaTri_TheoNgayHieuLuc()
    {
        DuLieuMau.ThemThamSo(TenThamSo.ThoiHanThe, 12, DateTime.Today.AddDays(10));

        Assert.Equal(6, thamSoBUS.LayGiaTri(TenThamSo.ThoiHanThe, DateTime.Today.AddDays(9)));
        Assert.Equal(12, thamSoBUS.LayGiaTri(TenThamSo.ThoiHanThe, DateTime.Today.AddDays(10)));
        Assert.Equal(12, thamSoBUS.LayGiaTri(TenThamSo.ThoiHanThe, DateTime.Today.AddYears(1)));
    }

    [Fact]
    public void NgayTruocKhiCaiDat_DungGiaTriSomNhat()
    {
        Assert.Equal(6, thamSoBUS.LayGiaTri(TenThamSo.ThoiHanThe, new DateTime(2000, 1, 1)));
    }

    [Fact]
    public void ThamSoChuaThietLap_BaoLoi()
    {
        Assert.Throws<NghiepVuException>(() => thamSoBUS.LayGiaTri("KhongCo"));
    }
}
