using System.Data;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class VaiTroDAL
{
    public List<VaiTroDTO> LayTatCa()
    {
        var bang = DataProvider.Instance.ExecuteQuery("SELECT MaVaiTro, TenVaiTro FROM VAITRO ORDER BY MaVaiTro");
        return bang.AsEnumerable().Select(ChuyenDoi).ToList();
    }

    public VaiTroDTO? LayTheoMa(int ma)
    {
        var bang = DataProvider.Instance.ExecuteQuery("SELECT MaVaiTro, TenVaiTro FROM VAITRO WHERE MaVaiTro = @Ma", new { Ma = ma });
        return bang.Rows.Count == 0 ? null : ChuyenDoi(bang.Rows[0]);
    }

    internal static VaiTroDTO ChuyenDoi(DataRow dong) => new()
    {
        MaVaiTro = dong.Field<int>("MaVaiTro"),
        TenVaiTro = dong.Field<string>("TenVaiTro")!
    };
}
