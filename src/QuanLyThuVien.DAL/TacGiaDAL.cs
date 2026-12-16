using System.Data;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class TacGiaDAL
{
    public List<TacGiaDTO> LayTatCa()
    {
        var bang = DataProvider.Instance.ExecuteQuery("SELECT MaTacGia, TenTacGia FROM TACGIA ORDER BY TenTacGia, MaTacGia");
        return bang.AsEnumerable().Select(dong => new TacGiaDTO
        {
            MaTacGia = dong.Field<int>("MaTacGia"),
            TenTacGia = dong.Field<string>("TenTacGia")!
        }).ToList();
    }

    public DataTable LayDanhSach(string? tuKhoa, int? ma)
    {
        const string sql = """
            SELECT tg.MaTacGia, tg.TenTacGia,
                   (SELECT COUNT(*) FROM DAUSACH ds WHERE ds.MaTacGia = tg.MaTacGia) AS SoThamChieu
            FROM TACGIA tg
            WHERE @TuKhoa IS NULL OR tg.TenTacGia LIKE N'%' + @TuKhoa + N'%' OR tg.MaTacGia = @Ma
            ORDER BY tg.MaTacGia
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuKhoa = TuKhoa.ChuanHoa(tuKhoa), Ma = ma });
    }

    public int Them(TacGiaDTO tg)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
            "INSERT INTO TACGIA (TenTacGia) VALUES (@TenTacGia); SELECT CAST(SCOPE_IDENTITY() AS INT);", new { tg.TenTacGia }));
    }

    public bool CapNhat(TacGiaDTO tg)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "UPDATE TACGIA SET TenTacGia = @TenTacGia WHERE MaTacGia = @MaTacGia", new { tg.TenTacGia, tg.MaTacGia }) > 0;
    }

    public bool Xoa(int ma)
    {
        return DataProvider.Instance.ExecuteNonQuery("DELETE FROM TACGIA WHERE MaTacGia = @Ma", new { Ma = ma }) > 0;
    }

    public int DemDauSach(int ma)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM DAUSACH WHERE MaTacGia = @Ma", new { Ma = ma }));
    }
}
