using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhTaiKhoan : FormNen
{
    private readonly TaiKhoanBUS taiKhoanBUS = new();
    private string? tenDangChon;
    private bool dangNap;

    public ManHinhTaiKhoan()
    {
        InitializeComponent();
        TrangTri.NutChinh(btnTao);
        TrangTri.NutPhu(btnPhanQuyen);
        TrangTri.NutPhu(btnKhoa);
        TrangTri.NutPhu(btnDatLaiMatKhau);
        TrangTri.BangDuLieu(dgvTaiKhoan);
        lblGoiY.Text = $"Mật khẩu ít nhất {TaiKhoanBUS.DoDaiMatKhauToiThieu} ký tự.";
    }

    private void ManHinhTaiKhoan_Load(object? sender, EventArgs e)
    {
        XuLy.ThucHien(this, () =>
        {
            cboVaiTro.DataSource = taiKhoanBUS.LayVaiTro().Select(vt => new MucChon<int>(vt.MaVaiTro, vt.TenVaiTro)).ToList();
            ChonVaiTroMacDinh();
            NapNhanVien();
            NapDanhSach(null);
        });
    }

    private void ChonVaiTroMacDinh()
    {
        cboVaiTro.SelectedItem = cboVaiTro.Items.OfType<MucChon<int>>().FirstOrDefault(m => m.Ten == TenVaiTro.ThuThu);
    }

    private void NapNhanVien()
    {
        cboNhanVien.DataSource = taiKhoanBUS.LayNhanVienChuaCoTaiKhoan()
            .Select(nv => new MucChon<int>(nv.MaNhanVien, $"{MaHienThi.Dinh(MaHienThi.NhanVien, nv.MaNhanVien)} - {nv.HoTen}"))
            .ToList();
    }

    private void NapDanhSach(string? chonTen)
    {
        dangNap = true;
        try
        {
            dgvTaiKhoan.DataSource = taiKhoanBUS.LayTatCa();
            dgvTaiKhoan.ClearSelection();
            dgvTaiKhoan.CurrentCell = null;
        }
        finally
        {
            dangNap = false;
        }

        tenDangChon = null;
        if (chonTen is not null)
        {
            foreach (DataGridViewRow dong in dgvTaiKhoan.Rows)
            {
                if (dong.DataBoundItem is DataRowView v && v.Row.Field<string>("TenDangNhap") == chonTen)
                {
                    dgvTaiKhoan.CurrentCell = dong.Cells[0];
                    dong.Selected = true;
                    dgvTaiKhoan_SelectionChanged(null, EventArgs.Empty);
                    break;
                }
            }
        }

        CapNhatNut();
    }

    private void CapNhatNut()
    {
        var coChon = tenDangChon is not null;
        btnPhanQuyen.Enabled = coChon;
        btnKhoa.Enabled = coChon;
        btnDatLaiMatKhau.Enabled = coChon;
    }

    private void XoaMatKhau()
    {
        txtMatKhau.Clear();
        txtNhapLai.Clear();
    }

    private void btnTao_Click(object? sender, EventArgs e)
    {
        if (cboNhanVien.SelectedItem is not MucChon<int> nhanVien)
        {
            ThongBao.Loi(this, "Không còn nhân viên đang làm nào chưa có tài khoản.");
            return;
        }

        var tk = new TaiKhoanDTO
        {
            MaNhanVien = nhanVien.GiaTri,
            TenDangNhap = txtTenDangNhap.Text,
            MaVaiTro = (cboVaiTro.SelectedItem as MucChon<int>)?.GiaTri ?? 0
        };
        if (XuLy.ThucHien(this, () => taiKhoanBUS.TaoTaiKhoan(tk, txtMatKhau.Text, txtNhapLai.Text)))
        {
            ThongBao.ThanhCong(this, $"Đã tạo tài khoản \"{tk.TenDangNhap}\" cho {nhanVien.Ten}.");
            XoaMatKhau();
            txtTenDangNhap.Clear();
            ChonVaiTroMacDinh();
            XuLy.ThucHien(this, () =>
            {
                NapNhanVien();
                NapDanhSach(tk.TenDangNhap);
            });
        }
    }

    private void btnPhanQuyen_Click(object? sender, EventArgs e)
    {
        if (tenDangChon is not { } ten || cboVaiTro.SelectedItem is not MucChon<int> vaiTro)
        {
            return;
        }

        if (ThongBao.XacNhan(this, $"Đổi vai trò của \"{ten}\" thành {vaiTro.Ten}?")
            && XuLy.ThucHien(this, () => taiKhoanBUS.DoiVaiTro(ten, vaiTro.GiaTri)))
        {
            ThongBao.ThanhCong(this, "Đã phân quyền. Người dùng thấy chức năng mới ở lần đăng nhập sau.");
            XuLy.ThucHien(this, () => NapDanhSach(ten));
        }
    }

    private void btnKhoa_Click(object? sender, EventArgs e)
    {
        if (tenDangChon is not { } ten)
        {
            return;
        }

        var loi = string.Empty;
        if (!XuLy.ThucHien(this, () => loi = taiKhoanBUS.KiemTraDoiTrangThai(ten)))
        {
            return;
        }

        if (loi.Length > 0)
        {
            ThongBao.Loi(this, loi);
            return;
        }

        var dangHoatDong = dgvTaiKhoan.CurrentRow?.DataBoundItem is DataRowView v && v.Row.Field<bool>("TrangThai");
        var hanhDong = dangHoatDong ? "Khóa" : "Mở khóa";
        if (ThongBao.XacNhan(this, $"{hanhDong} tài khoản \"{ten}\"?")
            && XuLy.ThucHien(this, () => taiKhoanBUS.DoiTrangThai(ten)))
        {
            ThongBao.ThanhCong(this, $"Đã {hanhDong.ToLowerInvariant()} tài khoản \"{ten}\".");
            XuLy.ThucHien(this, () => NapDanhSach(ten));
        }
    }

    private void btnDatLaiMatKhau_Click(object? sender, EventArgs e)
    {
        if (tenDangChon is not { } ten)
        {
            return;
        }

        if (string.IsNullOrEmpty(txtMatKhau.Text))
        {
            ThongBao.Loi(this, "Nhập mật khẩu tạm vào ô Mật khẩu và Nhập lại.");
            txtMatKhau.Focus();
            return;
        }

        if (ThongBao.XacNhan(this, $"Đặt lại mật khẩu của \"{ten}\"? Mật khẩu cũ sẽ không dùng được nữa.")
            && XuLy.ThucHien(this, () => taiKhoanBUS.DatLaiMatKhau(ten, txtMatKhau.Text, txtNhapLai.Text)))
        {
            ThongBao.ThanhCong(this, "Đã đặt lại mật khẩu.");
            XoaMatKhau();
        }
    }

    private void dgvTaiKhoan_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap || dgvTaiKhoan.CurrentRow?.DataBoundItem is not DataRowView v || !dgvTaiKhoan.CurrentRow.Selected)
        {
            return;
        }

        tenDangChon = v.Row.Field<string>("TenDangNhap");
        cboVaiTro.SelectedItem = cboVaiTro.Items.OfType<MucChon<int>>().FirstOrDefault(m => m.GiaTri == v.Row.Field<int>("MaVaiTro"));
        XoaMatKhau();
        CapNhatNut();
    }

    private void dgvTaiKhoan_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvTaiKhoan.Columns[e.ColumnIndex] != colTrangThai || dgvTaiKhoan.Rows[e.RowIndex].DataBoundItem is not DataRowView v)
        {
            return;
        }

        var hoatDong = v.Row.Field<bool>("TrangThai");
        e.Value = hoatDong ? "Hoạt động" : "Bị khóa";
        e.CellStyle!.ForeColor = hoatDong ? BangMau.HopLe : BangMau.Loi;
        e.FormattingApplied = true;
    }
}
