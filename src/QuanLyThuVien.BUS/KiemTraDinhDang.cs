using System.Text.RegularExpressions;

namespace QuanLyThuVien.BUS;

public static partial class KiemTraDinhDang
{
    public static bool LaEmail(string? chuoi) => !string.IsNullOrWhiteSpace(chuoi) && EmailRegex().IsMatch(chuoi.Trim());

    public static bool LaDienThoai(string? chuoi) => !string.IsNullOrWhiteSpace(chuoi) && DienThoaiRegex().IsMatch(chuoi.Replace(" ", string.Empty));

    public static int TinhTuoi(DateTime ngaySinh, DateTime ngay)
    {
        var tuoi = ngay.Year - ngaySinh.Year;
        if (ngaySinh.Date > ngay.Date.AddYears(-tuoi))
        {
            tuoi--;
        }

        return tuoi;
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"^\d{8,15}$")]
    private static partial Regex DienThoaiRegex();
}
