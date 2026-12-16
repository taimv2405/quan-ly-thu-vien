using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhDanhMuc : FormNen
{
    private readonly LoaiDanhMuc? chiThe;

    public ManHinhDanhMuc()
        : this(null)
    {
    }

    public ManHinhDanhMuc(LoaiDanhMuc? chiThe)
    {
        this.chiThe = chiThe;
        InitializeComponent();
    }

    public LoaiDanhMuc? ChiThe => chiThe;
}
