using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public partial class TaiKhoanBUS
{
    public const int DoDaiMatKhauToiThieu = 6;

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

    public DataTable LayTatCa()
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        return taiKhoanDAL.LayTatCa();
    }

    public List<NhanVienDTO> LayNhanVienChuaCoTaiKhoan()
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        return nhanVienDAL.LayDangLamChuaCoTaiKhoan();
    }

    public List<VaiTroDTO> LayVaiTro()
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        return vaiTroDAL.LayTatCa();
    }

    public string KiemTra(TaiKhoanDTO tk, string matKhau, string nhapLai)
    {
        if (string.IsNullOrWhiteSpace(tk.TenDangNhap))
        {
            return "Tên đăng nhập không được để trống.";
        }

        if (!TenDangNhapRegex().IsMatch(tk.TenDangNhap.Trim()))
        {
            return "Tên đăng nhập tối đa 30 ký tự, chỉ gồm chữ không dấu, số và các dấu . _ -";
        }

        if (taiKhoanDAL.LayTheoTen(tk.TenDangNhap.Trim()) is not null)
        {
            return "Tên đăng nhập đã tồn tại.";
        }

        var loiMatKhau = KiemTraMatKhau(matKhau, nhapLai);
        if (loiMatKhau.Length > 0)
        {
            return loiMatKhau;
        }

        var nhanVien = nhanVienDAL.LayTheoMa(tk.MaNhanVien);
        if (nhanVien is null || !nhanVien.TrangThai)
        {
            return "Vui lòng chọn nhân viên đang làm việc.";
        }

        if (taiKhoanDAL.LayTheoNhanVien(tk.MaNhanVien) is not null)
        {
            return "Nhân viên này đã có tài khoản.";
        }

        return vaiTroDAL.LayTheoMa(tk.MaVaiTro) is null ? "Vui lòng chọn vai trò." : string.Empty;
    }

    public bool TaoTaiKhoan(TaiKhoanDTO tk, string matKhau, string nhapLai)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        tk.TenDangNhap = tk.TenDangNhap.Trim();
        var loi = KiemTra(tk, matKhau, nhapLai);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        tk.MatKhau = BamMatKhau(matKhau);
        tk.TrangThai = true;
        return taiKhoanDAL.Them(tk);
    }

    public bool DoiVaiTro(string tenDN, int maVaiTro)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        var tk = LayTaiKhoan(tenDN);
        var vaiTroMoi = vaiTroDAL.LayTheoMa(maVaiTro) ?? throw new NghiepVuException("Vui lòng chọn vai trò.");
        if (tk.MaVaiTro == maVaiTro)
        {
            return true;
        }

        if (vaiTroMoi.TenVaiTro != TenVaiTro.Admin && LaAdminHoatDongCuoiCung(tk))
        {
            throw new NghiepVuException("Không thể đổi vai trò của Admin hoạt động cuối cùng; hệ thống phải còn ít nhất một Admin.");
        }

        tk.MaVaiTro = maVaiTro;
        return taiKhoanDAL.CapNhat(tk);
    }

    public string KiemTraDoiTrangThai(string tenDN)
    {
        var tk = LayTaiKhoan(tenDN);
        if (tk.TrangThai)
        {
            if (string.Equals(tk.TenDangNhap, PhienLamViec.TaiKhoan?.TenDangNhap, StringComparison.OrdinalIgnoreCase))
            {
                return "Không thể khóa tài khoản đang đăng nhập.";
            }

            return LaAdminHoatDongCuoiCung(tk)
                ? "Không thể khóa Admin hoạt động cuối cùng; hệ thống phải còn ít nhất một Admin."
                : string.Empty;
        }

        var nhanVien = nhanVienDAL.LayTheoMa(tk.MaNhanVien);
        return nhanVien is { TrangThai: true } ? string.Empty : "Nhân viên sở hữu tài khoản đã nghỉ việc nên không mở khóa được.";
    }

    public bool DoiTrangThai(string tenDN)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        var loi = KiemTraDoiTrangThai(tenDN);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        var tk = LayTaiKhoan(tenDN);
        tk.TrangThai = !tk.TrangThai;
        return taiKhoanDAL.CapNhat(tk);
    }

    public bool DatLaiMatKhau(string tenDN, string matKhau, string nhapLai)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        var tk = LayTaiKhoan(tenDN);
        var loi = KiemTraMatKhau(matKhau, nhapLai);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        tk.MatKhau = BamMatKhau(matKhau);
        return taiKhoanDAL.CapNhat(tk);
    }

    private static string KiemTraMatKhau(string matKhau, string nhapLai)
    {
        if (string.IsNullOrEmpty(matKhau) || matKhau.Length < DoDaiMatKhauToiThieu)
        {
            return $"Mật khẩu phải có ít nhất {DoDaiMatKhauToiThieu} ký tự.";
        }

        return matKhau == nhapLai ? string.Empty : "Hai lần nhập mật khẩu không khớp.";
    }

    private TaiKhoanDTO LayTaiKhoan(string tenDN)
    {
        return taiKhoanDAL.LayTheoTen(tenDN) ?? throw new NghiepVuException("Tài khoản không còn tồn tại.");
    }

    private bool LaAdminHoatDongCuoiCung(TaiKhoanDTO tk)
    {
        if (!tk.TrangThai || vaiTroDAL.LayTheoMa(tk.MaVaiTro)?.TenVaiTro != TenVaiTro.Admin)
        {
            return false;
        }

        return nhanVienDAL.LayTheoMa(tk.MaNhanVien)?.TrangThai == true && taiKhoanDAL.DemAdminHoatDong() <= 1;
    }

    [GeneratedRegex(@"^[A-Za-z0-9._-]{1,30}$")]
    private static partial Regex TenDangNhapRegex();
}
