using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class BaoCaoDAL
{
    public DataTable DemLuotMuonTheoTheLoai(int thang, int nam)
    {
        const string sql = """
            SELECT tl.MaTheLoai, tl.TenTheLoai, COUNT(ctpm.MaCTPhieuMuon) AS SoLuotMuon
            FROM THELOAI tl
            LEFT JOIN DAUSACH ds ON ds.MaTheLoai = tl.MaTheLoai
            LEFT JOIN CUONSACH cs ON cs.MaDauSach = ds.MaDauSach
            LEFT JOIN CT_PHIEUMUON ctpm ON ctpm.MaCuonSach = cs.MaCuonSach
                AND EXISTS (SELECT 1 FROM PHIEUMUON pm WHERE pm.MaPhieuMuon = ctpm.MaPhieuMuon
                            AND MONTH(pm.NgayMuon) = @Thang AND YEAR(pm.NgayMuon) = @Nam)
            GROUP BY tl.MaTheLoai, tl.TenTheLoai
            ORDER BY tl.MaTheLoai
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { Thang = thang, Nam = nam });
    }

    public DataTable LayLuotMuonQuaHan(DateTime ngay)
    {
        const string sql = """
            SELECT ctpm.MaCTPhieuMuon, ctpm.MaCuonSach, ds.TenDauSach, pm.NgayMuon, pm.HanTra,
                   DATEDIFF(DAY, pm.HanTra, @Ngay) AS SoNgayTraTre
            FROM CT_PHIEUMUON ctpm
            JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
            JOIN CUONSACH cs ON cs.MaCuonSach = ctpm.MaCuonSach
            JOIN DAUSACH ds ON ds.MaDauSach = cs.MaDauSach
            WHERE pm.NgayMuon <= @Ngay AND pm.HanTra < @Ngay
              AND NOT EXISTS (SELECT 1 FROM CT_PHIEUTRA ctpt JOIN PHIEUTRA pt ON pt.MaPhieuTra = ctpt.MaPhieuTra
                              WHERE ctpt.MaCTPhieuMuon = ctpm.MaCTPhieuMuon AND pt.NgayTra <= @Ngay)
            ORDER BY pm.HanTra, ctpm.MaCTPhieuMuon
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { Ngay = ngay.Date });
    }

    public int LuuBCTheLoai(BCMuonTheoTheLoaiDTO bc, IEnumerable<CTBCMuonTheoTheLoaiDTO> chiTiet, SqlTransaction tran)
    {
        const string xoaCu = """
            DELETE ct FROM CT_BCMUONTHEOTHELOAI ct JOIN BCMUONTHEOTHELOAI bc ON bc.MaBaoCao = ct.MaBaoCao WHERE bc.Thang = @Thang AND bc.Nam = @Nam;
            DELETE FROM BCMUONTHEOTHELOAI WHERE Thang = @Thang AND Nam = @Nam;
            INSERT INTO BCMUONTHEOTHELOAI (Thang, Nam, TongSoLuotMuon) VALUES (@Thang, @Nam, @TongSoLuotMuon);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        var ma = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(xoaCu, new { bc.Thang, bc.Nam, bc.TongSoLuotMuon }, tran));
        foreach (var ct in chiTiet)
        {
            DataProvider.Instance.ExecuteNonQuery(
                "INSERT INTO CT_BCMUONTHEOTHELOAI (MaBaoCao, MaTheLoai, SoLuotMuon, TiLe) VALUES (@MaBaoCao, @MaTheLoai, @SoLuotMuon, @TiLe)",
                new { MaBaoCao = ma, ct.MaTheLoai, ct.SoLuotMuon, ct.TiLe }, tran);
        }

        return ma;
    }

    public int LuuBCTraTre(BCSachTraTreDTO bc, IEnumerable<CTBCSachTraTreDTO> chiTiet, SqlTransaction tran)
    {
        const string xoaCu = """
            DELETE ct FROM CT_BCSACHTRATRE ct JOIN BCSACHTRATRE bc ON bc.MaBaoCao = ct.MaBaoCao WHERE bc.NgayThongKe = @NgayThongKe;
            DELETE FROM BCSACHTRATRE WHERE NgayThongKe = @NgayThongKe;
            INSERT INTO BCSACHTRATRE (NgayThongKe) VALUES (@NgayThongKe);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        var ma = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(xoaCu, new { NgayThongKe = bc.NgayThongKe.Date }, tran));
        foreach (var ct in chiTiet)
        {
            DataProvider.Instance.ExecuteNonQuery(
                "INSERT INTO CT_BCSACHTRATRE (MaBaoCao, MaCTPhieuMuon, SoNgayTraTre) VALUES (@MaBaoCao, @MaCTPhieuMuon, @SoNgayTraTre)",
                new { MaBaoCao = ma, ct.MaCTPhieuMuon, ct.SoNgayTraTre }, tran);
        }

        return ma;
    }
}
