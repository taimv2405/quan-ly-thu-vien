using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.Tests.HaTang;

namespace QuanLyThuVien.Tests.TichHop;

public class DanhMucTests : KiemThuCsdl
{
    private readonly DanhMucBUS bus = new();

    public DanhMucTests()
    {
        new TaiKhoanBUS().DangNhap("admin", "123456");
    }

    [Fact]
    public void TheLoai_ThemTrungTen_BiTuChoi_XoaKhiChuaCoDauSach()
    {
        var ma = bus.Them(LoaiDanhMuc.TheLoai, new TheLoaiDTO { TenTheLoai = " Kỹ thuật " });

        Assert.Throws<NghiepVuException>(() => bus.Them(LoaiDanhMuc.TheLoai, new TheLoaiDTO { TenTheLoai = "Kỹ thuật" }));
        Assert.Equal(4, bus.LayDanhSach(LoaiDanhMuc.TheLoai).Rows.Count);
        Assert.True(bus.Xoa(LoaiDanhMuc.TheLoai, ma));
    }

    [Fact]
    public void TheLoai_CoDauSach_KhongXoaDuoc()
    {
        DuLieuMau.ThemDauSach("CNPM", maTheLoai: 1);

        Assert.Equal("Thể loại đang có 1 đầu sách nên không xóa được.", bus.KiemTraXoa(LoaiDanhMuc.TheLoai, 1));
        Assert.Throws<NghiepVuException>(() => bus.Xoa(LoaiDanhMuc.TheLoai, 1));
    }

    [Fact]
    public void TheLoai_PhaiConItNhatMot()
    {
        bus.Xoa(LoaiDanhMuc.TheLoai, 2);
        bus.Xoa(LoaiDanhMuc.TheLoai, 3);

        Assert.Throws<NghiepVuException>(() => bus.Xoa(LoaiDanhMuc.TheLoai, 1));
    }

    [Fact]
    public void DauSach_KiemTraTrungVaXoaKhiChuaCoCuon()
    {
        var dauSach = new DauSachDTO { TenDauSach = "Nhập môn CNPM", MaTheLoai = 1, MaTacGia = 2, NamXuatBan = 2023, NhaXuatBan = "NXB Giáo dục" };
        var ma = bus.Them(LoaiDanhMuc.DauSach, dauSach);

        dauSach.MaDauSach = 0;
        Assert.StartsWith("Đầu sách đã có", bus.KiemTra(LoaiDanhMuc.DauSach, dauSach));
        DuLieuMau.NhapCuon(ma, 2);
        Assert.Equal("Đầu sách đang có 2 cuốn sách nên không xóa được.", bus.KiemTraXoa(LoaiDanhMuc.DauSach, ma));
    }

    [Fact]
    public void NhaCungCap_KiemTraDinhDangVaThamChieu()
    {
        Assert.Throws<NghiepVuException>(() =>
            bus.Them(LoaiDanhMuc.NhaCungCap, new NhaCungCapDTO { TenNhaCungCap = "Nhà sách A", Email = "sai" }));

        var ma = bus.Them(LoaiDanhMuc.NhaCungCap, new NhaCungCapDTO { TenNhaCungCap = "Nhà sách A", DienThoai = "028 3822 1234" });
        Assert.True(bus.CapNhat(LoaiDanhMuc.NhaCungCap, new NhaCungCapDTO { MaNhaCungCap = ma, TenNhaCungCap = "Nhà sách A", DiaChi = "Q1" }));
        DuLieuMau.NhapCuon(DuLieuMau.ThemDauSach("Sách B"), 1);
        Assert.Throws<NghiepVuException>(() => bus.Xoa(LoaiDanhMuc.NhaCungCap, ma));
    }

    [Fact]
    public void TacGia_TimTheoTenHoacMa()
    {
        Assert.Single(bus.LayDanhSach(LoaiDanhMuc.TacGia, "Tác giả 100").Rows);
        Assert.Single(bus.LayDanhSach(LoaiDanhMuc.TacGia, "TG005").Rows);
    }

    [Fact]
    public void QuanLy_ChiQuanLyDuocTheLoai()
    {
        DuLieuMau.DangNhapVaiTro(TenVaiTro.QuanLy);

        Assert.True(DanhMucBUS.DuocQuanLy(LoaiDanhMuc.TheLoai));
        Assert.False(DanhMucBUS.DuocQuanLy(LoaiDanhMuc.DauSach));
        bus.Them(LoaiDanhMuc.TheLoai, new TheLoaiDTO { TenTheLoai = "D" });
        Assert.Throws<NghiepVuException>(() => bus.Them(LoaiDanhMuc.TacGia, new TacGiaDTO { TenTacGia = "X" }));
    }
}
