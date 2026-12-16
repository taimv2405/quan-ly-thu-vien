using System.Data;
using Microsoft.Data.SqlClient;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class ThamSoDAL
{
    public int? LayGiaTri(string ten, DateTime ngay)
    {
        var sql = "SELECT " + CauLenhChung.GiaTriThamSoTaiNgay(ten, "@Ngay");
        var ketQua = DataProvider.Instance.ExecuteScalar(sql, new { Ngay = ngay.Date });
        return ketQua is null ? null : Convert.ToInt32(ketQua);
    }

    public List<ThamSoDTO> LayTatCa()
    {
        var bang = DataProvider.Instance.ExecuteQuery(
            "SELECT MaThamSo, TenThamSo, GiaTri, NgayQuyDinh FROM THAMSO ORDER BY TenThamSo, NgayQuyDinh");
        return bang.AsEnumerable().Select(dong => new ThamSoDTO
        {
            MaThamSo = dong.Field<int>("MaThamSo"),
            TenThamSo = dong.Field<string>("TenThamSo")!,
            GiaTri = dong.Field<int>("GiaTri"),
            NgayQuyDinh = dong.Field<DateTime>("NgayQuyDinh")
        }).ToList();
    }

    public void CapNhat(ThamSoDTO ts, SqlTransaction tran)
    {
        const string sql = """
            IF EXISTS (SELECT 1 FROM THAMSO WHERE TenThamSo = @TenThamSo AND NgayQuyDinh = @NgayQuyDinh)
                UPDATE THAMSO SET GiaTri = @GiaTri WHERE TenThamSo = @TenThamSo AND NgayQuyDinh = @NgayQuyDinh
            ELSE
                INSERT INTO THAMSO (TenThamSo, GiaTri, NgayQuyDinh) VALUES (@TenThamSo, @GiaTri, @NgayQuyDinh)
            """;
        DataProvider.Instance.ExecuteNonQuery(sql, new { ts.TenThamSo, ts.GiaTri, NgayQuyDinh = ts.NgayQuyDinh.Date }, tran);
    }
}
