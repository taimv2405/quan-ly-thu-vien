namespace QuanLyThuVien.GUI.GiaoDien;

public sealed record MucChon<T>(T? GiaTri, string Ten)
{
    public override string ToString() => Ten;

    public static List<MucChon<T>> CoTatCa(IEnumerable<MucChon<T>> muc) => [new(default, "Tất cả"), .. muc];
}
