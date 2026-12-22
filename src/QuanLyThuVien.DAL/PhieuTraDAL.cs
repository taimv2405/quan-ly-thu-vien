using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class PhieuTraDAL
{
    public int Them(PhieuTraDTO phieu, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO PHIEUTRA (MaDocGia, NgayTra, TienPhatKyNay, TongNo, MaNhanVien)
            VALUES (@MaDocGia, @NgayTra, @TienPhatKyNay, @TongNo, @MaNhanVien);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql,
            new { phieu.MaDocGia, phieu.NgayTra, phieu.TienPhatKyNay, phieu.TongNo, phieu.MaNhanVien }, tran));
    }

    public void ThemChiTiet(CTPhieuTraDTO ct, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO CT_PHIEUTRA (MaCTPhieuMuon, MaPhieuTra, SoNgayMuon, TienPhat)
            VALUES (@MaCTPhieuMuon, @MaPhieuTra, @SoNgayMuon, @TienPhat)
            """;
        DataProvider.Instance.ExecuteNonQuery(sql, new { ct.MaCTPhieuMuon, ct.MaPhieuTra, ct.SoNgayMuon, ct.TienPhat }, tran);
    }

    public DataTable LayPhieuCoPhat(int maDocGia)
    {
        const string sql = """
            SELECT pt.MaPhieuTra, pt.NgayTra, ctpm.MaCuonSach, ds.TenDauSach, pm.HanTra,
                   DATEDIFF(DAY, pm.HanTra, pt.NgayTra) AS SoNgayTre, ctpt.TienPhat
            FROM PHIEUTRA pt
            JOIN CT_PHIEUTRA ctpt ON ctpt.MaPhieuTra = pt.MaPhieuTra
            JOIN CT_PHIEUMUON ctpm ON ctpm.MaCTPhieuMuon = ctpt.MaCTPhieuMuon
            JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
            JOIN CUONSACH cs ON cs.MaCuonSach = ctpm.MaCuonSach
            JOIN DAUSACH ds ON ds.MaDauSach = cs.MaDauSach
            WHERE pt.MaDocGia = @MaDocGia AND ctpt.TienPhat > 0
            ORDER BY pt.NgayTra, pt.MaPhieuTra
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { MaDocGia = maDocGia });
    }
}
