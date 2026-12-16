using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class NhanVienDAL
{
    private const string CotNhanVien = "nv.MaNhanVien, nv.HoTen, nv.NgaySinh, nv.DiaChi, nv.DienThoai, nv.Email, nv.NgayVaoLam, nv.TrangThai";

    public NhanVienDTO? LayTheoMa(int ma)
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            $"SELECT {CotNhanVien} FROM NHANVIEN nv WHERE nv.MaNhanVien = @Ma", new { Ma = ma });
        return bang.Rows.Count == 0 ? null : ChuyenDoi(bang.Rows[0]);
    }

    public DataTable Tim(string? tuKhoa, int? ma)
    {
        var sql = $"""
            SELECT {CotNhanVien}, tk.TenDangNhap, tk.TrangThai AS TrangThaiTaiKhoan
            FROM NHANVIEN nv
            LEFT JOIN TAIKHOAN tk ON tk.MaNhanVien = nv.MaNhanVien
            WHERE @TuKhoa IS NULL OR nv.HoTen LIKE N'%' + @TuKhoa + N'%' OR nv.MaNhanVien = @Ma
            ORDER BY nv.MaNhanVien
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuKhoa = TuKhoa.ChuanHoa(tuKhoa), Ma = ma });
    }

    public List<NhanVienDTO> LayDangLamChuaCoTaiKhoan()
    {
        var sql = $"""
            SELECT {CotNhanVien} FROM NHANVIEN nv
            WHERE nv.TrangThai = 1 AND NOT EXISTS (SELECT 1 FROM TAIKHOAN tk WHERE tk.MaNhanVien = nv.MaNhanVien)
            ORDER BY nv.MaNhanVien
            """;
        return DataProvider.Instance.ExecuteQuery(sql).AsEnumerable().Select(ChuyenDoi).ToList();
    }

    public int Them(NhanVienDTO nv)
    {
        const string sql = """
            INSERT INTO NHANVIEN (HoTen, NgaySinh, DiaChi, DienThoai, Email, NgayVaoLam, TrangThai)
            VALUES (@HoTen, @NgaySinh, @DiaChi, @DienThoai, @Email, @NgayVaoLam, @TrangThai);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, ThamSo(nv)));
    }

    public bool CapNhat(NhanVienDTO nv)
    {
        const string sql = """
            UPDATE NHANVIEN SET HoTen = @HoTen, NgaySinh = @NgaySinh, DiaChi = @DiaChi, DienThoai = @DienThoai,
                Email = @Email, NgayVaoLam = @NgayVaoLam, TrangThai = @TrangThai
            WHERE MaNhanVien = @MaNhanVien
            """;
        return DataProvider.Instance.ExecuteNonQuery(sql, ThamSo(nv)) > 0;
    }

    public bool Xoa(int ma, SqlTransaction? tran = null)
    {
        return DataProvider.Instance.ExecuteNonQuery("DELETE FROM NHANVIEN WHERE MaNhanVien = @Ma", new { Ma = ma }, tran) > 0;
    }

    public bool DoiTrangThai(int ma, bool trangThai, SqlTransaction? tran = null)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "UPDATE NHANVIEN SET TrangThai = @TrangThai WHERE MaNhanVien = @Ma", new { Ma = ma, TrangThai = trangThai }, tran) > 0;
    }

    public bool CoGiaoDich(int ma)
    {
        const string sql = """
            SELECT CASE WHEN EXISTS (SELECT 1 FROM PHIEUNHAP WHERE MaNhanVien = @Ma)
                          OR EXISTS (SELECT 1 FROM PHIEUMUON WHERE MaNhanVien = @Ma)
                          OR EXISTS (SELECT 1 FROM PHIEUTRA WHERE MaNhanVien = @Ma)
                          OR EXISTS (SELECT 1 FROM PHIEUTHU WHERE MaNhanVien = @Ma)
                        THEN 1 ELSE 0 END
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { Ma = ma })) == 1;
    }

    internal static NhanVienDTO ChuyenDoi(DataRow dong) => new()
    {
        MaNhanVien = dong.Field<int>("MaNhanVien"),
        HoTen = dong.Field<string>("HoTen")!,
        NgaySinh = dong.Field<DateTime?>("NgaySinh"),
        DiaChi = dong.Field<string?>("DiaChi"),
        DienThoai = dong.Field<string?>("DienThoai"),
        Email = dong.Field<string?>("Email"),
        NgayVaoLam = dong.Field<DateTime>("NgayVaoLam"),
        TrangThai = dong.Field<bool>("TrangThai")
    };

    private static object ThamSo(NhanVienDTO nv) => new
    {
        nv.MaNhanVien,
        nv.HoTen,
        nv.NgaySinh,
        nv.DiaChi,
        nv.DienThoai,
        nv.Email,
        nv.NgayVaoLam,
        nv.TrangThai
    };
}
