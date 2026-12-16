using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class DocGiaTests : KiemThuCsdl
{
    private readonly DocGiaBUS bus = new();

    public DocGiaTests()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);
    }

    private static DocGiaDTO Mau(DateTime? ngaySinh = null, DateTime? ngayLapThe = null) => new()
    {
        HoTen = " Nguyễn Minh Khang ",
        MaLoaiDocGia = 1,
        NgaySinh = ngaySinh ?? DateTime.Today.AddYears(-28),
        DiaChi = "98 Yên Đỗ, Bình Thạnh",
        Email = "khang.nm@example.com",
        NgayLapThe = ngayLapThe ?? DateTime.Today
    };

    [Fact]
    public void LapThe_HopLe_TongNo0_ConHieuLuc()
    {
        var ma = bus.LapThe(Mau());

        var dg = bus.LayTheoMa(ma)!;
        Assert.Equal("Nguyễn Minh Khang", dg.HoTen);
        Assert.Equal(0, dg.TongNo);
        Assert.True(dg.TrangThai);
        Assert.Equal(DateTime.Today.AddMonths(6), bus.TinhNgayHetHan(dg.NgayLapThe));
    }

    [Theory]
    [InlineData(17)]
    [InlineData(56)]
    public void LapThe_TuoiNgoaiQD1_BiTuChoi(int tuoi)
    {
        var loi = bus.KiemTra(Mau(ngaySinh: DateTime.Today.AddYears(-tuoi).AddDays(tuoi > 50 ? -1 : 1)));

        Assert.StartsWith("Độc giả không đủ điều kiện", loi);
        Assert.Throws<NghiepVuException>(() => bus.LapThe(Mau(ngaySinh: DateTime.Today.AddYears(-tuoi).AddDays(tuoi > 50 ? -1 : 1))));
    }

    [Theory]
    [InlineData(18)]
    [InlineData(55)]
    public void LapThe_BienQD1_DuocChapNhan(int tuoi)
    {
        Assert.Equal(string.Empty, bus.KiemTra(Mau(ngaySinh: DateTime.Today.AddYears(-tuoi))));
    }

    [Fact]
    public void LapThe_ThieuEmailHoacNgayTuongLai_BiTuChoi()
    {
        var thieuEmail = Mau();
        thieuEmail.Email = " ";
        Assert.Throws<NghiepVuException>(() => bus.LapThe(thieuEmail));
        Assert.Throws<NghiepVuException>(() => bus.LapThe(Mau(ngayLapThe: DateTime.Today.AddDays(1))));
    }

    [Fact]
    public void NgayHetHan_TheoThoiHanTaiNgayLapThe()
    {
        DuLieuMau.ThemThamSo(TenThamSo.ThoiHanThe, 12, DateTime.Today.AddDays(1));
        DuLieuMau.ThemThamSo(TenThamSo.ThoiHanThe, 3, DateTime.Today.AddDays(-30));

        Assert.Equal(DateTime.Today.AddDays(-30).AddMonths(3), bus.TinhNgayHetHan(DateTime.Today.AddDays(-30)));
        Assert.Equal(DateTime.Today.AddMonths(6), bus.TinhNgayHetHan(DateTime.Today));
    }

    [Fact]
    public void CapNhat_KiemTraLaiQD1()
    {
        var ma = bus.LapThe(Mau());
        var dg = bus.LayTheoMa(ma)!;
        dg.NgaySinh = DateTime.Today.AddYears(-10);

        Assert.Throws<NghiepVuException>(() => bus.CapNhat(dg));

        dg.NgaySinh = DateTime.Today.AddYears(-30);
        dg.DiaChi = "12 Lê Lợi";
        Assert.True(bus.CapNhat(dg));
        Assert.Equal("12 Lê Lợi", bus.LayTheoMa(ma)!.DiaChi);
    }

    [Fact]
    public void HuyThe_ChuaGiaoDich_XoaHan()
    {
        var ma = bus.LapThe(Mau());

        Assert.True(bus.HuyThe(ma));
        Assert.Null(bus.LayTheoMa(ma));
    }

    [Fact]
    public void HuyThe_ConMuonHoacConNo_BiTuChoi_DaTraHet_ChuyenDaHuy()
    {
        var ma = bus.LapThe(Mau());
        var cuon = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("CNPM"), 1)[0];
        var luot = DuLieuMau.ChoMuon(ma, cuon, DateTime.Today);

        Assert.Contains("1 cuốn chưa trả", bus.KiemTraHuyThe(ma));
        CsdlKiemThu.ThucThi(
            """
            INSERT INTO PHIEUTRA (MaDocGia, NgayTra, TienPhatKyNay, TongNo, MaNhanVien) VALUES (@DG, CAST(GETDATE() AS DATE), 0, 2000, 1);
            INSERT INTO CT_PHIEUTRA (MaCTPhieuMuon, MaPhieuTra, SoNgayMuon, TienPhat) VALUES (@Luot, (SELECT MAX(MaPhieuTra) FROM PHIEUTRA), 0, 0);
            UPDATE DOCGIA SET TongNo = 2000 WHERE MaDocGia = @DG;
            """, new { DG = ma, Luot = luot });
        Assert.Contains("nợ 2.000", bus.KiemTraHuyThe(ma).Replace(',', '.'));

        CsdlKiemThu.ThucThi("UPDATE DOCGIA SET TongNo = 0 WHERE MaDocGia = @DG", new { DG = ma });
        Assert.True(bus.HuyThe(ma));
        Assert.False(bus.LayTheoMa(ma)!.TrangThai);
        Assert.Throws<NghiepVuException>(() => bus.CapNhat(bus.LayTheoMa(ma)!));
    }

    [Fact]
    public void Tim_TheoTinhTrangThe()
    {
        var conHan = bus.LapThe(Mau());
        var hetHan = bus.LapThe(Mau(ngayLapThe: DateTime.Today.AddMonths(-7)));
        var daHuy = DuLieuMau.ThemDocGia("Trần Thị Bích");
        CsdlKiemThu.ThucThi("UPDATE DOCGIA SET TrangThai = 0 WHERE MaDocGia = @Ma", new { Ma = daHuy });

        int MaDau(TinhTrangThe tt) => bus.Tim(new TieuChiDocGia { TinhTrang = tt }).Rows.Cast<DataRow>().Single().Field<int>("MaDocGia");

        Assert.Equal(conHan, MaDau(TinhTrangThe.ConHan));
        Assert.Equal(hetHan, MaDau(TinhTrangThe.HetHan));
        Assert.Equal(daHuy, MaDau(TinhTrangThe.DaHuy));
        Assert.Equal(3, bus.Tim(new TieuChiDocGia()).Rows.Count);
        Assert.Single(bus.Tim(new TieuChiDocGia { HoTen = "bích" }).Rows);
    }

    [Fact]
    public void XacDinhTinhTrang_GomCaNgayHetHan()
    {
        var lap = new DateTime(2026, 11, 11);
        var het = new DateTime(2027, 5, 11);

        Assert.Equal(TinhTrangThe.ConHan, DocGiaBUS.XacDinhTinhTrang(true, lap, het, het));
        Assert.Equal(TinhTrangThe.HetHan, DocGiaBUS.XacDinhTinhTrang(true, lap, het, het.AddDays(1)));
        Assert.Equal(TinhTrangThe.DaHuy, DocGiaBUS.XacDinhTinhTrang(false, lap, het, lap));
    }

    [Fact]
    public void Admin_KhongDuocLapThe()
    {
        new TaiKhoanBUS().DangNhap("admin", "123456");

        Assert.Throws<NghiepVuException>(() => bus.LapThe(Mau()));
    }
}
