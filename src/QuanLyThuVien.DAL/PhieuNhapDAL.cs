using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class PhieuNhapDAL
{
    public int Them(PhieuNhapDTO phieu, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO PHIEUNHAP (NgayNhap, MaNhaCungCap, MaNhanVien) VALUES (@NgayNhap, @MaNhaCungCap, @MaNhanVien);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { phieu.NgayNhap, phieu.MaNhaCungCap, phieu.MaNhanVien }, tran));
    }

    public void ThemChiTiet(CTPhieuNhapDTO ct, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO CT_PHIEUNHAP (MaPhieuNhap, MaDauSach, SoLuong, TriGia) VALUES (@MaPhieuNhap, @MaDauSach, @SoLuong, @TriGia)
            """;
        DataProvider.Instance.ExecuteNonQuery(sql, new { ct.MaPhieuNhap, ct.MaDauSach, ct.SoLuong, ct.TriGia }, tran);
    }

    public DataTable Tim(DateTime? tuNgay, DateTime? denNgay, int? maNhaCungCap)
    {
        const string sql = """
            SELECT pn.MaPhieuNhap, pn.NgayNhap, pn.MaNhaCungCap, ncc.TenNhaCungCap, nv.HoTen AS NguoiLap,
                   SUM(ct.SoLuong) AS TongSoCuon, SUM(CAST(ct.SoLuong AS BIGINT) * ct.TriGia) AS TongTriGia
            FROM PHIEUNHAP pn
            JOIN NHACUNGCAP ncc ON ncc.MaNhaCungCap = pn.MaNhaCungCap
            JOIN NHANVIEN nv ON nv.MaNhanVien = pn.MaNhanVien
            JOIN CT_PHIEUNHAP ct ON ct.MaPhieuNhap = pn.MaPhieuNhap
            WHERE (@TuNgay IS NULL OR pn.NgayNhap >= @TuNgay)
              AND (@DenNgay IS NULL OR pn.NgayNhap <= @DenNgay)
              AND (@MaNhaCungCap IS NULL OR pn.MaNhaCungCap = @MaNhaCungCap)
            GROUP BY pn.MaPhieuNhap, pn.NgayNhap, pn.MaNhaCungCap, ncc.TenNhaCungCap, nv.HoTen
            ORDER BY pn.NgayNhap DESC, pn.MaPhieuNhap DESC
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuNgay = tuNgay?.Date, DenNgay = denNgay?.Date, MaNhaCungCap = maNhaCungCap });
    }

    public DataTable LayChiTiet(int maPhieuNhap)
    {
        const string sql = """
            SELECT ct.MaDauSach, ds.TenDauSach, tl.TenTheLoai, tg.TenTacGia, ds.NamXuatBan, ds.NhaXuatBan, ct.SoLuong, ct.TriGia
            FROM CT_PHIEUNHAP ct
            JOIN DAUSACH ds ON ds.MaDauSach = ct.MaDauSach
            JOIN THELOAI tl ON tl.MaTheLoai = ds.MaTheLoai
            JOIN TACGIA tg ON tg.MaTacGia = ds.MaTacGia
            WHERE ct.MaPhieuNhap = @Ma
            ORDER BY ds.TenDauSach
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { Ma = maPhieuNhap });
    }

    public DataTable LayMaCuon(int maPhieuNhap)
    {
        const string sql = """
            SELECT cs.MaCuonSach, ds.TenDauSach, tg.TenTacGia
            FROM CUONSACH cs
            JOIN DAUSACH ds ON ds.MaDauSach = cs.MaDauSach
            JOIN TACGIA tg ON tg.MaTacGia = ds.MaTacGia
            WHERE cs.MaPhieuNhap = @Ma
            ORDER BY cs.MaCuonSach
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { Ma = maPhieuNhap });
    }
}
