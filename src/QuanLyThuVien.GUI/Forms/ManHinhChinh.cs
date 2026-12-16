using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhChinh : Form
{
    private readonly NhacViecBUS nhacViecBUS = new();

    public ManHinhChinh()
    {
        InitializeComponent();
        Icon = TaiNguyen.BieuTuong;
        mnuChinh.Renderer = new VeMenu();
        lblThuongHieu.Image = TaiNguyen.Anh("logo-white-64.png");
    }

    public bool DangXuat { get; private set; }

    private void ManHinhChinh_Load(object? sender, EventArgs e)
    {
        HienThiTheoVaiTro();
        NapNhacViec();
    }

    private void HienThiTheoVaiTro()
    {
        var laAdmin = PhienLamViec.LaVaiTro(TenVaiTro.Admin);
        var laThuThu = PhienLamViec.LaVaiTro(TenVaiTro.ThuThu);
        var laQuanLy = PhienLamViec.LaVaiTro(TenVaiTro.QuanLy);
        mnuQuanTri.Enabled = laAdmin;
        mnuNghiepVu.Enabled = laThuThu;
        mnuTraCuu.Enabled = laThuThu || laQuanLy;
        mnuQuanLy.Enabled = laQuanLy;

        var nhanVien = PhienLamViec.NhanVien!;
        lblPhien.Text = $"Xin chào, {nhanVien.HoTen}\nVai trò: {PhienLamViec.VaiTro!.TenVaiTro}  |  Đăng nhập lúc {PhienLamViec.ThoiDiemDangNhap:HH:mm, dd/MM/yyyy}";

        pnlLoiTat.Controls.Clear();
        if (laAdmin)
        {
            ThemLoiTat("Quản lý nhân viên", "Thêm, sửa, xóa hồ sơ", mnuNhanVien_Click);
            ThemLoiTat("Quản lý tài khoản", "Cấp tài khoản, phân quyền", mnuTaiKhoan_Click);
            ThemLoiTat("Danh mục sách", "Đầu sách, thể loại, tác giả, NCC", mnuDanhMucSach_Click);
        }

        if (laThuThu)
        {
            ThemLoiTat("Quản lý độc giả", "Lập thẻ, sửa, hủy, tìm", mnuDocGia_Click);
            ThemLoiTat("Mượn sách", "Kiểm tra, lập phiếu mượn", mnuMuonSach_Click);
            ThemLoiTat("Trả sách", "Phiếu trả, thu tiền phạt", mnuTraSach_Click);
            ThemLoiTat("Nhập sách", "Phiếu nhập, đánh mã", mnuNhapSach_Click);
        }

        if (laThuThu || laQuanLy)
        {
            ThemLoiTat("Tra cứu sách", "Tìm sách, tình trạng", mnuTraCuuSach_Click);
        }

        if (laQuanLy)
        {
            ThemLoiTat("Lập báo cáo", "Mượn theo thể loại, trả trễ", mnuBaoCao_Click);
            ThemLoiTat("Thay đổi quy định", "Tuổi, thời hạn thẻ, số sách", mnuQuyDinh_Click);
        }
    }

    private void ThemLoiTat(string tieuDe, string moTa, EventHandler xuLy)
    {
        var nut = new Button
        {
            Size = new Size(210, 72),
            Margin = new Padding(0, 0, 16, 16),
            Text = tieuDe + Environment.NewLine + moTa
        };
        TrangTri.NutPhu(nut);
        nut.Font = KieuChu.Thuong;
        nut.Click += xuLy;
        pnlLoiTat.Controls.Add(nut);
    }

    private void NapNhacViec()
    {
        try
        {
            lblNhacViec.Text = $"{nhacViecBUS.DemSachQuaHan()} cuốn đang quá hạn\n{nhacViecBUS.DemDocGiaDangNo()} độc giả đang nợ tiền phạt";
        }
        catch (Exception)
        {
            lblNhacViec.Text = string.Empty;
        }
    }

    private void Mo(Form manHinh)
    {
        using (manHinh)
        {
            manHinh.ShowDialog(this);
        }

        NapNhacViec();
    }

    private void mnuDangXuat_Click(object? sender, EventArgs e)
    {
        PhienLamViec.KetThuc();
        DangXuat = true;
        Close();
    }

    private void mnuThoat_Click(object? sender, EventArgs e)
    {
        Close();
    }

    private void mnuNhanVien_Click(object? sender, EventArgs e) => Mo(new ManHinhNhanVien());

    private void mnuTaiKhoan_Click(object? sender, EventArgs e) => Mo(new ManHinhTaiKhoan());

    private void mnuDanhMucSach_Click(object? sender, EventArgs e) => Mo(new ManHinhDanhMuc());

    private void mnuDocGia_Click(object? sender, EventArgs e) => Mo(new ManHinhDocGia());

    private void mnuNhapSach_Click(object? sender, EventArgs e) => Mo(new ManHinhNhapSach());

    private void mnuMuonSach_Click(object? sender, EventArgs e) => Mo(new ManHinhMuonSach());

    private void mnuTraSach_Click(object? sender, EventArgs e) => Mo(new ManHinhTraSach());

    private void mnuTraCuuSach_Click(object? sender, EventArgs e) => Mo(new ManHinhTraCuuSach());

    private void mnuBaoCao_Click(object? sender, EventArgs e) => Mo(new ManHinhBaoCao());

    private void mnuQuyDinh_Click(object? sender, EventArgs e) => Mo(new ManHinhQuyDinh());
}
