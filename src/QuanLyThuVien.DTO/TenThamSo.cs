namespace QuanLyThuVien.DTO;

public static class TenThamSo
{
    public const string TuoiToiThieu = "TuoiToiThieu";
    public const string TuoiToiDa = "TuoiToiDa";
    public const string ThoiHanThe = "ThoiHanThe";
    public const string KhoangCachNamXuatBan = "KhoangCachNamXuatBan";
    public const string SoSachMuonToiDa = "SoSachMuonToiDa";
    public const string SoNgayMuonToiDa = "SoNgayMuonToiDa";

    public static IReadOnlyList<string> TatCa { get; } =
    [
        TuoiToiThieu,
        TuoiToiDa,
        ThoiHanThe,
        KhoangCachNamXuatBan,
        SoSachMuonToiDa,
        SoNgayMuonToiDa
    ];
}
