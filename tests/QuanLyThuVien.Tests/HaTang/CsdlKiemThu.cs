using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.BUS;

namespace QuanLyThuVien.Tests.HaTang;

public static partial class CsdlKiemThu
{
    public const string TenCsdl = "QLThuVien_KiemThu";

    private static readonly string MayChu = Environment.GetEnvironmentVariable("QLTV_TEST_SERVER") ?? @".\SQLEXPRESS";

    public static string ChuoiKetNoi(string csdl = TenCsdl) =>
        $"Server={MayChu};Database={csdl};Integrated Security=True;TrustServerCertificate=True";

    public static void TaoMoi()
    {
        SqlConnection.ClearAllPools();
        using var ketNoi = new SqlConnection(ChuoiKetNoi("master"));
        ketNoi.Open();
        ChayLenh(ketNoi, $"""
            IF DB_ID('{TenCsdl}') IS NOT NULL
            BEGIN
                ALTER DATABASE [{TenCsdl}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
                DROP DATABASE [{TenCsdl}];
            END
            """, null);
        foreach (var tep in new[] { "01_schema.sql", "02_seed.sql" })
        {
            var noiDung = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "database", tep))
                .Replace("QLThuVien", TenCsdl, StringComparison.Ordinal);
            foreach (var khoi in DauGo().Split(noiDung).Where(k => !string.IsNullOrWhiteSpace(k)))
            {
                ChayLenh(ketNoi, khoi, null);
            }
        }

        KetNoiBUS.CauHinh(ChuoiKetNoi());
        PhienLamViec.KetThuc();
    }

    public static void ThucThi(string sql, object? giaTri = null)
    {
        using var ketNoi = new SqlConnection(ChuoiKetNoi());
        ketNoi.Open();
        ChayLenh(ketNoi, sql, giaTri);
    }

    public static object? LayGiaTri(string sql, object? giaTri = null)
    {
        using var ketNoi = new SqlConnection(ChuoiKetNoi());
        ketNoi.Open();
        using var lenh = TaoLenh(ketNoi, sql, giaTri);
        var ketQua = lenh.ExecuteScalar();
        return ketQua is DBNull ? null : ketQua;
    }

    private static void ChayLenh(SqlConnection ketNoi, string sql, object? giaTri)
    {
        using var lenh = TaoLenh(ketNoi, sql, giaTri);
        lenh.ExecuteNonQuery();
    }

    private static SqlCommand TaoLenh(SqlConnection ketNoi, string sql, object? giaTri)
    {
        var lenh = new SqlCommand(sql, ketNoi);
        if (giaTri is not null)
        {
            foreach (var tt in giaTri.GetType().GetProperties())
            {
                lenh.Parameters.AddWithValue("@" + tt.Name, tt.GetValue(giaTri) ?? DBNull.Value);
            }
        }

        return lenh;
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase)]
    private static partial Regex DauGo();
}
