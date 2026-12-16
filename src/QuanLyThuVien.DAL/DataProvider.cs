using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;

namespace QuanLyThuVien.DAL;

public sealed class DataProvider
{
    private static readonly Lazy<DataProvider> instance = new(() => new DataProvider());

    private string chuoiKetNoi = string.Empty;

    private DataProvider()
    {
    }

    public static DataProvider Instance => instance.Value;

    public void CauHinh(string chuoiKetNoi)
    {
        this.chuoiKetNoi = chuoiKetNoi;
    }

    public DataTable ExecuteQuery(string sql, object? thamSo = null, SqlTransaction? tran = null)
    {
        var bang = new DataTable();
        ThucThi(sql, thamSo, tran, lenh =>
        {
            using var docGia = lenh.ExecuteReader();
            bang.Load(docGia);
        });
        return bang;
    }

    public int ExecuteNonQuery(string sql, object? thamSo = null, SqlTransaction? tran = null)
    {
        var soDong = 0;
        ThucThi(sql, thamSo, tran, lenh => soDong = lenh.ExecuteNonQuery());
        return soDong;
    }

    public object? ExecuteScalar(string sql, object? thamSo = null, SqlTransaction? tran = null)
    {
        object? ketQua = null;
        ThucThi(sql, thamSo, tran, lenh => ketQua = lenh.ExecuteScalar());
        return ketQua is DBNull ? null : ketQua;
    }

    public SqlTransaction BatDauGiaoDich()
    {
        var ketNoi = TaoKetNoi();
        ketNoi.Open();
        return ketNoi.BeginTransaction(IsolationLevel.ReadCommitted);
    }

    public static void KetThucGiaoDich(SqlTransaction tran, bool xacNhan)
    {
        var ketNoi = tran.Connection;
        try
        {
            if (xacNhan)
            {
                tran.Commit();
            }
            else
            {
                tran.Rollback();
            }
        }
        finally
        {
            tran.Dispose();
            ketNoi?.Dispose();
        }
    }

    private SqlConnection TaoKetNoi()
    {
        if (string.IsNullOrWhiteSpace(chuoiKetNoi))
        {
            throw new InvalidOperationException("Chưa cấu hình chuỗi kết nối cơ sở dữ liệu.");
        }

        return new SqlConnection(chuoiKetNoi);
    }

    private void ThucThi(string sql, object? thamSo, SqlTransaction? tran, Action<SqlCommand> hanhDong)
    {
        if (tran is not null)
        {
            using var lenh = TaoLenh(sql, thamSo, tran.Connection, tran);
            hanhDong(lenh);
            return;
        }

        using var ketNoi = TaoKetNoi();
        ketNoi.Open();
        using var lenhRieng = TaoLenh(sql, thamSo, ketNoi, null);
        hanhDong(lenhRieng);
    }

    private static SqlCommand TaoLenh(string sql, object? thamSo, SqlConnection ketNoi, SqlTransaction? tran)
    {
        var lenh = new SqlCommand(sql, ketNoi, tran);
        if (thamSo is null)
        {
            return lenh;
        }

        foreach (var thuocTinh in thamSo.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            var giaTri = thuocTinh.GetValue(thamSo);
            var thamSoSql = new SqlParameter("@" + thuocTinh.Name, giaTri ?? DBNull.Value);
            var kieu = Nullable.GetUnderlyingType(thuocTinh.PropertyType) ?? thuocTinh.PropertyType;
            if (kieu == typeof(DateTime))
            {
                thamSoSql.SqlDbType = SqlDbType.Date;
            }

            lenh.Parameters.Add(thamSoSql);
        }

        return lenh;
    }
}
