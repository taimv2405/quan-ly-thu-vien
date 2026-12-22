namespace QuanLyThuVien.GUI.Forms;

public sealed class DongPhieuMuon
{
    public int Stt { get; set; }
    public int MaCuonSach { get; init; }
    public string TenDauSach { get; init; } = string.Empty;
    public string TenTheLoai { get; init; } = string.Empty;
    public string TenTacGia { get; init; } = string.Empty;
    public string KiemTra { get; set; } = string.Empty;
    public bool HopLe { get; set; }
}
