namespace QuanLyThuVien.DTO;

public class NhanVienDTO
{
    public int MaNhanVien { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public DateTime? NgaySinh { get; set; }
    public string? DiaChi { get; set; }
    public string? DienThoai { get; set; }
    public string? Email { get; set; }
    public DateTime NgayVaoLam { get; set; }
    public bool TrangThai { get; set; }
}
