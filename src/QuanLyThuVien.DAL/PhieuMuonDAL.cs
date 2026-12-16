using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class PhieuMuonDAL
{
    private static readonly string LuotMuonChuaTra = $"""
        SELECT ctpm.MaCTPhieuMuon, ctpm.MaPhieuMuon, ctpm.MaCuonSach, cs.MaDauSach, ds.TenDauSach,
               tl.TenTheLoai, tg.TenTacGia, pm.MaDocGia, dg.HoTen AS HoTenDocGia,
               pm.NgayMuon, pm.HanTra, nv.HoTen AS TenNhanVien
        FROM CT_PHIEUMUON ctpm
        JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
        JOIN DOCGIA dg ON dg.MaDocGia = pm.MaDocGia
        JOIN NHANVIEN nv ON nv.MaNhanVien = pm.MaNhanVien
        JOIN CUONSACH cs ON cs.MaCuonSach = ctpm.MaCuonSach
        JOIN DAUSACH ds ON ds.MaDauSach = cs.MaDauSach
        JOIN THELOAI tl ON tl.MaTheLoai = ds.MaTheLoai
        JOIN TACGIA tg ON tg.MaTacGia = ds.MaTacGia
        WHERE {CauLenhChung.ChuaTra}
        """;

    public int Them(PhieuMuonDTO phieu, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO PHIEUMUON (MaDocGia, NgayMuon, HanTra, MaNhanVien) VALUES (@MaDocGia, @NgayMuon, @HanTra, @MaNhanVien);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { phieu.MaDocGia, phieu.NgayMuon, phieu.HanTra, phieu.MaNhanVien }, tran));
    }

    public int ThemChiTiet(CTPhieuMuonDTO ct, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO CT_PHIEUMUON (MaPhieuMuon, MaCuonSach) VALUES (@MaPhieuMuon, @MaCuonSach);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { ct.MaPhieuMuon, ct.MaCuonSach }, tran));
    }

    public DataTable LaySachDangMuon(int maDocGia, SqlTransaction? tran = null)
    {
        return DataProvider.Instance.ExecuteQuery(
            LuotMuonChuaTra + " AND pm.MaDocGia = @MaDocGia ORDER BY pm.NgayMuon, ctpm.MaCTPhieuMuon", new { MaDocGia = maDocGia }, tran);
    }

    public DataTable TimSachDangMuon(int? maDocGia, int? maCuonSach, DateTime? quaHanTaiNgay)
    {
        const string dieuKien = """
             AND (@MaDocGia IS NULL OR pm.MaDocGia = @MaDocGia)
             AND (@MaCuonSach IS NULL OR ctpm.MaCuonSach = @MaCuonSach)
             AND (@QuaHanTaiNgay IS NULL OR pm.HanTra < @QuaHanTaiNgay)
            ORDER BY pm.HanTra, ctpm.MaCTPhieuMuon
            """;
        return DataProvider.Instance.ExecuteQuery(LuotMuonChuaTra + dieuKien, new
        {
            MaDocGia = maDocGia,
            MaCuonSach = maCuonSach,
            QuaHanTaiNgay = quaHanTaiNgay
        });
    }

    public int DemSachDangMuon(int maDocGia, SqlTransaction? tran = null)
    {
        var sql = $"""
            SELECT COUNT(*) FROM CT_PHIEUMUON ctpm
            JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
            WHERE pm.MaDocGia = @MaDocGia AND {CauLenhChung.ChuaTra}
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { MaDocGia = maDocGia }, tran));
    }

    public bool DangMuonDauSach(int maDocGia, int maDauSach, SqlTransaction? tran = null)
    {
        var sql = $"""
            SELECT CASE WHEN EXISTS (
                SELECT 1 FROM CT_PHIEUMUON ctpm
                JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
                JOIN CUONSACH cs ON cs.MaCuonSach = ctpm.MaCuonSach
                WHERE pm.MaDocGia = @MaDocGia AND cs.MaDauSach = @MaDauSach AND {CauLenhChung.ChuaTra})
            THEN 1 ELSE 0 END
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { MaDocGia = maDocGia, MaDauSach = maDauSach }, tran)) == 1;
    }

    public int? TimDocGiaDangMuonCuon(int maCuonSach)
    {
        var sql = $"""
            SELECT TOP 1 pm.MaDocGia FROM CT_PHIEUMUON ctpm
            JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
            WHERE ctpm.MaCuonSach = @MaCuonSach AND {CauLenhChung.ChuaTra}
            """;
        var ketQua = DataProvider.Instance.ExecuteScalar(sql, new { MaCuonSach = maCuonSach });
        return ketQua is null ? null : Convert.ToInt32(ketQua);
    }

    public int DemSachQuaHan(DateTime ngay)
    {
        var sql = $"""
            SELECT COUNT(*) FROM CT_PHIEUMUON ctpm
            JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
            WHERE pm.HanTra < @Ngay AND {CauLenhChung.ChuaTra}
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { Ngay = ngay.Date }));
    }
}
