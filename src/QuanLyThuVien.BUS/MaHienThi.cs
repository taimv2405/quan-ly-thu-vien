using System.Globalization;

namespace QuanLyThuVien.BUS;

public static class MaHienThi
{
    public const string NhanVien = "NV";
    public const string DocGia = "DG";
    public const string TheLoai = "TL";
    public const string TacGia = "TG";
    public const string NhaCungCap = "NCC";
    public const string DauSach = "DS";
    public const string PhieuNhap = "PN";
    public const string PhieuMuon = "PM";
    public const string PhieuTra = "PT";
    public const string PhieuThu = "PTH";

    private static readonly Dictionary<string, int> DoDai = new()
    {
        [NhanVien] = 2,
        [DocGia] = 4,
        [TheLoai] = 2,
        [TacGia] = 3,
        [NhaCungCap] = 2,
        [DauSach] = 4,
        [PhieuNhap] = 4,
        [PhieuMuon] = 4,
        [PhieuTra] = 4,
        [PhieuThu] = 4
    };

    public static string Dinh(string tienTo, int ma) =>
        tienTo + ma.ToString(new string('0', DoDai[tienTo]), CultureInfo.InvariantCulture);

    public static int? Doc(string tienTo, string? chuoi)
    {
        if (string.IsNullOrWhiteSpace(chuoi))
        {
            return null;
        }

        var giaTri = chuoi.Trim();
        if (giaTri.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase))
        {
            giaTri = giaTri[tienTo.Length..];
        }

        return int.TryParse(giaTri, NumberStyles.None, CultureInfo.InvariantCulture, out var ma) && ma > 0 ? ma : null;
    }
}
