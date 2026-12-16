using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class DauSachDAL
{
    private const string CotHienThi = """
        ds.MaDauSach, ds.TenDauSach, ds.MaTheLoai, tl.TenTheLoai, ds.MaTacGia, tg.TenTacGia, ds.NamXuatBan, ds.NhaXuatBan
        """;

    public DataTable LayDanhSach(string? tuKhoa, int? ma)
    {
        var sql = $"""
            SELECT {CotHienThi},
                   (SELECT COUNT(*) FROM CUONSACH cs WHERE cs.MaDauSach = ds.MaDauSach) AS SoThamChieu
            FROM DAUSACH ds
            JOIN THELOAI tl ON tl.MaTheLoai = ds.MaTheLoai
            JOIN TACGIA tg ON tg.MaTacGia = ds.MaTacGia
            WHERE @TuKhoa IS NULL OR ds.TenDauSach LIKE N'%' + @TuKhoa + N'%' OR ds.MaDauSach = @Ma
            ORDER BY ds.MaDauSach
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuKhoa = TuKhoa.ChuanHoa(tuKhoa), Ma = ma });
    }

    public DataTable Tim(string? tuKhoa)
    {
        var sql = $"""
            SELECT {CotHienThi}
            FROM DAUSACH ds
            JOIN THELOAI tl ON tl.MaTheLoai = ds.MaTheLoai
            JOIN TACGIA tg ON tg.MaTacGia = ds.MaTacGia
            WHERE @TuKhoa IS NULL OR ds.TenDauSach LIKE N'%' + @TuKhoa + N'%' OR tg.TenTacGia LIKE N'%' + @TuKhoa + N'%'
            ORDER BY ds.TenDauSach
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuKhoa = TuKhoa.ChuanHoa(tuKhoa) });
    }

    public DauSachDTO? LayTheoMa(int ma)
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            "SELECT MaDauSach, TenDauSach, MaTheLoai, MaTacGia, NamXuatBan, NhaXuatBan FROM DAUSACH WHERE MaDauSach = @Ma", new { Ma = ma });
        return bang.Rows.Count == 0 ? null : ChuyenDoi(bang.Rows[0]);
    }

    public int Them(DauSachDTO ds, SqlTransaction? tran = null)
    {
        const string sql = """
            INSERT INTO DAUSACH (TenDauSach, MaTheLoai, MaTacGia, NamXuatBan, NhaXuatBan)
            VALUES (@TenDauSach, @MaTheLoai, @MaTacGia, @NamXuatBan, @NhaXuatBan);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, ThamSo(ds), tran));
    }

    public bool CapNhat(DauSachDTO ds)
    {
        const string sql = """
            UPDATE DAUSACH SET TenDauSach = @TenDauSach, MaTheLoai = @MaTheLoai, MaTacGia = @MaTacGia,
                NamXuatBan = @NamXuatBan, NhaXuatBan = @NhaXuatBan
            WHERE MaDauSach = @MaDauSach
            """;
        return DataProvider.Instance.ExecuteNonQuery(sql, ThamSo(ds)) > 0;
    }

    public bool Xoa(int ma)
    {
        return DataProvider.Instance.ExecuteNonQuery("DELETE FROM DAUSACH WHERE MaDauSach = @Ma", new { Ma = ma }) > 0;
    }

    public int DemCuonSach(int ma)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM CUONSACH WHERE MaDauSach = @Ma", new { Ma = ma }));
    }

    public int? TimTrung(string ten, int maTacGia, int namXuatBan, int boQuaMa)
    {
        const string sql = """
            SELECT TOP 1 MaDauSach FROM DAUSACH
            WHERE TenDauSach = @Ten AND MaTacGia = @MaTacGia AND NamXuatBan = @Nam AND MaDauSach <> @BoQuaMa
            """;
        var ketQua = DataProvider.Instance.ExecuteScalar(sql, new { Ten = ten, MaTacGia = maTacGia, Nam = namXuatBan, BoQuaMa = boQuaMa });
        return ketQua is null ? null : Convert.ToInt32(ketQua);
    }

    internal static DauSachDTO ChuyenDoi(DataRow dong) => new()
    {
        MaDauSach = dong.Field<int>("MaDauSach"),
        TenDauSach = dong.Field<string>("TenDauSach")!,
        MaTheLoai = dong.Field<int>("MaTheLoai"),
        MaTacGia = dong.Field<int>("MaTacGia"),
        NamXuatBan = dong.Field<int>("NamXuatBan"),
        NhaXuatBan = dong.Field<string>("NhaXuatBan")!
    };

    private static object ThamSo(DauSachDTO ds) => new
    {
        ds.MaDauSach,
        ds.TenDauSach,
        ds.MaTheLoai,
        ds.MaTacGia,
        ds.NamXuatBan,
        ds.NhaXuatBan
    };
}
