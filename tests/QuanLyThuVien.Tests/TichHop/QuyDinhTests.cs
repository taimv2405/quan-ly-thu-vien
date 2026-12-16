using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class QuyDinhTests : KiemThuCsdl
{
    private readonly ThamSoBUS bus = new();

    public QuyDinhTests()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.QuanLy);
    }

    [Theory]
    [InlineData(TenThamSo.TuoiToiThieu, 60, TenThamSo.TuoiToiDa)]
    [InlineData(TenThamSo.TuoiToiThieu, -1, TenThamSo.TuoiToiThieu)]
    [InlineData(TenThamSo.ThoiHanThe, 0, TenThamSo.ThoiHanThe)]
    [InlineData(TenThamSo.KhoangCachNamXuatBan, -1, TenThamSo.KhoangCachNamXuatBan)]
    [InlineData(TenThamSo.SoSachMuonToiDa, 0, TenThamSo.SoSachMuonToiDa)]
    [InlineData(TenThamSo.SoNgayMuonToiDa, 0, TenThamSo.SoNgayMuonToiDa)]
    public void KiemTra_ChiRoThamSoSai(string ten, int giaTri, string thamSoSai)
    {
        var moi = bus.LayGiaTriHienHanh();
        moi[ten] = giaTri;

        var (loi, sai) = bus.KiemTraChiTiet(moi);

        Assert.NotEmpty(loi);
        Assert.Equal(thamSoSai, sai);
        Assert.Throws<NghiepVuException>(() => bus.CapNhat(moi));
    }

    [Fact]
    public void CapNhat_ApDungChoLanSau_GiuLichSu()
    {
        DuLieuMau.ThemThamSo(TenThamSo.SoNgayMuonToiDa, 4, DateTime.Today.AddDays(-10));
        CsdlKiemThu.ThucThi("DELETE FROM THAMSO WHERE TenThamSo = 'SoNgayMuonToiDa' AND NgayQuyDinh = CAST(GETDATE() AS DATE)");
        var moi = bus.LayGiaTriHienHanh();
        moi[TenThamSo.TuoiToiDa] = 60;
        moi[TenThamSo.SoNgayMuonToiDa] = 7;

        Assert.True(bus.CapNhat(moi));

        Assert.Equal(60, bus.LayGiaTri(TenThamSo.TuoiToiDa));
        Assert.Equal(7, bus.LayGiaTri(TenThamSo.SoNgayMuonToiDa));
        Assert.Equal(4, bus.LayGiaTri(TenThamSo.SoNgayMuonToiDa, DateTime.Today.AddDays(-1)));
        Assert.Equal(2, bus.LayTatCa().Count(t => t.TenThamSo == TenThamSo.SoNgayMuonToiDa));
    }

    [Fact]
    public void CapNhat_HaiLanTrongNgay_KhongLoiTrungKhoa()
    {
        var moi = bus.LayGiaTriHienHanh();
        moi[TenThamSo.SoSachMuonToiDa] = 6;
        bus.CapNhat(moi);
        moi[TenThamSo.SoSachMuonToiDa] = 7;

        Assert.True(bus.CapNhat(moi));
        Assert.Equal(7, bus.LayGiaTri(TenThamSo.SoSachMuonToiDa));
    }

    [Fact]
    public void KhongThayDoi_TraVeFalse()
    {
        Assert.False(bus.CapNhat(bus.LayGiaTriHienHanh()));
    }

    [Fact]
    public void ThuThu_KhongDuocDoiQuyDinh()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);
        var moi = bus.LayGiaTriHienHanh();
        moi[TenThamSo.TuoiToiDa] = 60;

        Assert.Throws<NghiepVuException>(() => bus.CapNhat(moi));
    }
}
