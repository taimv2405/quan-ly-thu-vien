using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class MuonSachTests : KiemThuCsdl
{
    private readonly MuonSachBUS bus = new();
    private readonly int maDG;

    public MuonSachTests()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);
        maDG = DuLieuMau.ThemDocGia();
    }

    private PhieuMuonDayDuDTO Phieu(params int[] cuon) => new()
    {
        PhieuMuon = new PhieuMuonDTO { MaDocGia = maDG, NgayMuon = DateTime.Today },
        MaCuonSach = [.. cuon]
    };

    [Fact]
    public void DocGiaMoi_DuocMuon5Cuon()
    {
        var kq = bus.KiemTraDieuKien(maDG);

        Assert.True(kq.DuocMuon);
        Assert.Equal(5, kq.SoConDuocMuon);
        Assert.Equal("Được mượn thêm 5 cuốn", kq.KetLuan);
    }

    [Fact]
    public void ChoMuon_HanTraTheoQD4_CapNhatTinhTrang()
    {
        var a = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("CTDL"), 1)[0];
        var b = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Mạng máy tính"), 1)[0];

        var maPhieu = bus.ChoMuon(Phieu(a, b));

        Assert.True(maPhieu > 0);
        Assert.Equal(DateTime.Today.AddDays(4), Convert.ToDateTime(CsdlKiemThu.LayGiaTri("SELECT HanTra FROM PHIEUMUON WHERE MaPhieuMuon = " + maPhieu)));
        Assert.Equal(2, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM CUONSACH WHERE TinhTrang = 1"));
        Assert.Equal(3, bus.KiemTraDieuKien(maDG).SoConDuocMuon);
        Assert.Equal(2, bus.TimSachDangMuon(maDG, null, false).Rows.Count);
    }

    [Fact]
    public void KiemTraCuon_TungQuyTac()
    {
        var ds = DuLieuMau.ThemDauSach("CTDL");
        var cuon = DuLieuMau.NhapCuon(ds, 3);
        var khac = DuLieuMau.ThemDocGia("Trần Thị Bích");
        DuLieuMau.ChoMuon(khac, cuon[0], DateTime.Today);
        var dk = bus.KiemTraDieuKien(maDG);

        Assert.Equal("Không có cuốn sách này", bus.KiemTraCuon(99999, dk, []));
        Assert.Equal("Đang có người mượn", bus.KiemTraCuon(cuon[0], dk, []));
        Assert.Equal(string.Empty, bus.KiemTraCuon(cuon[1], dk, []));
        Assert.Equal("Cùng tên sách với một dòng trong phiếu", bus.KiemTraCuon(cuon[2], dk, [cuon[1]]));
        Assert.Equal("Cuốn đã có trong phiếu", bus.KiemTraCuon(cuon[1], dk, [cuon[1]]));
    }

    [Fact]
    public void KhongMuon2CuonCungDauSach_KeCaDaMuonTruoc()
    {
        var cuon = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("CTDL"), 2);
        DuLieuMau.ChoMuon(maDG, cuon[0], DateTime.Today);

        Assert.Equal("Độc giả đang mượn cuốn khác cùng tên sách", bus.KiemTraCuon(cuon[1], bus.KiemTraDieuKien(maDG), []));
        Assert.Throws<NghiepVuException>(() => bus.ChoMuon(Phieu(cuon[1])));
    }

    [Fact]
    public void ToiDa5Cuon()
    {
        var cuon = Enumerable.Range(1, 6).Select(i => DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Sách " + i), 1)[0]).ToArray();

        Assert.Throws<NghiepVuException>(() => bus.ChoMuon(Phieu(cuon)));
        bus.ChoMuon(Phieu(cuon[..5]));

        var dk = bus.KiemTraDieuKien(maDG);
        Assert.False(dk.DuocMuon);
        Assert.Contains("đã mượn đủ 5 cuốn", dk.KetLuan);
    }

    [Fact]
    public void CoSachQuaHan_KhongDuocMuon()
    {
        var cuon = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("CTDL"), 1)[0];
        DuLieuMau.ChoMuon(maDG, cuon, DateTime.Today.AddDays(-10));

        var dk = bus.KiemTraDieuKien(maDG);

        Assert.False(dk.DuocMuon);
        Assert.Single(dk.SachQuaHan);
        Assert.Single(bus.TimSachDangMuon(null, null, true).Rows);
    }

    [Fact]
    public void TheHetHanHoacDaHuy_KhongDuocMuon()
    {
        var hetHan = DuLieuMau.ThemDocGia("Phan Thanh Tú", ngayLapThe: DateTime.Today.AddMonths(-7));
        Assert.False(bus.KiemTraDieuKien(hetHan).TheConHan);

        CsdlKiemThu.ThucThi("UPDATE DOCGIA SET TrangThai = 0 WHERE MaDocGia = @Ma", new { Ma = maDG });
        var dk = bus.KiemTraDieuKien(maDG);
        Assert.Equal("thẻ đã bị hủy", dk.MoTaThe);
        Assert.Throws<NghiepVuException>(() => bus.ChoMuon(Phieu(DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A"), 1)[0])));
    }

    [Fact]
    public void CuonVuaBiMuonOQuayKhac_RollbackToanBo()
    {
        var a = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A"), 1)[0];
        var b = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("B"), 1)[0];
        CsdlKiemThu.ThucThi("UPDATE CUONSACH SET TinhTrang = 1 WHERE MaCuonSach = @Ma", new { Ma = b });

        Assert.Throws<NghiepVuException>(() => bus.ChoMuon(Phieu(a, b)));
        Assert.Equal(0, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM PHIEUMUON"));
        Assert.Equal(false, CsdlKiemThu.LayGiaTri("SELECT TinhTrang FROM CUONSACH WHERE MaCuonSach = " + a));
    }

    [Fact]
    public void HanTra_TheoSoNgayMuonTaiNgayMuon()
    {
        DuLieuMau.ThemThamSo(TenThamSo.SoNgayMuonToiDa, 7, DateTime.Today.AddDays(1));

        Assert.Equal(DateTime.Today.AddDays(4), bus.TinhHanTra(DateTime.Today));
        Assert.Equal(DateTime.Today.AddDays(8), bus.TinhHanTra(DateTime.Today.AddDays(1)));
    }
}
