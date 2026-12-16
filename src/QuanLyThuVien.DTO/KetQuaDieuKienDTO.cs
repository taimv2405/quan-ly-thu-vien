namespace QuanLyThuVien.DTO;

public class KetQuaDieuKienDTO
{
    public DocGiaDTO DocGia { get; set; } = new();
    public DateTime NgayHetHan { get; set; }
    public bool TheConHan { get; set; }
    public string MoTaThe { get; set; } = string.Empty;
    public List<string> SachQuaHan { get; set; } = [];
    public int SoDangMuon { get; set; }
    public int SoToiDa { get; set; }
    public HashSet<int> DauSachDangMuon { get; set; } = [];
    public int SoConDuocMuon => Math.Max(0, SoToiDa - SoDangMuon);
    public bool DuocMuon => TheConHan && SachQuaHan.Count == 0 && SoConDuocMuon > 0;

    public string KetLuan =>
        DuocMuon
            ? $"Được mượn thêm {SoConDuocMuon} cuốn"
            : "Không được mượn: " + string.Join("; ", LyDo());

    public IEnumerable<string> LyDo()
    {
        if (!TheConHan)
        {
            yield return MoTaThe;
        }

        if (SachQuaHan.Count > 0)
        {
            yield return $"có {SachQuaHan.Count} cuốn quá hạn chưa trả";
        }

        if (SoConDuocMuon == 0)
        {
            yield return $"đã mượn đủ {SoToiDa} cuốn";
        }
    }
}
