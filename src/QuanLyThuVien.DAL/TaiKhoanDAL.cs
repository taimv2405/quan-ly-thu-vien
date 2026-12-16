using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class TaiKhoanDAL
{
    private const string CotTaiKhoan = "tk.TenDangNhap, tk.MatKhau, tk.MaNhanVien, tk.MaVaiTro, tk.TrangThai";

    public DataTable LayTatCa()
    {
        const string sql = """
            SELECT tk.TenDangNhap, tk.MaNhanVien, nv.HoTen, tk.MaVaiTro, vt.TenVaiTro, tk.TrangThai,
                   nv.TrangThai AS TrangThaiNhanVien
            FROM TAIKHOAN tk
            JOIN NHANVIEN nv ON nv.MaNhanVien = tk.MaNhanVien
            JOIN VAITRO vt ON vt.MaVaiTro = tk.MaVaiTro
            ORDER BY tk.MaNhanVien
            """;
        return DataProvider.Instance.ExecuteQuery(sql);
    }

    public TaiKhoanDTO? LayTheoTen(string tenDN)
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            $"SELECT {CotTaiKhoan} FROM TAIKHOAN tk WHERE tk.TenDangNhap = @TenDangNhap", new { TenDangNhap = tenDN });
        return bang.Rows.Count == 0 ? null : ChuyenDoi(bang.Rows[0]);
    }

    public TaiKhoanDTO? LayTheoNhanVien(int maNhanVien)
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            $"SELECT {CotTaiKhoan} FROM TAIKHOAN tk WHERE tk.MaNhanVien = @MaNhanVien", new { MaNhanVien = maNhanVien });
        return bang.Rows.Count == 0 ? null : ChuyenDoi(bang.Rows[0]);
    }

    public bool Them(TaiKhoanDTO tk)
    {
        const string sql = """
            INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, MaNhanVien, MaVaiTro, TrangThai)
            VALUES (@TenDangNhap, @MatKhau, @MaNhanVien, @MaVaiTro, @TrangThai)
            """;
        return DataProvider.Instance.ExecuteNonQuery(sql, ThamSo(tk)) > 0;
    }

    public bool CapNhat(TaiKhoanDTO tk, SqlTransaction? tran = null)
    {
        const string sql = """
            UPDATE TAIKHOAN SET MatKhau = @MatKhau, MaVaiTro = @MaVaiTro, TrangThai = @TrangThai
            WHERE TenDangNhap = @TenDangNhap
            """;
        return DataProvider.Instance.ExecuteNonQuery(sql, ThamSo(tk), tran) > 0;
    }

    public int DemAdminHoatDong()
    {
        var sql = $"""
            SELECT COUNT(*) FROM TAIKHOAN tk
            JOIN VAITRO vt ON vt.MaVaiTro = tk.MaVaiTro
            JOIN NHANVIEN nv ON nv.MaNhanVien = tk.MaNhanVien
            WHERE tk.TrangThai = 1 AND nv.TrangThai = 1 AND vt.TenVaiTro = N'{TenVaiTro.Admin}'
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql));
    }

    public bool KhoaTheoNhanVien(int maNhanVien, SqlTransaction? tran = null)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "UPDATE TAIKHOAN SET TrangThai = 0 WHERE MaNhanVien = @MaNhanVien", new { MaNhanVien = maNhanVien }, tran) > 0;
    }

    public bool XoaTheoNhanVien(int maNhanVien, SqlTransaction? tran = null)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "DELETE FROM TAIKHOAN WHERE MaNhanVien = @MaNhanVien", new { MaNhanVien = maNhanVien }, tran) > 0;
    }

    internal static TaiKhoanDTO ChuyenDoi(DataRow dong) => new()
    {
        TenDangNhap = dong.Field<string>("TenDangNhap")!,
        MatKhau = dong.Field<string>("MatKhau")!,
        MaNhanVien = dong.Field<int>("MaNhanVien"),
        MaVaiTro = dong.Field<int>("MaVaiTro"),
        TrangThai = dong.Field<bool>("TrangThai")
    };

    private static object ThamSo(TaiKhoanDTO tk) => new
    {
        tk.TenDangNhap,
        tk.MatKhau,
        tk.MaNhanVien,
        tk.MaVaiTro,
        tk.TrangThai
    };
}
