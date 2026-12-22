using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class NhapSachTests : KiemThuCsdl
{
    private readonly NhapSachBUS bus = new();
    private readonly int maNhaCungCap;

    public NhapSachTests()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);
        CsdlKiemThu.ThucThi("INSERT INTO NHACUNGCAP (TenNhaCungCap) VALUES (N'Nhà sách A')");
        maNhaCungCap = Convert.ToInt32(CsdlKiemThu.LayGiaTri("SELECT MAX(MaNhaCungCap) FROM NHACUNGCAP"));
    }

    private PhieuNhapDayDuDTO Phieu(params (int MaDauSach, int SoLuong, long TriGia)[] dong) => new()
    {
        PhieuNhap = new PhieuNhapDTO { NgayNhap = DateTime.Today, MaNhaCungCap = maNhaCungCap },
        ChiTiet = dong.Select(d => new CTPhieuNhapDTO { MaDauSach = d.MaDauSach, SoLuong = d.SoLuong, TriGia = d.TriGia }).ToList()
    };

    [Fact]
    public void NhapSach_DanhMaTungCuonVaGhiNguoiLap()
    {
        var ctdl = DuLieuMau.ThemDauSach("Cấu trúc dữ liệu", nam: DateTime.Today.Year - 5);
        var cnpm = DuLieuMau.ThemDauSach("Nhập môn CNPM", nam: DateTime.Today.Year - 3);

        var maCuon = bus.NhapSach(Phieu((ctdl, 3, 120000), (cnpm, 5, 85000)));

        Assert.Equal(8, maCuon.Count);
        Assert.Equal(8, maCuon.Distinct().Count());
        var phieu = bus.TimPhieuNhap(DateTime.Today, DateTime.Today, maNhaCungCap).Rows.Cast<DataRow>().Single();
        Assert.Equal(8, phieu.Field<int>("TongSoCuon"));
        Assert.Equal(785000L, phieu.Field<long>("TongTriGia"));
        Assert.Equal(PhienLamViec.NhanVien!.HoTen, phieu.Field<string>("NguoiLap"));
        Assert.Equal(8, bus.LayMaCuon(phieu.Field<int>("MaPhieuNhap")).Rows.Count);
        Assert.Equal(0, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM CUONSACH WHERE TinhTrang = 1"));
    }

    [Fact]
    public void NhapThemDauSachDaCo_KhongTaoDauSachMoi()
    {
        var ds = DuLieuMau.ThemDauSach("CNPM");
        bus.NhapSach(Phieu((ds, 2, 50000)));
        bus.NhapSach(Phieu((ds, 3, 50000)));

        Assert.Equal(1, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM DAUSACH"));
        Assert.Equal(5, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM CUONSACH WHERE MaDauSach = " + ds));
    }

    [Fact]
    public void KiemTraPhieu_TungDong()
    {
        var hopLe = DuLieuMau.ThemDauSach("Sách mới", nam: DateTime.Today.Year);
        var qua8Nam = DuLieuMau.ThemDauSach("Lập trình C", nam: DateTime.Today.Year - 9);
        var bien8Nam = DuLieuMau.ThemDauSach("Toán rời rạc", nam: DateTime.Today.Year - 8);

        var loi = bus.KiemTraPhieu(Phieu((hopLe, 1, 0), (qua8Nam, 2, 60000), (bien8Nam, 1, 1000), (hopLe, 1, 1000), (bien8Nam, 0, 1)));

        Assert.Equal(string.Empty, loi[0]);
        Assert.StartsWith("XB quá 8 năm", loi[1]);
        Assert.Equal(string.Empty, loi[2]);
        Assert.Equal("Trùng đầu sách với dòng khác.", loi[3]);
        Assert.Equal("Trùng đầu sách với dòng khác.", loi[4]);
    }

    [Fact]
    public void NhapSach_CoDongSai_KhongLuuGiCa()
    {
        var hopLe = DuLieuMau.ThemDauSach("Sách mới");
        var qua8Nam = DuLieuMau.ThemDauSach("Sách cũ", nam: DateTime.Today.Year - 20);

        var ex = Assert.Throws<NghiepVuException>(() => bus.NhapSach(Phieu((hopLe, 2, 1000), (qua8Nam, 1, 1000))));

        Assert.StartsWith("Dòng 2:", ex.Message);
        Assert.Equal(0, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM PHIEUNHAP"));
        Assert.Equal(0, CsdlKiemThu.LayGiaTri("SELECT COUNT(*) FROM CUONSACH"));
    }

    [Fact]
    public void ThongTinChung_ThieuNhaCungCapHoacPhieuTrong()
    {
        var phieu = Phieu();
        Assert.Equal("Phiếu nhập phải có ít nhất một đầu sách.", bus.KiemTraThongTinChung(phieu));

        phieu.ChiTiet.Add(new CTPhieuNhapDTO { MaDauSach = DuLieuMau.ThemDauSach("X"), SoLuong = 1 });
        phieu.PhieuNhap.MaNhaCungCap = 0;
        Assert.Equal("Vui lòng chọn nhà cung cấp.", bus.KiemTraThongTinChung(phieu));

        phieu.PhieuNhap.MaNhaCungCap = maNhaCungCap;
        phieu.PhieuNhap.NgayNhap = DateTime.Today.AddDays(1);
        Assert.Equal("Ngày nhập không được sau hôm nay.", bus.KiemTraThongTinChung(phieu));
    }

    [Fact]
    public void TaoDauSach_KiemTraQD2VaTrung()
    {
        var ds = new DauSachDTO { TenDauSach = "Mạng máy tính", MaTheLoai = 2, MaTacGia = 7, NamXuatBan = DateTime.Today.Year - 1, NhaXuatBan = "NXB KHKT" };
        var ma = bus.TaoDauSach(ds, DateTime.Today);

        Assert.True(ma > 0);
        Assert.Single(bus.TimDauSach("Tác giả 7").Rows);
        Assert.Throws<NghiepVuException>(() => bus.TaoDauSach(new DauSachDTO { TenDauSach = "Mạng máy tính", MaTheLoai = 2, MaTacGia = 7, NamXuatBan = DateTime.Today.Year - 1, NhaXuatBan = "Khác" }, DateTime.Today));
        Assert.Throws<NghiepVuException>(() => bus.TaoDauSach(new DauSachDTO { TenDauSach = "Sách cổ", MaTheLoai = 1, MaTacGia = 1, NamXuatBan = 2000, NhaXuatBan = "NXB" }, DateTime.Today));
    }

    [Fact]
    public void KhoangCachNamXB_TheoQuyDinhTaiNgayNhap()
    {
        var ds = DuLieuMau.ThemDauSach("Sách 10 năm", nam: DateTime.Today.Year - 10);
        Assert.NotEmpty(bus.KiemTraPhieu(Phieu((ds, 1, 1000)))[0]);

        DuLieuMau.ThemThamSo(TenThamSo.KhoangCachNamXuatBan, 12, DateTime.Today.AddDays(-1));
        CsdlKiemThu.ThucThi("DELETE FROM THAMSO WHERE TenThamSo = 'KhoangCachNamXuatBan' AND NgayQuyDinh = CAST(GETDATE() AS DATE)");

        Assert.Empty(bus.KiemTraPhieu(Phieu((ds, 1, 1000)))[0]);
    }

    [Fact]
    public void TimPhieuNhap_KhoangNgayKhongHopLe()
    {
        Assert.Throws<NghiepVuException>(() => bus.TimPhieuNhap(DateTime.Today, DateTime.Today.AddDays(-1), null));
    }

    [Fact]
    public void QuanLy_KhongDuocNhapSach()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.QuanLy);

        Assert.Throws<NghiepVuException>(() => bus.NhapSach(Phieu((DuLieuMau.ThemDauSach("A"), 1, 1))));
    }
}
