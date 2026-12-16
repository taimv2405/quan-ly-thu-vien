using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhNhanVien : FormNen
{
    private readonly NhanVienBUS nhanVienBUS = new();
    private int? maDangChon;
    private bool dangNap;

    public ManHinhNhanVien()
    {
        InitializeComponent();
        TrangTri.NutChinh(btnThem);
        TrangTri.NutPhu(btnSua);
        TrangTri.NutPhu(btnXoa);
        TrangTri.BangDuLieu(dgvNhanVien);
        dtpNgayVaoLam.Value = DateTime.Today;
        dtpNgaySinh.MaxDate = DateTime.Today;
        dtpNgayVaoLam.MaxDate = DateTime.Today;
    }

    private void ManHinhNhanVien_Load(object? sender, EventArgs e)
    {
        NapDanhSach(null);
    }

    private void NapDanhSach(int? chonMa)
    {
        XuLy.ThucHien(this, () =>
        {
            dangNap = true;
            try
            {
                dgvNhanVien.DataSource = nhanVienBUS.Tim(txtTimKiem.Text);
                dgvNhanVien.ClearSelection();
                dgvNhanVien.CurrentCell = null;
            }
            finally
            {
                dangNap = false;
            }

            maDangChon = null;
            ChonDong(chonMa);
            dgvNhanVien_SelectionChanged(null, EventArgs.Empty);
            CapNhatNut();
        });
    }

    private void ChonDong(int? ma)
    {
        if (ma is null)
        {
            return;
        }

        foreach (DataGridViewRow dong in dgvNhanVien.Rows)
        {
            if (dong.DataBoundItem is DataRowView v && v.Row.Field<int>("MaNhanVien") == ma)
            {
                dgvNhanVien.CurrentCell = dong.Cells[0];
                dong.Selected = true;
                return;
            }
        }
    }

    private void CapNhatNut()
    {
        btnSua.Enabled = maDangChon is not null;
        btnXoa.Enabled = maDangChon is not null;
    }

    private NhanVienDTO DocForm() => new()
    {
        MaNhanVien = maDangChon ?? 0,
        HoTen = txtHoTen.Text,
        NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null,
        DiaChi = txtDiaChi.Text,
        DienThoai = txtDienThoai.Text,
        Email = txtEmail.Text,
        NgayVaoLam = dtpNgayVaoLam.Value.Date
    };

    private bool KiemTraForm(NhanVienDTO nv)
    {
        var loi = nhanVienBUS.KiemTra(nv);
        TrangTri.DanhDauLoi(txtHoTen, loi.StartsWith("Họ tên", StringComparison.Ordinal));
        TrangTri.DanhDauLoi(txtDiaChi, loi.StartsWith("Địa chỉ", StringComparison.Ordinal));
        TrangTri.DanhDauLoi(txtDienThoai, loi.StartsWith("Điện thoại", StringComparison.Ordinal));
        TrangTri.DanhDauLoi(txtEmail, loi.StartsWith("Email", StringComparison.Ordinal));
        if (loi.Length == 0)
        {
            return true;
        }

        ThongBao.Loi(this, loi);
        return false;
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        var nv = DocForm();
        nv.MaNhanVien = 0;
        if (!KiemTraForm(nv))
        {
            return;
        }

        var ma = 0;
        if (XuLy.ThucHien(this, () => ma = nhanVienBUS.Them(nv)))
        {
            ThongBao.ThanhCong(this, $"Đã thêm nhân viên {MaHienThi.Dinh(MaHienThi.NhanVien, ma)} - {nv.HoTen}.");
            NapDanhSach(ma);
        }
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (maDangChon is not { } ma)
        {
            return;
        }

        var nv = DocForm();
        if (!KiemTraForm(nv))
        {
            return;
        }

        if (XuLy.ThucHien(this, () => nhanVienBUS.CapNhat(nv)))
        {
            ThongBao.ThanhCong(this, "Đã lưu thay đổi hồ sơ nhân viên.");
            NapDanhSach(ma);
        }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (maDangChon is not { } ma)
        {
            return;
        }

        var ten = txtHoTen.Text.Trim();
        var coGiaoDich = false;
        if (!XuLy.ThucHien(this, () => coGiaoDich = nhanVienBUS.CoGiaoDich(ma)))
        {
            return;
        }

        if (coGiaoDich)
        {
            if (ThongBao.XacNhan(this, $"Nhân viên \"{ten}\" đã lập phiếu nên không xóa được.\nChuyển sang nghỉ việc và khóa tài khoản của nhân viên này?")
                && XuLy.ThucHien(this, () => nhanVienBUS.ChuyenNghiViec(ma)))
            {
                ThongBao.ThanhCong(this, "Đã chuyển nhân viên sang nghỉ việc và khóa tài khoản.");
                NapDanhSach(ma);
            }

            return;
        }

        if (ThongBao.XacNhan(this, $"Xóa nhân viên \"{ten}\"? Tài khoản của nhân viên (nếu có) cũng bị xóa.")
            && XuLy.ThucHien(this, () => nhanVienBUS.Xoa(ma)))
        {
            ThongBao.ThanhCong(this, "Đã xóa nhân viên.");
            LamMoiForm();
            NapDanhSach(null);
        }
    }

    private void LamMoiForm()
    {
        maDangChon = null;
        txtHoTen.Clear();
        dtpNgaySinh.Checked = false;
        txtDiaChi.Clear();
        txtDienThoai.Clear();
        txtEmail.Clear();
        dtpNgayVaoLam.Value = DateTime.Today;
    }

    private void txtTimKiem_TextChanged(object? sender, EventArgs e)
    {
        NapDanhSach(maDangChon);
    }

    private void dgvNhanVien_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap)
        {
            return;
        }

        if (dgvNhanVien.CurrentRow?.DataBoundItem is not DataRowView v || !dgvNhanVien.CurrentRow.Selected)
        {
            return;
        }

        var dong = v.Row;
        maDangChon = dong.Field<int>("MaNhanVien");
        txtHoTen.Text = dong.Field<string>("HoTen");
        var ngaySinh = dong.Field<DateTime?>("NgaySinh");
        dtpNgaySinh.Checked = ngaySinh is not null;
        if (ngaySinh is not null)
        {
            dtpNgaySinh.Value = ngaySinh.Value;
        }

        txtDiaChi.Text = dong.Field<string?>("DiaChi");
        txtDienThoai.Text = dong.Field<string?>("DienThoai");
        txtEmail.Text = dong.Field<string?>("Email");
        dtpNgayVaoLam.Value = dong.Field<DateTime>("NgayVaoLam");
        CapNhatNut();
    }

    private void dgvNhanVien_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvNhanVien.Rows[e.RowIndex].DataBoundItem is not DataRowView v)
        {
            return;
        }

        var cot = dgvNhanVien.Columns[e.ColumnIndex];
        if (cot == colMa)
        {
            e.Value = MaHienThi.Dinh(MaHienThi.NhanVien, v.Row.Field<int>("MaNhanVien"));
        }
        else if (cot == colTrangThai)
        {
            var dangLam = v.Row.Field<bool>("TrangThai");
            e.Value = dangLam ? "Đang làm" : "Nghỉ việc";
            e.CellStyle!.ForeColor = dangLam ? BangMau.HopLe : BangMau.Loi;
        }
        else if (cot == colTaiKhoan)
        {
            var ten = v.Row.Field<string?>("TenDangNhap");
            e.Value = ten is null ? string.Empty : v.Row.Field<bool?>("TrangThaiTaiKhoan") == false ? ten + " (khóa)" : ten;
        }
        else
        {
            return;
        }

        e.FormattingApplied = true;
    }
}
