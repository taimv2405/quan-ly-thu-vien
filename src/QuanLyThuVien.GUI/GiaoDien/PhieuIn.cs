namespace QuanLyThuVien.GUI.GiaoDien;

public class PhieuIn
{
    public string TieuDe { get; init; } = string.Empty;
    public List<(string Nhan, string GiaTri)> ThongTin { get; } = [];
    public string[] Cot { get; init; } = [];
    public float[] TiLeCot { get; init; } = [];
    public List<string[]> Dong { get; } = [];
    public List<(string Nhan, string GiaTri)> Tong { get; } = [];
}
