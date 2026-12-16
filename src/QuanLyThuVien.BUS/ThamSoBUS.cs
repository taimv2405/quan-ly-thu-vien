using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class ThamSoBUS
{
    private readonly ThamSoDAL thamSoDAL = new();

    public int LayGiaTri(string ten, DateTime? ngay = null)
    {
        return thamSoDAL.LayGiaTri(ten, (ngay ?? DateTime.Today).Date)
            ?? throw new NghiepVuException($"Chưa thiết lập quy định \"{ten}\".");
    }

    public List<ThamSoDTO> LayTatCa()
    {
        return thamSoDAL.LayTatCa();
    }

    public Dictionary<string, int> LayGiaTriHienHanh()
    {
        return TenThamSo.TatCa.ToDictionary(ten => ten, ten => LayGiaTri(ten));
    }
}
