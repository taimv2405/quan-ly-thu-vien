using System.Data;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.DAL;

public class LoaiDocGiaDAL
{
    public List<LoaiDocGiaDTO> LayTatCa()
    {
        var bang = DataProvider.Instance.ExecuteQuery("SELECT MaLoaiDocGia, TenLoaiDocGia FROM LOAIDOCGIA ORDER BY TenLoaiDocGia");
        return bang.AsEnumerable().Select(dong => new LoaiDocGiaDTO
        {
            MaLoaiDocGia = dong.Field<int>("MaLoaiDocGia"),
            TenLoaiDocGia = dong.Field<string>("TenLoaiDocGia")!
        }).ToList();
    }
}
