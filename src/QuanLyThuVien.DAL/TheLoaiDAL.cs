using System.Data;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class TheLoaiDAL
{
    public List<TheLoaiDTO> LayTatCa()
    {
        var bang = DataProvider.Instance.ExecuteQuery("SELECT MaTheLoai, TenTheLoai FROM THELOAI ORDER BY MaTheLoai");
        return bang.AsEnumerable().Select(dong => new TheLoaiDTO
        {
            MaTheLoai = dong.Field<int>("MaTheLoai"),
            TenTheLoai = dong.Field<string>("TenTheLoai")!
        }).ToList();
    }

    public DataTable LayDanhSach(string? tuKhoa, int? ma)
    {
        const string sql = """
            SELECT tl.MaTheLoai, tl.TenTheLoai,
                   (SELECT COUNT(*) FROM DAUSACH ds WHERE ds.MaTheLoai = tl.MaTheLoai) AS SoThamChieu
            FROM THELOAI tl
            WHERE @TuKhoa IS NULL OR tl.TenTheLoai LIKE N'%' + @TuKhoa + N'%' OR tl.MaTheLoai = @Ma
            ORDER BY tl.MaTheLoai
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuKhoa = TuKhoa.ChuanHoa(tuKhoa), Ma = ma });
    }

    public int Them(TheLoaiDTO tl)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
            "INSERT INTO THELOAI (TenTheLoai) VALUES (@TenTheLoai); SELECT CAST(SCOPE_IDENTITY() AS INT);",
            new { tl.TenTheLoai }));
    }

    public bool CapNhat(TheLoaiDTO tl)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "UPDATE THELOAI SET TenTheLoai = @TenTheLoai WHERE MaTheLoai = @MaTheLoai", new { tl.TenTheLoai, tl.MaTheLoai }) > 0;
    }

    public bool Xoa(int ma)
    {
        return DataProvider.Instance.ExecuteNonQuery("DELETE FROM THELOAI WHERE MaTheLoai = @Ma", new { Ma = ma }) > 0;
    }

    public int DemDauSach(int ma)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
            "SELECT COUNT(*) FROM DAUSACH WHERE MaTheLoai = @Ma", new { Ma = ma }));
    }

    public int DemTatCa()
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM THELOAI"));
    }

    public bool TonTaiTen(string ten, int boQuaMa)
    {
        return DataProvider.Instance.ExecuteScalar(
            "SELECT 1 FROM THELOAI WHERE TenTheLoai = @Ten AND MaTheLoai <> @BoQuaMa", new { Ten = ten, BoQuaMa = boQuaMa }) is not null;
    }
}
