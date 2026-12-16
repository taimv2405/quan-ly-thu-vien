using System.Data;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class NhaCungCapDAL
{
    public List<NhaCungCapDTO> LayTatCa()
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            "SELECT MaNhaCungCap, TenNhaCungCap, DiaChi, DienThoai, Email FROM NHACUNGCAP ORDER BY TenNhaCungCap");
        return bang.AsEnumerable().Select(dong => new NhaCungCapDTO
        {
            MaNhaCungCap = dong.Field<int>("MaNhaCungCap"),
            TenNhaCungCap = dong.Field<string>("TenNhaCungCap")!,
            DiaChi = dong.Field<string?>("DiaChi"),
            DienThoai = dong.Field<string?>("DienThoai"),
            Email = dong.Field<string?>("Email")
        }).ToList();
    }

    public DataTable LayDanhSach(string? tuKhoa, int? ma)
    {
        const string sql = """
            SELECT ncc.MaNhaCungCap, ncc.TenNhaCungCap, ncc.DiaChi, ncc.DienThoai, ncc.Email,
                   (SELECT COUNT(*) FROM PHIEUNHAP pn WHERE pn.MaNhaCungCap = ncc.MaNhaCungCap) AS SoThamChieu
            FROM NHACUNGCAP ncc
            WHERE @TuKhoa IS NULL OR ncc.TenNhaCungCap LIKE N'%' + @TuKhoa + N'%' OR ncc.MaNhaCungCap = @Ma
            ORDER BY ncc.MaNhaCungCap
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new { TuKhoa = TuKhoa.ChuanHoa(tuKhoa), Ma = ma });
    }

    public int Them(NhaCungCapDTO ncc)
    {
        const string sql = """
            INSERT INTO NHACUNGCAP (TenNhaCungCap, DiaChi, DienThoai, Email) VALUES (@TenNhaCungCap, @DiaChi, @DienThoai, @Email);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { ncc.TenNhaCungCap, ncc.DiaChi, ncc.DienThoai, ncc.Email }));
    }

    public bool CapNhat(NhaCungCapDTO ncc)
    {
        const string sql = """
            UPDATE NHACUNGCAP SET TenNhaCungCap = @TenNhaCungCap, DiaChi = @DiaChi, DienThoai = @DienThoai, Email = @Email
            WHERE MaNhaCungCap = @MaNhaCungCap
            """;
        return DataProvider.Instance.ExecuteNonQuery(sql, new { ncc.TenNhaCungCap, ncc.DiaChi, ncc.DienThoai, ncc.Email, ncc.MaNhaCungCap }) > 0;
    }

    public bool Xoa(int ma)
    {
        return DataProvider.Instance.ExecuteNonQuery("DELETE FROM NHACUNGCAP WHERE MaNhaCungCap = @Ma", new { Ma = ma }) > 0;
    }

    public int DemPhieuNhap(int ma)
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM PHIEUNHAP WHERE MaNhaCungCap = @Ma", new { Ma = ma }));
    }

    public bool TonTaiTen(string ten, int boQuaMa)
    {
        return DataProvider.Instance.ExecuteScalar(
            "SELECT 1 FROM NHACUNGCAP WHERE TenNhaCungCap = @Ten AND MaNhaCungCap <> @BoQuaMa", new { Ten = ten, BoQuaMa = boQuaMa }) is not null;
    }
}
