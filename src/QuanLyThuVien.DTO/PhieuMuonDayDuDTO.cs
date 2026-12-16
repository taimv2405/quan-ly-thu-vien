namespace QuanLyThuVien.DTO;

public class PhieuMuonDayDuDTO
{
    public PhieuMuonDTO PhieuMuon { get; set; } = new();
    public List<int> MaCuonSach { get; set; } = [];
}
