namespace QuanLyThuVien.DTO;

public class DauSachDTO
{
    public int MaDauSach { get; set; }
    public string TenDauSach { get; set; } = string.Empty;
    public int MaTheLoai { get; set; }
    public int MaTacGia { get; set; }
    public int NamXuatBan { get; set; }
    public string NhaXuatBan { get; set; } = string.Empty;
}
