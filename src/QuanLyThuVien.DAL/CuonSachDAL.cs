using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class CuonSachDAL
{
    public CuonSachDTO? LayTheoMa(int ma)
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            "SELECT MaCuonSach, MaDauSach, MaPhieuNhap, TinhTrang FROM CUONSACH WHERE MaCuonSach = @Ma", new { Ma = ma });
        if (bang.Rows.Count == 0)
        {
            return null;
        }

        var dong = bang.Rows[0];
        return new CuonSachDTO
        {
            MaCuonSach = dong.Field<int>("MaCuonSach"),
            MaDauSach = dong.Field<int>("MaDauSach"),
            MaPhieuNhap = dong.Field<int>("MaPhieuNhap"),
            TinhTrang = dong.Field<bool>("TinhTrang")
        };
    }

    public int Them(CuonSachDTO cuon, SqlTransaction tran)
    {
        const string sql = """
            INSERT INTO CUONSACH (MaDauSach, MaPhieuNhap, TinhTrang) VALUES (@MaDauSach, @MaPhieuNhap, @TinhTrang);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { cuon.MaDauSach, cuon.MaPhieuNhap, cuon.TinhTrang }, tran));
    }

    public DataTable Tim(TieuChiTraCuuSach tieuChi)
    {
        const string sql = """
            SELECT cs.MaCuonSach, cs.MaDauSach, ds.TenDauSach, tl.TenTheLoai, tg.TenTacGia, cs.TinhTrang
            FROM CUONSACH cs
            JOIN DAUSACH ds ON ds.MaDauSach = cs.MaDauSach
            JOIN THELOAI tl ON tl.MaTheLoai = ds.MaTheLoai
            JOIN TACGIA tg ON tg.MaTacGia = ds.MaTacGia
            WHERE (@MaCuonSach IS NULL OR cs.MaCuonSach = @MaCuonSach)
              AND (@TenSach IS NULL OR ds.TenDauSach LIKE N'%' + @TenSach + N'%')
              AND (@MaTheLoai IS NULL OR ds.MaTheLoai = @MaTheLoai)
              AND (@MaTacGia IS NULL OR ds.MaTacGia = @MaTacGia)
              AND (@TinhTrang IS NULL OR cs.TinhTrang = @TinhTrang)
            ORDER BY ds.TenDauSach, cs.MaCuonSach
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new
        {
            tieuChi.MaCuonSach,
            TenSach = TuKhoa.ChuanHoa(tieuChi.TenSach),
            tieuChi.MaTheLoai,
            tieuChi.MaTacGia,
            tieuChi.TinhTrang
        });
    }

    public int DemCuonConChoMuon(int maDauSach)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
            "SELECT COUNT(*) FROM CUONSACH WHERE MaDauSach = @Ma AND TinhTrang = 0", new { Ma = maDauSach }));
    }

    public bool CapNhatTinhTrang(int ma, bool tinhTrang, SqlTransaction tran)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "UPDATE CUONSACH SET TinhTrang = @TinhTrang WHERE MaCuonSach = @Ma AND TinhTrang <> @TinhTrang",
            new { Ma = ma, TinhTrang = tinhTrang }, tran) > 0;
    }
}
