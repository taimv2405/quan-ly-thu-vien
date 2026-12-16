using QuanLyThuVien.BUS;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhDangNhap : Form
{
    private readonly TaiKhoanBUS taiKhoanBUS = new();

    public ManHinhDangNhap()
    {
        InitializeComponent();
        Icon = TaiNguyen.BieuTuong;
        picLogo.Image = TaiNguyen.Anh("logo-white-64.png");
        TrangTri.NutChinh(btnDangNhap);
        TrangTri.NutPhu(btnThoat);
    }

    private void ManHinhDangNhap_Shown(object? sender, EventArgs e)
    {
        txtTenDangNhap.Focus();
    }

    private void btnDangNhap_Click(object? sender, EventArgs e)
    {
        lblThongBao.Text = string.Empty;
        try
        {
            var taiKhoan = taiKhoanBUS.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
            if (taiKhoan is null)
            {
                lblThongBao.Text = "Tên đăng nhập hoặc mật khẩu không đúng.";
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (NghiepVuException ex)
        {
            lblThongBao.Text = ex.Message;
        }
        catch (Exception ex)
        {
            ThongBao.LoiHeThong(this, ex);
        }
    }

    private void btnThoat_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
