using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class PhanQuyenTests : KiemThuCsdl
{
    [Fact]
    public void ChuaDangNhap_BiTuChoi()
    {
        Assert.Throws<NghiepVuException>(() => PhanQuyen.YeuCau(TenVaiTro.Admin));
    }

    [Fact]
    public void DungVaiTro_DuocPhep_SaiVaiTro_BiTuChoi()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.ThuThu);

        PhanQuyen.YeuCau(TenVaiTro.ThuThu, TenVaiTro.QuanLy);
        Assert.Throws<NghiepVuException>(() => PhanQuyen.YeuCau(TenVaiTro.Admin));
    }
}
