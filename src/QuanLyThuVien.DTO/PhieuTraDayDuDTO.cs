namespace QuanLyThuVien.DTO;

public class PhieuTraDayDuDTO
{
    public PhieuTraDTO PhieuTra { get; set; } = new();
    public List<LuotTraDTO> LuotTra { get; set; } = [];
}
