namespace QuanLyThuVien.DTO;

public class DocGiaDTO
{
    public int MaDocGia { get; set; }
    public string HoTen { get; set; } = string.Empty;
    public int MaLoaiDocGia { get; set; }
    public DateTime NgaySinh { get; set; }
    public string DiaChi { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime NgayLapThe { get; set; }
    public long TongNo { get; set; }
    public bool TrangThai { get; set; }
}
