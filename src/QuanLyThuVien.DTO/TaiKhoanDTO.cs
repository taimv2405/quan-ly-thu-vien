namespace QuanLyThuVien.DTO;

public class TaiKhoanDTO
{
    public string TenDangNhap { get; set; } = string.Empty;
    public string MatKhau { get; set; } = string.Empty;
    public int MaNhanVien { get; set; }
    public int MaVaiTro { get; set; }
    public bool TrangThai { get; set; }
}
