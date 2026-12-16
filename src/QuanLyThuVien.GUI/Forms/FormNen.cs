using System.ComponentModel;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class FormNen : Form
{
    public FormNen()
    {
        InitializeComponent();
        Icon = TaiNguyen.BieuTuong;
        picLogo.Image = TaiNguyen.Anh("logo-white-64.png");
    }

    [Category("Sách Xanh")]
    [DefaultValue("")]
    public string TieuDe
    {
        get => lblTieuDe.Text;
        set => lblTieuDe.Text = value;
    }

    [Category("Sách Xanh")]
    [DefaultValue("")]
    public string MoTa
    {
        get => lblMoTa.Text;
        set => lblMoTa.Text = value;
    }
}
