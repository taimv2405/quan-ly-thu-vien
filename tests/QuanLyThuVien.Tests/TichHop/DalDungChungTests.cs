using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class DalDungChungTests : KiemThuCsdl
{
    [Fact]
    public void DocGia_Tim_TinhNgayHetHanVaSoSachDangMuon()
    {
        var ngayLap = new DateTime(2026, 11, 11);
        var maDG = DuLieuMau.ThemDocGia(ngayLapThe: ngayLap);
        var ds = DuLieuMau.ThemDauSach("Nhập môn CNPM");
        var cuon = DuLieuMau.NhapCuon(ds, 2);
        DuLieuMau.ChoMuon(maDG, cuon[0], DateTime.Today);

        var dong = new DocGiaDAL().Tim(new TieuChiDocGia { MaDocGia = maDG }).Rows.Cast<DataRow>().Single();

        Assert.Equal(new DateTime(2027, 5, 11), dong.Field<DateTime>("NgayHetHan"));
        Assert.Equal(1, dong.Field<int>("SoSachDangMuon"));
    }

    [Fact]
    public void DocGia_CapNhatTongNo_KhongChoAm()
    {
        var maDG = DuLieuMau.ThemDocGia(tongNo: 5000);
        var dal = new DocGiaDAL();

        var tran = DataProvider.Instance.BatDauGiaoDich();
        var sauCong = dal.CapNhatTongNo(maDG, 3000, tran);
        var vuotNo = dal.CapNhatTongNo(maDG, -9000, tran);
        DataProvider.KetThucGiaoDich(tran, true);

        Assert.Equal(8000, sauCong);
        Assert.Null(vuotNo);
        Assert.Equal(8000, dal.LayTheoMa(maDG)!.TongNo);
    }

    [Fact]
    public void PhieuMuon_DemVaKiemTraDauSach()
    {
        var maDG = DuLieuMau.ThemDocGia();
        var ds = DuLieuMau.ThemDauSach("Giải thuật và lập trình");
        var cuon = DuLieuMau.NhapCuon(ds, 2);
        DuLieuMau.ChoMuon(maDG, cuon[0], DateTime.Today.AddDays(-10));
        var dal = new PhieuMuonDAL();

        Assert.Equal(1, dal.DemSachDangMuon(maDG));
        Assert.True(dal.DangMuonDauSach(maDG, ds));
        Assert.Equal(maDG, dal.TimDocGiaDangMuonCuon(cuon[0]));
        Assert.Null(dal.TimDocGiaDangMuonCuon(cuon[1]));
        Assert.Equal(1, dal.DemSachQuaHan(DateTime.Today));
        Assert.Single(dal.TimSachDangMuon(null, null, DateTime.Today).Rows);
        Assert.Single(dal.LaySachDangMuon(maDG).Rows);
    }

    [Fact]
    public void CuonSach_CapNhatTinhTrang_KhongChoMuonTrung()
    {
        var ds = DuLieuMau.ThemDauSach("Kinh tế học vi mô");
        var cuon = DuLieuMau.NhapCuon(ds, 1)[0];
        var dal = new CuonSachDAL();

        var tran = DataProvider.Instance.BatDauGiaoDich();
        var lan1 = dal.CapNhatTinhTrang(cuon, true, tran);
        var lan2 = dal.CapNhatTinhTrang(cuon, true, tran);
        DataProvider.KetThucGiaoDich(tran, false);

        Assert.True(lan1);
        Assert.False(lan2);
        Assert.False(dal.LayTheoMa(cuon)!.TinhTrang);
    }

    [Fact]
    public void DauSach_TimTrung_TheoTenTacGiaNam()
    {
        var ma = DuLieuMau.ThemDauSach("CNPM", maTacGia: 5, nam: 2023);
        var dal = new DauSachDAL();

        Assert.Equal(ma, dal.TimTrung("CNPM", 5, 2023, 0));
        Assert.Null(dal.TimTrung("CNPM", 5, 2023, ma));
        Assert.Null(dal.TimTrung("CNPM", 6, 2023, 0));
    }

    [Fact]
    public void NhanVien_CoGiaoDich_KhiDaLapPhieu()
    {
        var maNV = DuLieuMau.ThemNhanVien();
        var dal = new NhanVienDAL();
        Assert.False(dal.CoGiaoDich(maNV));

        DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Sách A"), 1, maNV);

        Assert.True(dal.CoGiaoDich(maNV));
    }

    [Fact]
    public void TaiKhoan_DemAdminHoatDong()
    {
        Assert.Equal(1, new TaiKhoanDAL().DemAdminHoatDong());
    }
}
