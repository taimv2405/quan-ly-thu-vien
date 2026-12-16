namespace QuanLyThuVien.DTO;

public class LuotTraDTO
{
    public int MaCTPhieuMuon { get; set; }
    public int MaCuonSach { get; set; }
    public string TenDauSach { get; set; } = string.Empty;
    public DateTime NgayMuon { get; set; }
    public DateTime HanTra { get; set; }
    public int SoNgayMuon { get; set; }
    public int SoNgayTre { get; set; }
    public long TienPhat { get; set; }
}
