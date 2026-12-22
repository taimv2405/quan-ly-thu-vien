using System.ComponentModel;
using System.Data;
using System.Globalization;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhNhapSach : FormNen
{
    private readonly NhapSachBUS nhapSachBUS = new();
    private readonly BindingList<DongPhieuNhap> dongPhieu = [];
    private DongPhieuNhap? dauSachDangChon;

    public ManHinhNhapSach()
    {
        InitializeComponent();
        TrangTri.NutChinh(btnLuu);
        TrangTri.NutPhu(btnHuy);
        TrangTri.NutPhu(btnThemDauSachMoi);
        TrangTri.NutChinh(btnThemDong);
        TrangTri.NutPhu(btnXoaDong);
        TrangTri.NutPhu(btnTimPhieu);
        TrangTri.BangDuLieu(dgvChiTiet);
        TrangTri.BangDuLieu(dgvPhieuNhap);
        dgvChiTiet.DataSource = dongPhieu;
        dtpNgayNhap.MaxDate = DateTime.Today;
        dtpNgayNhap.Value = DateTime.Today;
        dtpTuNgay.Value = DateTime.Today.AddMonths(-1);
        dtpDenNgay.Value = DateTime.Today;
    }

    private void ManHinhNhapSach_Load(object? sender, EventArgs e)
    {
        XuLy.ThucHien(this, () =>
        {
            var nhaCungCap = nhapSachBUS.LayNhaCungCap().Select(n => new MucChon<int?>(n.MaNhaCungCap, n.TenNhaCungCap)).ToList();
            cboNhaCungCap.DataSource = nhaCungCap.ToList();
            cboNhaCungCap.SelectedIndex = -1;
            cboLocNhaCungCap.DataSource = MucChon<int?>.CoTatCa(nhaCungCap);
        });
        CapNhatTong();
        NapPhieuNhap();
    }

    private void txtTimDauSach_TextChanged(object? sender, EventArgs e)
    {
        if (dauSachDangChon is not null && txtTimDauSach.Text == MoTaDauSach(dauSachDangChon))
        {
            return;
        }

        dauSachDangChon = null;
        var tuKhoa = txtTimDauSach.Text.Trim();
        if (tuKhoa.Length < 2)
        {
            lstGoiY.Visible = false;
            return;
        }

        XuLy.ThucHien(this, () =>
        {
            var ketQua = nhapSachBUS.TimDauSach(tuKhoa).AsEnumerable().Take(30).Select(d => new MucChon<DongPhieuNhap>(new DongPhieuNhap
            {
                MaDauSach = d.Field<int>("MaDauSach"),
                TenDauSach = d.Field<string>("TenDauSach")!,
                TenTheLoai = d.Field<string>("TenTheLoai")!,
                TenTacGia = d.Field<string>("TenTacGia")!,
                NamXuatBan = d.Field<int>("NamXuatBan"),
                NhaXuatBan = d.Field<string>("NhaXuatBan")!
            }, $"{d.Field<string>("TenDauSach")} – {d.Field<string>("TenTacGia")} ({d.Field<int>("NamXuatBan")})")).ToList();
            lstGoiY.DataSource = ketQua;
            lstGoiY.Visible = ketQua.Count > 0;
            lstGoiY.BringToFront();
        });
    }

    private static string MoTaDauSach(DongPhieuNhap ds) => $"{ds.TenDauSach} – {ds.TenTacGia}";

    private void ChonDauSach(DongPhieuNhap ds)
    {
        dauSachDangChon = ds;
        txtTimDauSach.Text = MoTaDauSach(ds);
        lstGoiY.Visible = false;
        nudSoLuong.Focus();
    }

    private void lstGoiY_Click(object? sender, EventArgs e)
    {
        if (lstGoiY.SelectedItem is MucChon<DongPhieuNhap> { GiaTri: { } ds })
        {
            ChonDauSach(ds);
        }
    }

    private void txtTimDauSach_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Down && lstGoiY.Visible)
        {
            lstGoiY.Focus();
            e.Handled = true;
        }
    }

    private void lstGoiY_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            lstGoiY_Click(sender, e);
            e.Handled = true;
        }
    }

    private void btnThemDauSachMoi_Click(object? sender, EventArgs e)
    {
        using var hopThoai = new HopThoaiDauSachMoi(dtpNgayNhap.Value.Date, dauSachDangChon is null ? txtTimDauSach.Text.Trim() : string.Empty);
        if (hopThoai.ShowDialog(this) != DialogResult.OK || hopThoai.DauSachDaTao is not { } ds)
        {
            return;
        }

        ChonDauSach(new DongPhieuNhap
        {
            MaDauSach = ds.MaDauSach,
            TenDauSach = ds.TenDauSach,
            TenTheLoai = hopThoai.TenTheLoai,
            TenTacGia = hopThoai.TenTacGia,
            NamXuatBan = ds.NamXuatBan,
            NhaXuatBan = ds.NhaXuatBan
        });
    }

    private void btnThemDong_Click(object? sender, EventArgs e)
    {
        if (dauSachDangChon is null)
        {
            ThongBao.Loi(this, "Hãy tìm và chọn đầu sách, hoặc thêm đầu sách mới.");
            txtTimDauSach.Focus();
            return;
        }

        if (!long.TryParse(txtTriGia.Text.Replace(".", string.Empty).Replace(",", string.Empty).Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var triGia))
        {
            TrangTri.DanhDauLoi(txtTriGia, true);
            ThongBao.Loi(this, "Trị giá phải là số không âm.");
            return;
        }

        TrangTri.DanhDauLoi(txtTriGia, false);
        if (dongPhieu.Any(d => d.MaDauSach == dauSachDangChon.MaDauSach))
        {
            ThongBao.Loi(this, "Đầu sách này đã có trong phiếu.");
            return;
        }

        dongPhieu.Add(new DongPhieuNhap
        {
            MaDauSach = dauSachDangChon.MaDauSach,
            TenDauSach = dauSachDangChon.TenDauSach,
            TenTheLoai = dauSachDangChon.TenTheLoai,
            TenTacGia = dauSachDangChon.TenTacGia,
            NamXuatBan = dauSachDangChon.NamXuatBan,
            NhaXuatBan = dauSachDangChon.NhaXuatBan,
            SoLuong = (int)nudSoLuong.Value,
            TriGia = triGia
        });
        dauSachDangChon = null;
        txtTimDauSach.Clear();
        txtTriGia.Clear();
        nudSoLuong.Value = 1;
        KiemTraCacDong();
        txtTimDauSach.Focus();
    }

    private void btnXoaDong_Click(object? sender, EventArgs e)
    {
        if (dgvChiTiet.CurrentRow?.DataBoundItem is DongPhieuNhap dong)
        {
            dongPhieu.Remove(dong);
            KiemTraCacDong();
        }
    }

    private PhieuNhapDayDuDTO TaoPhieu() => new()
    {
        PhieuNhap = new PhieuNhapDTO
        {
            NgayNhap = dtpNgayNhap.Value.Date,
            MaNhaCungCap = (cboNhaCungCap.SelectedItem as MucChon<int?>)?.GiaTri ?? 0
        },
        ChiTiet = dongPhieu.Select(d => new CTPhieuNhapDTO { MaDauSach = d.MaDauSach, SoLuong = d.SoLuong, TriGia = d.TriGia }).ToList()
    };

    private bool KiemTraCacDong()
    {
        var hopLe = true;
        XuLy.ThucHien(this, () =>
        {
            var loi = nhapSachBUS.KiemTraPhieu(TaoPhieu());
            for (var i = 0; i < dongPhieu.Count; i++)
            {
                dongPhieu[i].KiemTra = loi[i].Length == 0 ? "Hợp lệ" : loi[i];
            }

            hopLe = loi.All(l => l.Length == 0);
            var loiDau = loi.Select((l, i) => (l, i)).FirstOrDefault(x => x.l.Length > 0);
            lblThongBao.Text = hopLe ? string.Empty : $"Dòng {loiDau.i + 1} \"{dongPhieu[loiDau.i].TenDauSach}\": {loiDau.l} Bỏ dòng này rồi lưu lại.";
        });
        dongPhieu.ResetBindings();
        CapNhatTong();
        return hopLe;
    }

    private void CapNhatTong()
    {
        lblTong.Text = $"Tổng: {dongPhieu.Sum(d => d.SoLuong)} cuốn     Tổng trị giá: {dongPhieu.Sum(d => (long)d.SoLuong * d.TriGia):N0} đ";
    }

    private void dtpNgayNhap_ValueChanged(object? sender, EventArgs e)
    {
        if (Created && dongPhieu.Count > 0)
        {
            KiemTraCacDong();
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        var phieu = TaoPhieu();
        var loiChung = string.Empty;
        if (!XuLy.ThucHien(this, () => loiChung = nhapSachBUS.KiemTraThongTinChung(phieu)))
        {
            return;
        }

        if (loiChung.Length > 0)
        {
            lblThongBao.Text = loiChung;
            ThongBao.Loi(this, loiChung);
            return;
        }

        if (!KiemTraCacDong())
        {
            return;
        }

        var xacNhan = $"Nhập sách từ {cboNhaCungCap.Text} ngày {phieu.PhieuNhap.NgayNhap:dd/MM/yyyy}?\n\n" +
                      $"{dongPhieu.Count} đầu sách, {lblTong.Text.Replace("     ", "\n")}";
        if (!ThongBao.XacNhan(this, xacNhan))
        {
            return;
        }

        List<int> maCuon = [];
        if (!XuLy.ThucHien(this, () => maCuon = nhapSachBUS.NhapSach(phieu)))
        {
            return;
        }

        var maPhieu = phieu.PhieuNhap.MaPhieuNhap;
        ThongBao.ThanhCong(this, $"Đã lưu phiếu {MaHienThi.Dinh(MaHienThi.PhieuNhap, maPhieu)}, đánh mã {maCuon.Count} cuốn ({maCuon.Min()}–{maCuon.Max()}).");
        InNhan(maPhieu);
        dongPhieu.Clear();
        lblThongBao.Text = string.Empty;
        CapNhatTong();
        NapPhieuNhap();
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        if (dongPhieu.Count > 0 && !ThongBao.XacNhan(this, "Hủy phiếu đang lập? Các dòng chưa lưu sẽ mất."))
        {
            return;
        }

        dongPhieu.Clear();
        lblThongBao.Text = string.Empty;
        CapNhatTong();
    }

    private void NapPhieuNhap()
    {
        var tuNgay = dtpTuNgay.Value.Date;
        var denNgay = dtpDenNgay.Value.Date;
        var maNhaCungCap = (cboLocNhaCungCap.SelectedItem as MucChon<int?>)?.GiaTri;
        XuLy.ThucHien(this, () =>
        {
            dgvPhieuNhap.DataSource = nhapSachBUS.TimPhieuNhap(tuNgay, denNgay, maNhaCungCap);
            dgvPhieuNhap.ClearSelection();
        });
    }

    private void btnTimPhieu_Click(object? sender, EventArgs e)
    {
        NapPhieuNhap();
        if (dgvPhieuNhap.Rows.Count == 0)
        {
            ThongBao.Loi(this, "Không có phiếu nhập phù hợp.");
        }
    }

    private void dgvPhieuNhap_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvPhieuNhap.Rows[e.RowIndex].DataBoundItem is DataRowView v)
        {
            InNhan(v.Row.Field<int>("MaPhieuNhap"));
        }
    }

    private void InNhan(int maPhieu)
    {
        DataTable chiTiet = new();
        DataTable cuon = new();
        if (!XuLy.ThucHien(this, () =>
            {
                chiTiet = nhapSachBUS.LayChiTietPhieu(maPhieu);
                cuon = nhapSachBUS.LayMaCuon(maPhieu);
            }))
        {
            return;
        }

        var phieu = new PhieuIn
        {
            TieuDe = "PHIẾU NHẬP SÁCH – MÃ CUỐN ĐỂ DÁN NHÃN",
            Cot = ["Mã sách", "Tên sách", "Tác giả"],
            TiLeCot = [1F, 3F, 2F]
        };
        phieu.ThongTin.Add(("Mã phiếu", MaHienThi.Dinh(MaHienThi.PhieuNhap, maPhieu)));
        foreach (DataRow d in chiTiet.Rows)
        {
            phieu.ThongTin.Add((d.Field<string>("TenDauSach")!, $"{d.Field<int>("SoLuong")} cuốn × {d.Field<long>("TriGia"):N0} đ"));
        }

        foreach (DataRow d in cuon.Rows)
        {
            phieu.Dong.Add([d.Field<int>("MaCuonSach").ToString(CultureInfo.InvariantCulture), d.Field<string>("TenDauSach")!, d.Field<string>("TenTacGia")!]);
        }

        phieu.Tong.Add(("Tổng số cuốn", cuon.Rows.Count.ToString(CultureInfo.InvariantCulture)));
        InPhieu.XemTruoc(this, phieu);
    }

    private void dgvChiTiet_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvChiTiet.Columns[e.ColumnIndex] != colKiemTra || e.Value is not string kiemTra)
        {
            return;
        }

        e.CellStyle!.ForeColor = kiemTra == "Hợp lệ" ? BangMau.HopLe : BangMau.Loi;
    }

    private void dgvPhieuNhap_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvPhieuNhap.Columns[e.ColumnIndex] == colMaPhieu && e.Value is int ma)
        {
            e.Value = MaHienThi.Dinh(MaHienThi.PhieuNhap, ma);
            e.FormattingApplied = true;
        }
    }
}
