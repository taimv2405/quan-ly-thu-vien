using System.Data;
using ClosedXML.Excel;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class BaoCaoTests : KiemThuCsdl
{
    private readonly BaoCaoBUS bus = new();

    public BaoCaoTests()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.QuanLy);
    }

    [Fact]
    public void BM71_MoiTheLoaiMotDong_TiLeVaLuuBaoCao()
    {
        var dg = DuLieuMau.ThemDocGia();
        var dau = DateTime.Today.AddDays(1 - DateTime.Today.Day);
        var a1 = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A1", maTheLoai: 1), 2);
        var b1 = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("B1", maTheLoai: 2), 1)[0];
        DuLieuMau.ChoMuon(dg, a1[0], dau);
        DuLieuMau.ChoMuon(dg, a1[1], dau);
        DuLieuMau.ChoMuon(dg, b1, dau);

        var kq = bus.LapBCTheLoai(DateTime.Today.Month, DateTime.Today.Year);

        var dong = kq.Bang.Rows.Cast<DataRow>().ToList();
        Assert.Equal(3, dong.Count);
        Assert.Equal((2, 66.67m), (dong[0].Field<int>("Số lượt mượn"), dong[0].Field<decimal>("Tỉ lệ (%)")));
        Assert.Equal((1, 33.33m), (dong[1].Field<int>("Số lượt mượn"), dong[1].Field<decimal>("Tỉ lệ (%)")));
        Assert.Equal((0, 0m), (dong[2].Field<int>("Số lượt mượn"), dong[2].Field<decimal>("Tỉ lệ (%)")));
        Assert.Equal("Tổng số lượt mượn: 3", kq.TongKet);

        bus.LapBCTheLoai(DateTime.Today.Month, DateTime.Today.Year);
        Assert.Equal(1, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM BCMUONTHEOTHELOAI"));
        Assert.Equal(3, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM CT_BCMUONTHEOTHELOAI"));
    }

    [Fact]
    public void BM71_ThangKhongCoLuot_TiLe0()
    {
        var kq = bus.LapBCTheLoai(1, 2020);

        Assert.All(kq.Bang.Rows.Cast<DataRow>(), d => Assert.Equal(0m, d.Field<decimal>("Tỉ lệ (%)")));
    }

    [Fact]
    public void BM71_ThangTuongLai_BiTuChoi()
    {
        var sau = DateTime.Today.AddMonths(1);

        Assert.Throws<NghiepVuException>(() => bus.LapBCTheLoai(sau.Month, sau.Year));
    }

    [Fact]
    public void BM72_ChiLuotChuaTraTaiNgayVaQuaHan()
    {
        var dg = DuLieuMau.ThemDocGia();
        var cuon = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A"), 1)[0];
        var cuon2 = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("B"), 1)[0];
        DuLieuMau.ChoMuon(dg, cuon, DateTime.Today.AddDays(-10));
        DuLieuMau.ChoMuon(dg, cuon2, DateTime.Today.AddDays(-2));

        var kq = bus.LapBCTraTre(DateTime.Today);

        var dong = kq.Bang.Rows.Cast<DataRow>().Single();
        Assert.Equal(6, dong.Field<int>("Số ngày trả trễ"));
        Assert.Empty(bus.LapBCTraTre(DateTime.Today.AddDays(-7)).Bang.Rows);
        Assert.Throws<NghiepVuException>(() => bus.LapBCTraTre(DateTime.Today.AddDays(1)));
    }

    [Fact]
    public void BM72_CuonTraSauNgayThongKe_VanTinhLaTreTaiNgayDo()
    {
        var dg = DuLieuMau.ThemDocGia();
        var cuon = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A"), 1)[0];
        var luot = DuLieuMau.ChoMuon(dg, cuon, DateTime.Today.AddDays(-10));
        CsdlKiemThu.ThucThi(
            """
            INSERT INTO PHIEUTRA (MaDocGia, NgayTra, TienPhatKyNay, TongNo, MaNhanVien) VALUES (@DG, CAST(GETDATE() AS DATE), 6000, 6000, 1);
            INSERT INTO CT_PHIEUTRA (MaCTPhieuMuon, MaPhieuTra, SoNgayMuon, TienPhat) VALUES (@Luot, (SELECT MAX(MaPhieuTra) FROM PHIEUTRA), 10, 6000);
            """, new { DG = dg, Luot = luot });

        Assert.Equal(2, bus.LapBCTraTre(DateTime.Today.AddDays(-4)).Bang.Rows.Cast<DataRow>().Single().Field<int>("Số ngày trả trễ"));
        Assert.Empty(bus.LapBCTraTre(DateTime.Today).Bang.Rows);
    }

    [Fact]
    public void XuatExcel_TaoTepDungNoiDung()
    {
        var kq = bus.LapBCTheLoai(DateTime.Today.Month, DateTime.Today.Year);
        var tep = Path.Combine(Path.GetTempPath(), $"bc-{Guid.NewGuid():N}.xlsx");
        try
        {
            bus.XuatExcel(kq, tep);

            using var so = new XLWorkbook(tep);
            var trang = so.Worksheet(1);
            Assert.Equal("BÁO CÁO THỐNG KÊ TÌNH HÌNH MƯỢN SÁCH THEO THỂ LOẠI", trang.Cell(1, 1).GetString());
            Assert.Equal("Tên thể loại", trang.Cell(4, 2).GetString());
            Assert.Equal("A", trang.Cell(5, 2).GetString());
        }
        finally
        {
            File.Delete(tep);
        }
    }

    [Fact]
    public void ThuThu_KhongDuocLapBaoCao()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);

        Assert.Throws<NghiepVuException>(() => bus.LapBCTraTre(DateTime.Today));
    }
}
