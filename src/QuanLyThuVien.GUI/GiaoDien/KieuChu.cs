namespace QuanLyThuVien.GUI.GiaoDien;

public static class KieuChu
{
    public const string Ho = "Segoe UI";

    public static Font ThuongNho { get; } = new(Ho, 9F);
    public static Font Thuong { get; } = new(Ho, 9.75F);
    public static Font Dam { get; } = new(Ho, 9.75F, FontStyle.Bold);
    public static Font TieuDe { get; } = new(Ho, 13F, FontStyle.Bold);
    public static Font TieuDeLon { get; } = new(Ho, 20F, FontStyle.Bold);
}
