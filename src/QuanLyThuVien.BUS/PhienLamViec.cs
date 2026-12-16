using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public static class PhienLamViec
{
    public static TaiKhoanDTO? TaiKhoan { get; private set; }
    public static NhanVienDTO? NhanVien { get; private set; }
    public static VaiTroDTO? VaiTro { get; private set; }
    public static DateTime ThoiDiemDangNhap { get; private set; }

    public static bool DaDangNhap => TaiKhoan is not null;

    public static int MaNhanVien => NhanVien?.MaNhanVien ?? throw new NghiepVuException("Chưa đăng nhập.");

    public static bool LaVaiTro(params string[] tenVaiTro) =>
        VaiTro is not null && tenVaiTro.Contains(VaiTro.TenVaiTro);

    internal static void Mo(TaiKhoanDTO taiKhoan, NhanVienDTO nhanVien, VaiTroDTO vaiTro)
    {
        TaiKhoan = taiKhoan;
        NhanVien = nhanVien;
        VaiTro = vaiTro;
        ThoiDiemDangNhap = DateTime.Now;
    }

    public static void KetThuc()
    {
        TaiKhoan = null;
        NhanVien = null;
        VaiTro = null;
    }
}
