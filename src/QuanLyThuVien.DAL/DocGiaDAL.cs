using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class DocGiaDAL
{
    private const string CotDocGia = "dg.MaDocGia, dg.HoTen, dg.MaLoaiDocGia, dg.NgaySinh, dg.DiaChi, dg.Email, dg.NgayLapThe, dg.TongNo, dg.TrangThai";

    public DocGiaDTO? LayTheoMa(int ma, SqlTransaction? tran = null)
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            $"SELECT {CotDocGia} FROM DOCGIA dg WHERE dg.MaDocGia = @Ma", new { Ma = ma }, tran);
        return bang.Rows.Count == 0 ? null : ChuyenDoi(bang.Rows[0]);
    }

    public DataTable Tim(TieuChiDocGia tieuChi)
    {
        var sql = $"""
            SELECT {CotDocGia}, ldg.TenLoaiDocGia,
                   DATEADD(MONTH, {CauLenhChung.GiaTriThamSoTaiNgay(TenThamSo.ThoiHanThe, "dg.NgayLapThe")}, dg.NgayLapThe) AS NgayHetHan,
                   (SELECT COUNT(*) FROM CT_PHIEUMUON ctpm
                    JOIN PHIEUMUON pm ON pm.MaPhieuMuon = ctpm.MaPhieuMuon
                    WHERE pm.MaDocGia = dg.MaDocGia AND {CauLenhChung.ChuaTra}) AS SoSachDangMuon
            FROM DOCGIA dg
            JOIN LOAIDOCGIA ldg ON ldg.MaLoaiDocGia = dg.MaLoaiDocGia
            WHERE (@MaDocGia IS NULL OR dg.MaDocGia = @MaDocGia)
              AND (@HoTen IS NULL OR dg.HoTen LIKE N'%' + @HoTen + N'%')
              AND (@MaLoaiDocGia IS NULL OR dg.MaLoaiDocGia = @MaLoaiDocGia)
            ORDER BY dg.MaDocGia DESC
            """;
        return DataProvider.Instance.ExecuteQuery(sql, new
        {
            tieuChi.MaDocGia,
            HoTen = TuKhoa.ChuanHoa(tieuChi.HoTen),
            tieuChi.MaLoaiDocGia
        });
    }

    public int Them(DocGiaDTO dg)
    {
        const string sql = """
            INSERT INTO DOCGIA (HoTen, MaLoaiDocGia, NgaySinh, DiaChi, Email, NgayLapThe, TongNo, TrangThai)
            VALUES (@HoTen, @MaLoaiDocGia, @NgaySinh, @DiaChi, @Email, @NgayLapThe, 0, 1);
            SELECT CAST(SCOPE_IDENTITY() AS INT);
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, ThamSo(dg)));
    }

    public bool CapNhat(DocGiaDTO dg)
    {
        const string sql = """
            UPDATE DOCGIA SET HoTen = @HoTen, MaLoaiDocGia = @MaLoaiDocGia, NgaySinh = @NgaySinh,
                DiaChi = @DiaChi, Email = @Email, NgayLapThe = @NgayLapThe
            WHERE MaDocGia = @MaDocGia
            """;
        return DataProvider.Instance.ExecuteNonQuery(sql, ThamSo(dg)) > 0;
    }

    public bool Xoa(int ma)
    {
        return DataProvider.Instance.ExecuteNonQuery("DELETE FROM DOCGIA WHERE MaDocGia = @Ma", new { Ma = ma }) > 0;
    }

    public bool DoiTrangThai(int ma, bool trangThai)
    {
        return DataProvider.Instance.ExecuteNonQuery(
            "UPDATE DOCGIA SET TrangThai = @TrangThai WHERE MaDocGia = @Ma", new { Ma = ma, TrangThai = trangThai }) > 0;
    }

    public bool CoGiaoDich(int ma)
    {
        const string sql = """
            SELECT CASE WHEN EXISTS (SELECT 1 FROM PHIEUMUON WHERE MaDocGia = @Ma)
                          OR EXISTS (SELECT 1 FROM PHIEUTRA WHERE MaDocGia = @Ma)
                          OR EXISTS (SELECT 1 FROM PHIEUTHU WHERE MaDocGia = @Ma)
                        THEN 1 ELSE 0 END
            """;
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sql, new { Ma = ma })) == 1;
    }

    public long? CapNhatTongNo(int ma, long chenhLech, SqlTransaction tran)
    {
        const string sql = """
            UPDATE DOCGIA SET TongNo = TongNo + @ChenhLech
            OUTPUT inserted.TongNo
            WHERE MaDocGia = @Ma AND TongNo + @ChenhLech >= 0
            """;
        var ketQua = DataProvider.Instance.ExecuteScalar(sql, new { Ma = ma, ChenhLech = chenhLech }, tran);
        return ketQua is null ? null : Convert.ToInt64(ketQua);
    }

    public DataTable LayDangNo()
    {
        const string sql = """
            SELECT dg.MaDocGia, dg.HoTen, dg.TongNo FROM DOCGIA dg
            WHERE dg.TongNo > 0
            ORDER BY dg.TongNo DESC, dg.MaDocGia
            """;
        return DataProvider.Instance.ExecuteQuery(sql);
    }

    public int DemDocGiaDangNo()
    {
        return Convert.ToInt32(DataProvider.Instance.ExecuteScalar("SELECT COUNT(*) FROM DOCGIA WHERE TongNo > 0"));
    }

    internal static DocGiaDTO ChuyenDoi(DataRow dong) => new()
    {
        MaDocGia = dong.Field<int>("MaDocGia"),
        HoTen = dong.Field<string>("HoTen")!,
        MaLoaiDocGia = dong.Field<int>("MaLoaiDocGia"),
        NgaySinh = dong.Field<DateTime>("NgaySinh"),
        DiaChi = dong.Field<string>("DiaChi")!,
        Email = dong.Field<string>("Email")!,
        NgayLapThe = dong.Field<DateTime>("NgayLapThe"),
        TongNo = dong.Field<long>("TongNo"),
        TrangThai = dong.Field<bool>("TrangThai")
    };

    private static object ThamSo(DocGiaDTO dg) => new
    {
        dg.MaDocGia,
        dg.HoTen,
        dg.MaLoaiDocGia,
        dg.NgaySinh,
        dg.DiaChi,
        dg.Email,
        dg.NgayLapThe
    };
}
