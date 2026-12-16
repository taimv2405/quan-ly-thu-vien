using System.Reflection;

namespace QuanLyThuVien.GUI.GiaoDien;

public static class TaiNguyen
{
    private static readonly Assembly ThuVien = typeof(TaiNguyen).Assembly;
    private static readonly Dictionary<string, Image> BoNhoAnh = [];

    public static Icon BieuTuong { get; } = new(MoLuong("app.ico"));

    public static Image Anh(string tenTep)
    {
        if (!BoNhoAnh.TryGetValue(tenTep, out var anh))
        {
            anh = Image.FromStream(MoLuong(tenTep));
            BoNhoAnh[tenTep] = anh;
        }

        return anh;
    }

    private static Stream MoLuong(string tenTep)
    {
        var ten = ThuVien.GetManifestResourceNames().First(t => t.EndsWith("." + tenTep, StringComparison.OrdinalIgnoreCase));
        return ThuVien.GetManifestResourceStream(ten)!;
    }
}
