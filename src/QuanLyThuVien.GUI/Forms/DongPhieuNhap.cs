namespace QuanLyThuVien.GUI.Forms;

public sealed class DongPhieuNhap
{
    public int MaDauSach { get; init; }
    public string TenDauSach { get; init; } = string.Empty;
    public string TenTheLoai { get; init; } = string.Empty;
    public string TenTacGia { get; init; } = string.Empty;
    public int NamXuatBan { get; init; }
    public string NhaXuatBan { get; init; } = string.Empty;
    public long TriGia { get; set; }
    public int SoLuong { get; set; }
    public string KiemTra { get; set; } = string.Empty;
}
