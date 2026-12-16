using System.Security.Cryptography;
using System.Text;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class TaiKhoanBUS
{
    private readonly TaiKhoanDAL taiKhoanDAL = new();
    private readonly NhanVienDAL nhanVienDAL = new();
    private readonly VaiTroDAL vaiTroDAL = new();

    public TaiKhoanDTO? DangNhap(string tenDN, string matKhau)
    {
        if (string.IsNullOrWhiteSpace(tenDN) || string.IsNullOrEmpty(matKhau))
        {
            throw new NghiepVuException("Vui lòng nhập đủ tên đăng nhập và mật khẩu.");
        }

        var taiKhoan = taiKhoanDAL.LayTheoTen(tenDN.Trim());
        if (taiKhoan is null || !string.Equals(taiKhoan.MatKhau.Trim(), BamMatKhau(matKhau), StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        var nhanVien = nhanVienDAL.LayTheoMa(taiKhoan.MaNhanVien);
        if (!taiKhoan.TrangThai || nhanVien is null || !nhanVien.TrangThai)
        {
            throw new NghiepVuException("Tài khoản không được phép đăng nhập. Vui lòng liên hệ Admin.");
        }

        var vaiTro = vaiTroDAL.LayTheoMa(taiKhoan.MaVaiTro)
            ?? throw new NghiepVuException("Tài khoản chưa được gán vai trò hợp lệ.");
        PhienLamViec.Mo(taiKhoan, nhanVien, vaiTro);
        return taiKhoan;
    }

    public static string BamMatKhau(string matKhau)
    {
        var bam = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
        return Convert.ToHexStringLower(bam);
    }
}
