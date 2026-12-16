namespace QuanLyThuVien.Tests.HaTang;

[CollectionDefinition(Ten, DisableParallelization = true)]
public sealed class BoKiemThuCsdl
{
    public const string Ten = "CSDL";
}

[Collection(BoKiemThuCsdl.Ten)]
public abstract class KiemThuCsdl
{
    protected KiemThuCsdl()
    {
        CsdlKiemThu.TaoMoi();
    }
}
