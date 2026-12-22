using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class HopThoaiDauSachMoi : FormNen
{
    private readonly NhapSachBUS nhapSachBUS = new();
    private readonly DateTime ngayNhap;

    public HopThoaiDauSachMoi()
        : this(DateTime.Today, string.Empty)
    {
    }

    public HopThoaiDauSachMoi(DateTime ngayNhap, string tenGoiY)
    {
        this.ngayNhap = ngayNhap;
        InitializeComponent();
        TrangTri.NutChinh(btnLuu);
        TrangTri.NutPhu(btnHuy);
        txtTenSach.Text = tenGoiY;
        nudNamXuatBan.Maximum = DateTime.Today.Year;
        nudNamXuatBan.Value = DateTime.Today.Year;
    }

    public DauSachDTO? DauSachDaTao { get; private set; }

    public string TenTheLoai => cboTheLoai.Text;

    public string TenTacGia => cboTacGia.Text;

    private void HopThoaiDauSachMoi_Load(object? sender, EventArgs e)
    {
        XuLy.ThucHien(this, () =>
        {
            cboTheLoai.DataSource = nhapSachBUS.LayTheLoai().Select(t => new MucChon<int>(t.MaTheLoai, t.TenTheLoai)).ToList();
            cboTacGia.DataSource = nhapSachBUS.LayTacGia().Select(t => new MucChon<int>(t.MaTacGia, t.TenTacGia)).ToList();
        });
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        var ds = new DauSachDTO
        {
            TenDauSach = txtTenSach.Text,
            MaTheLoai = (cboTheLoai.SelectedItem as MucChon<int>)?.GiaTri ?? 0,
            MaTacGia = (cboTacGia.SelectedItem as MucChon<int>)?.GiaTri ?? 0,
            NamXuatBan = (int)nudNamXuatBan.Value,
            NhaXuatBan = txtNhaXuatBan.Text
        };
        var loi = string.Empty;
        if (!XuLy.ThucHien(this, () => loi = nhapSachBUS.KiemTraDauSach(ds, ngayNhap)))
        {
            return;
        }

        lblLoi.Text = loi;
        if (loi.Length > 0)
        {
            return;
        }

        if (XuLy.ThucHien(this, () => ds.MaDauSach = nhapSachBUS.TaoDauSach(ds, ngayNhap)))
        {
            DauSachDaTao = ds;
            DialogResult = DialogResult.OK;
            Close();
        }
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
