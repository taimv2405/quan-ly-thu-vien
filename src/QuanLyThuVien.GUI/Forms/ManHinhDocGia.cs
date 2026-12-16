using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhDocGia : FormNen
{
    private readonly DocGiaBUS docGiaBUS = new();
    private int? maDangChon;
    private bool dangNap;

    public ManHinhDocGia()
    {
        InitializeComponent();
        TrangTri.NutChinh(btnLapThe);
        TrangTri.NutPhu(btnLuu);
        TrangTri.NutPhu(btnHuyThe);
        TrangTri.BangDuLieu(dgvDocGia);
        dtpNgayLapThe.MaxDate = DateTime.Today;
        dtpNgayLapThe.Value = DateTime.Today;
        dtpNgaySinh.MaxDate = DateTime.Today;
        dtpNgaySinh.Value = DateTime.Today.AddYears(-20);
    }

    private void ManHinhDocGia_Load(object? sender, EventArgs e)
    {
        XuLy.ThucHien(this, () =>
        {
            cboLoaiDocGia.DataSource = docGiaBUS.LayLoaiDocGia().Select(l => new MucChon<int>(l.MaLoaiDocGia, l.TenLoaiDocGia)).ToList();
            cboTinhTrang.DataSource = MucChon<TinhTrangThe?>.CoTatCa(
            [
                new(TinhTrangThe.ConHan, "Còn hạn"),
                new(TinhTrangThe.HetHan, "Hết hạn"),
                new(TinhTrangThe.DaHuy, "Đã hủy")
            ]);
        });
        HienThiTuoi();
        NapDanhSach(null);
    }

    private DocGiaDTO DocForm() => new()
    {
        MaDocGia = maDangChon ?? 0,
        HoTen = txtHoTen.Text,
        MaLoaiDocGia = (cboLoaiDocGia.SelectedItem as MucChon<int>)?.GiaTri ?? 0,
        NgaySinh = dtpNgaySinh.Value.Date,
        DiaChi = txtDiaChi.Text,
        Email = txtEmail.Text,
        NgayLapThe = dtpNgayLapThe.Value.Date
    };

    private void NapDanhSach(int? chonMa)
    {
        var tuKhoa = txtTimKiem.Text.Trim();
        var maTim = MaHienThi.Doc(MaHienThi.DocGia, tuKhoa);
        var tieuChi = new TieuChiDocGia
        {
            MaDocGia = maTim,
            HoTen = maTim is null ? tuKhoa : null,
            TinhTrang = (cboTinhTrang.SelectedItem as MucChon<TinhTrangThe?>)?.GiaTri
        };
        XuLy.ThucHien(this, () =>
        {
            dangNap = true;
            try
            {
                dgvDocGia.DataSource = docGiaBUS.Tim(tieuChi);
                dgvDocGia.ClearSelection();
                dgvDocGia.CurrentCell = null;
            }
            finally
            {
                dangNap = false;
            }

            maDangChon = null;
            if (chonMa is not null)
            {
                foreach (DataGridViewRow dong in dgvDocGia.Rows)
                {
                    if (dong.DataBoundItem is DataRowView v && v.Row.Field<int>("MaDocGia") == chonMa)
                    {
                        dgvDocGia.CurrentCell = dong.Cells[0];
                        dong.Selected = true;
                        dgvDocGia_SelectionChanged(null, EventArgs.Empty);
                        break;
                    }
                }
            }

            CapNhatNut();
        });
    }

    private void CapNhatNut()
    {
        btnLuu.Enabled = maDangChon is not null;
        btnHuyThe.Enabled = maDangChon is not null;
    }

    private string HienThiTuoi()
    {
        var dg = DocForm();
        var moTaTuoi = string.Empty;
        XuLy.ThucHien(this, () =>
        {
            txtNgayHetHan.Text = docGiaBUS.TinhNgayHetHan(dg.NgayLapThe).ToString("dd/MM/yyyy");
            var (toiThieu, toiDa) = docGiaBUS.LayGioiHanTuoi(dg.NgayLapThe);
            var tuoi = DocGiaBUS.TinhTuoi(dg.NgaySinh, dg.NgayLapThe);
            var datTuoi = tuoi >= toiThieu && tuoi <= toiDa;
            moTaTuoi = $"{tuoi} tuổi (giới hạn {toiThieu}–{toiDa})";
            lblKetQua.Text = datTuoi ? "Đủ tuổi: " + moTaTuoi + "." : "Không đủ điều kiện: " + moTaTuoi + ".";
            lblKetQua.ForeColor = datTuoi ? BangMau.HopLe : BangMau.Loi;
        });
        return moTaTuoi;
    }

    private bool CapNhatKetQua()
    {
        var dg = DocForm();
        var loi = string.Empty;
        if (!XuLy.ThucHien(this, () => loi = docGiaBUS.KiemTra(dg)))
        {
            return false;
        }

        var moTaTuoi = HienThiTuoi();
        TrangTri.DanhDauLoi(txtHoTen, loi.StartsWith("Họ và tên", StringComparison.Ordinal));
        TrangTri.DanhDauLoi(txtDiaChi, loi.StartsWith("Địa chỉ", StringComparison.Ordinal));
        TrangTri.DanhDauLoi(txtEmail, loi.StartsWith("Email", StringComparison.Ordinal));
        lblKetQua.Text = loi.Length == 0 ? "Hợp lệ: " + moTaTuoi + "." : loi;
        lblKetQua.ForeColor = loi.Length == 0 ? BangMau.HopLe : BangMau.Loi;
        return loi.Length == 0;
    }

    private void Ngay_ValueChanged(object? sender, EventArgs e)
    {
        if (Created)
        {
            HienThiTuoi();
        }
    }

    private void btnLapThe_Click(object? sender, EventArgs e)
    {
        maDangChon = null;
        if (!CapNhatKetQua())
        {
            ThongBao.Loi(this, lblKetQua.Text);
            return;
        }

        var dg = DocForm();
        dg.MaDocGia = 0;
        var xemLai = $"Lập thẻ cho độc giả:\n\nHọ tên: {dg.HoTen.Trim()}\nLoại: {cboLoaiDocGia.Text}\nNgày sinh: {dg.NgaySinh:dd/MM/yyyy}\n" +
                     $"Ngày lập thẻ: {dg.NgayLapThe:dd/MM/yyyy}\nNgày hết hạn: {txtNgayHetHan.Text}\n\n{lblKetQua.Text}";
        if (!ThongBao.XacNhan(this, xemLai))
        {
            return;
        }

        var ma = 0;
        if (XuLy.ThucHien(this, () => ma = docGiaBUS.LapThe(dg)))
        {
            ThongBao.ThanhCong(this, $"Đã lập thẻ {MaHienThi.Dinh(MaHienThi.DocGia, ma)}, hết hạn {txtNgayHetHan.Text}.");
            txtTimKiem.Clear();
            cboTinhTrang.SelectedIndex = 0;
            NapDanhSach(ma);
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        if (maDangChon is not { } ma)
        {
            return;
        }

        if (!CapNhatKetQua())
        {
            ThongBao.Loi(this, lblKetQua.Text);
            return;
        }

        if (XuLy.ThucHien(this, () => docGiaBUS.CapNhat(DocForm())))
        {
            ThongBao.ThanhCong(this, "Đã lưu thông tin độc giả.");
            NapDanhSach(ma);
        }
    }

    private void btnHuyThe_Click(object? sender, EventArgs e)
    {
        if (maDangChon is not { } ma)
        {
            return;
        }

        var loi = string.Empty;
        if (!XuLy.ThucHien(this, () => loi = docGiaBUS.KiemTraHuyThe(ma)))
        {
            return;
        }

        if (loi.Length > 0)
        {
            ThongBao.Loi(this, loi);
            return;
        }

        if (ThongBao.XacNhan(this, $"Độc giả không còn sách đang mượn và không nợ.\nHủy thẻ {MaHienThi.Dinh(MaHienThi.DocGia, ma)} - {txtHoTen.Text.Trim()}?")
            && XuLy.ThucHien(this, () => docGiaBUS.HuyThe(ma)))
        {
            ThongBao.ThanhCong(this, "Đã hủy thẻ độc giả.");
            NapDanhSach(ma);
        }
    }

    private void TimKiem_Changed(object? sender, EventArgs e)
    {
        NapDanhSach(maDangChon);
    }

    private void dgvDocGia_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap || dgvDocGia.CurrentRow?.DataBoundItem is not DataRowView v || !dgvDocGia.CurrentRow.Selected)
        {
            return;
        }

        var dong = v.Row;
        maDangChon = dong.Field<int>("MaDocGia");
        txtHoTen.Text = dong.Field<string>("HoTen");
        cboLoaiDocGia.SelectedItem = cboLoaiDocGia.Items.OfType<MucChon<int>>().FirstOrDefault(m => m.GiaTri == dong.Field<int>("MaLoaiDocGia"));
        dtpNgaySinh.Value = dong.Field<DateTime>("NgaySinh");
        txtDiaChi.Text = dong.Field<string>("DiaChi");
        txtEmail.Text = dong.Field<string>("Email");
        dtpNgayLapThe.Value = dong.Field<DateTime>("NgayLapThe");
        HienThiTuoi();
        var daHuy = dong.Field<TinhTrangThe>("TinhTrangThe") == TinhTrangThe.DaHuy;
        btnLuu.Enabled = !daHuy;
        btnHuyThe.Enabled = !daHuy;
    }

    private void dgvDocGia_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDocGia.Rows[e.RowIndex].DataBoundItem is not DataRowView v)
        {
            return;
        }

        var cot = dgvDocGia.Columns[e.ColumnIndex];
        if (cot == colMa)
        {
            e.Value = MaHienThi.Dinh(MaHienThi.DocGia, v.Row.Field<int>("MaDocGia"));
        }
        else if (cot == colHetHan)
        {
            var hetHan = v.Row.Field<DateTime>("NgayHetHan").ToString("dd/MM/yyyy");
            var tinhTrang = v.Row.Field<TinhTrangThe>("TinhTrangThe");
            e.Value = tinhTrang switch
            {
                TinhTrangThe.HetHan => hetHan + " (hết hạn)",
                TinhTrangThe.DaHuy => hetHan + " (đã hủy)",
                _ => hetHan
            };
            if (tinhTrang != TinhTrangThe.ConHan)
            {
                e.CellStyle!.ForeColor = BangMau.Loi;
            }
        }
        else if (cot == colTongNo)
        {
            e.Value = v.Row.Field<long>("TongNo").ToString("N0");
        }
        else
        {
            return;
        }

        e.FormattingApplied = true;
    }
}
