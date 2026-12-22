using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class TraSachTests : KiemThuCsdl
{
    private readonly TraSachBUS bus = new();
    private readonly int maDG;

    public TraSachTests()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);
        maDG = DuLieuMau.ThemDocGia(tongNo: 3000);
    }

    [Fact]
    public void TinhTienPhat_QD5()
    {
        var luot = new List<LuotTraDTO>
        {
            new() { NgayMuon = new DateTime(2026, 11, 2), HanTra = new DateTime(2026, 11, 6) },
            new() { NgayMuon = new DateTime(2026, 11, 9), HanTra = new DateTime(2026, 11, 13) }
        };

        TraSachBUS.TinhTienPhat(luot, new DateTime(2026, 11, 11));

        Assert.Equal((9, 5, 5000L), (luot[0].SoNgayMuon, luot[0].SoNgayTre, luot[0].TienPhat));
        Assert.Equal((2, 0, 0L), (luot[1].SoNgayMuon, luot[1].SoNgayTre, luot[1].TienPhat));
    }

    [Fact]
    public void NhanTra_CongNoVaTraSachVeKho()
    {
        var a = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Giải thuật"), 1)[0];
        var b = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Mạng máy tính"), 1)[0];
        DuLieuMau.ChoMuon(maDG, a, DateTime.Today.AddDays(-9));
        DuLieuMau.ChoMuon(maDG, b, DateTime.Today.AddDays(-1));
        var dangMuon = bus.LayCuonDangMuon(maDG);

        var phieu = new PhieuTraDayDuDTO { PhieuTra = new PhieuTraDTO { MaDocGia = maDG, NgayTra = DateTime.Today }, LuotTra = dangMuon };
        var ma = bus.NhanTra(phieu);

        Assert.True(ma > 0);
        Assert.Equal(5000, phieu.PhieuTra.TienPhatKyNay);
        Assert.Equal(8000, phieu.PhieuTra.TongNo);
        Assert.Equal(8000, bus.LayDocGia(maDG).TongNo);
        Assert.Empty(bus.LayCuonDangMuon(maDG));
        Assert.Equal(0, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM CUONSACH WHERE TinhTrang = 1"));
        Assert.Throws<NghiepVuException>(() => bus.NhanTra(phieu));
    }

    [Fact]
    public void NhanTra_NgayTraTruocNgayMuon_BiTuChoi()
    {
        var a = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A"), 1)[0];
        DuLieuMau.ChoMuon(maDG, a, DateTime.Today);

        Assert.Throws<NghiepVuException>(() => bus.NhanTra(new PhieuTraDayDuDTO
        {
            PhieuTra = new PhieuTraDTO { MaDocGia = maDG, NgayTra = DateTime.Today.AddDays(-1) },
            LuotTra = bus.LayCuonDangMuon(maDG)
        }));
    }

    [Theory]
    [InlineData(0, 3000, false)]
    [InlineData(3001, 3000, false)]
    [InlineData(3000, 3000, true)]
    [InlineData(1, 0, false)]
    public void KiemTraSoTien_QD6(long soTien, long tongNo, bool hopLe)
    {
        Assert.Equal(hopLe, TraSachBUS.KiemTraSoTien(soTien, tongNo).Length == 0);
    }

    [Fact]
    public void LapPhieuThu_GiamTongNo_VaGhiCongNo()
    {
        var ma = bus.LapPhieuThu(new PhieuThuDTO { MaDocGia = maDG, SoTienThu = 2000 });

        Assert.True(ma > 0);
        Assert.Equal(1000, bus.LayDocGia(maDG).TongNo);
        Assert.Throws<NghiepVuException>(() => bus.LapPhieuThu(new PhieuThuDTO { MaDocGia = maDG, SoTienThu = 1001 }));
        var congNo = bus.LayCongNo(maDG).Rows.Cast<DataRow>().Single();
        Assert.Equal(-2000L, congNo.Field<long>("SoTien"));
        Assert.Equal(1000L, congNo.Field<long>("ConLai"));
        Assert.Single(bus.LayDocGiaDangNo().Rows);
    }

    [Fact]
    public void TimDocGiaTheoCuon()
    {
        var a = DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("A"), 1)[0];
        DuLieuMau.ChoMuon(maDG, a, DateTime.Today);

        Assert.Equal(maDG, bus.TimDocGiaTheoCuon(a));
    }
}
