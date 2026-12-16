namespace QuanLyThuVien.DAL;

internal static class TuKhoa
{
    public static string? ChuanHoa(string? tuKhoa) => string.IsNullOrWhiteSpace(tuKhoa) ? null : tuKhoa.Trim();
}
