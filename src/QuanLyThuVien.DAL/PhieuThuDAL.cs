using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class PhieuThuDAL
{
    public int Them(PhieuThuDTO phieu, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO PHIEUTHU (MaDocGia, NgayThu, TongNo, SoTienThu, ConLai, MaNhanVien)
            VALUES (@MaDocGia, @NgayThu, @TongNo, @SoTienThu, @ConLai, @MaNhanVien);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql,
            new { phieu.MaDocGia, phieu.NgayThu, phieu.TongNo, phieu.SoTienThu, phieu.ConLai, phieu.MaNhanVien }, tran));
    }

    public DataTable LayTheoDocGia(int maDocGia)
    {
        const string sql = """
            SELECT MaPhieuThu, NgayThu, TongNo, SoTienThu, ConLai FROM PHIEUTHU
            WHERE MaDocGia = @MaDocGia
            ORDER BY NgayThu, MaPhieuThu
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { MaDocGia = maDocGia });
    }
}
