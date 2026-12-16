using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class TraCuuSachTests : KiemThuCsdl
{
    private readonly SachBUS sachBUS = new();

    [Fact]
    public void TraCuu_TheoNhieuTieuChi()
    {
        var ctdl = DuLieuMau.ThemDauSach("Cấu trúc dữ liệu và giải thuật", maTheLoai: 1, maTacGia: 2);
        var mmt = DuLieuMau.ThemDauSach("Mạng máy tính", maTheLoai: 2, maTacGia: 3);
        var cuonCtdl = DuLieuMau.NhapCuon(ctdl, 3);
        DuLieuMau.NhapCuon(mmt, 1);
        var docGia = DuLieuMau.ThemDocGia();
        DuLieuMau.ChoMuon(docGia, cuonCtdl[0], DateTime.Today);

        Assert.Equal(4, sachBUS.TimSach(new TieuChiTraCuuSach()).Rows.Count);
        Assert.Equal(3, sachBUS.TimSach(new TieuChiTraCuuSach { TenSach = "giải thuật" }).Rows.Count);
        Assert.Single(sachBUS.TimSach(new TieuChiTraCuuSach { MaTheLoai = 2 }).Rows);
        Assert.Single(sachBUS.TimSach(new TieuChiTraCuuSach { MaCuonSach = cuonCtdl[1] }).Rows);

        var dangMuon = sachBUS.TimSach(new TieuChiTraCuuSach { TinhTrang = true });
        Assert.Equal(cuonCtdl[0], dangMuon.Rows.Cast<DataRow>().Single().Field<int>("MaCuonSach"));
        Assert.Equal(2, sachBUS.DemCuonConChoMuon(ctdl));
        Assert.Empty(sachBUS.TimSach(new TieuChiTraCuuSach { TenSach = "không có" }).Rows);
    }

    [Fact]
    public void DanhMucChoTieuChi_CoDuLieuKhoiTao()
    {
        Assert.Equal(3, sachBUS.LayTheLoai().Count);
        Assert.Equal(100, sachBUS.LayTacGia().Count);
    }
}
