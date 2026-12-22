namespace QuanLyThuVien.DTO;

public class PhieuNhapDayDuDTO
{
    public PhieuNhapDTO PhieuNhap { get; set; } = new();
    public List<CTPhieuNhapDTO> ChiTiet { get; set; } = [];
}
