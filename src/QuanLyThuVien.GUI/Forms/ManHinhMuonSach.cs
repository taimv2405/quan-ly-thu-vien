using System.ComponentModel;
using System.Data;
using System.Globalization;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhMuonSach : FormNen
{
    private readonly MuonSachBUS muonSachBUS = new();
    private readonly BindingList<DongPhieuMuon> dongPhieu = [];
    private KetQuaDieuKienDTO? dieuKien;

    public ManHinhMuonSach()
    {
        InitializeComponent();
        TrangTri.TheChon(tabMuon);
        TrangTri.NutChinh(btnChoMuon);
        TrangTri.NutPhu(btnHuy);
        TrangTri.NutChinh(btnThemCuon);
        TrangTri.NutPhu(btnTraCuu);
        TrangTri.NutPhu(btnXoaDong);
        TrangTri.NutPhu(btnTimDangMuon);
        TrangTri.BangDuLieu(dgvPhieu);
        TrangTri.BangDuLieu(dgvDangMuon);
        dgvPhieu.DataSource = dongPhieu;
        dtpNgayMuon.MaxDate = DateTime.Today;
        dtpNgayMuon.Value = DateTime.Today;
        DatLaiDieuKien();
    }

    private void ManHinhMuonSach_Shown(object? sender, EventArgs e)
    {
        CapNhatHanTra();
        txtMaDocGia.Focus();
    }

    private void DatLaiDieuKien()
    {
        dieuKien = null;
        lblHoTen.Text = string.Empty;
        lblGiaTriThe.Text = lblGiaTriQuaHan.Text = lblGiaTriDangMuon.Text = lblGiaTriKetLuan.Text = "–";
        lblGiaTriKetLuan.ForeColor = BangMau.XanhDam;
        CapNhatTrangThai();
    }

    private void CapNhatTrangThai()
    {
        var duocMuon = dieuKien?.DuocMuon == true;
        txtMaCuon.Enabled = duocMuon;
        btnThemCuon.Enabled = duocMuon;
        btnTraCuu.Enabled = duocMuon;
        var soHopLe = dongPhieu.Count(d => d.HopLe);
        btnChoMuon.Enabled = duocMuon && soHopLe > 0;
        btnXoaDong.Enabled = dongPhieu.Count > 0;
        lblTomTat.Text = dongPhieu.Count == 0 ? string.Empty : $"Phiếu có {soHopLe} cuốn hợp lệ.";
    }

    private void CapNhatHanTra()
    {
        XuLy.ThucHien(this, () => lblHanTra.Text = "Hạn trả: " + muonSachBUS.TinhHanTra(dtpNgayMuon.Value.Date).ToString("dd/MM/yyyy"));
    }

    private void NapDieuKien()
    {
        var maDG = MaHienThi.Doc(MaHienThi.DocGia, txtMaDocGia.Text);
        if (dieuKien is not null && dieuKien.DocGia.MaDocGia == maDG)
        {
            return;
        }

        dongPhieu.Clear();
        DatLaiDieuKien();
        if (string.IsNullOrWhiteSpace(txtMaDocGia.Text))
        {
            return;
        }

        if (maDG is null)
        {
            TrangTri.DanhDauLoi(txtMaDocGia, true);
            lblHoTen.Text = "Mã độc giả không hợp lệ (VD: DG0128).";
            return;
        }

        TrangTri.DanhDauLoi(txtMaDocGia, false);
        KetQuaDieuKienDTO? ketQua = null;
        if (!XuLy.ThucHien(this, () => ketQua = muonSachBUS.KiemTraDieuKien(maDG.Value, dtpNgayMuon.Value.Date)) || ketQua is null)
        {
            return;
        }

        HienThiDieuKien(ketQua);
        if (ketQua.DuocMuon)
        {
            txtMaCuon.Focus();
        }
    }

    private void HienThiDieuKien(KetQuaDieuKienDTO ketQua)
    {
        dieuKien = ketQua;
        var dg = ketQua.DocGia;
        txtMaDocGia.Text = MaHienThi.Dinh(MaHienThi.DocGia, dg.MaDocGia);
        lblHoTen.Text = $"{dg.HoTen} – thẻ hết hạn {ketQua.NgayHetHan:dd/MM/yyyy}";
        DatNhan(lblGiaTriThe, ketQua.TheConHan ? "Đạt" : ketQua.MoTaThe, ketQua.TheConHan);
        DatNhan(lblGiaTriQuaHan, ketQua.SachQuaHan.Count == 0 ? "Không có" : string.Join(", ", ketQua.SachQuaHan), ketQua.SachQuaHan.Count == 0);
        DatNhan(lblGiaTriDangMuon, $"{ketQua.SoDangMuon} / {ketQua.SoToiDa}", ketQua.SoConDuocMuon > 0);
        DatNhan(lblGiaTriKetLuan, ketQua.KetLuan, ketQua.DuocMuon);
        CapNhatTrangThai();
    }

    private static void DatNhan(Label nhan, string noiDung, bool dat)
    {
        nhan.Text = noiDung;
        nhan.ForeColor = dat ? BangMau.HopLe : BangMau.Loi;
    }

    private void txtMaDocGia_Leave(object? sender, EventArgs e)
    {
        NapDieuKien();
    }

    private void txtMaDocGia_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            NapDieuKien();
            e.SuppressKeyPress = true;
        }
    }

    private void dtpNgayMuon_ValueChanged(object? sender, EventArgs e)
    {
        if (!Created)
        {
            return;
        }

        CapNhatHanTra();
        if (dieuKien is not null)
        {
            var ma = dieuKien.DocGia.MaDocGia;
            dieuKien = null;
            if (XuLy.ThucHien(this, () => dieuKien = muonSachBUS.KiemTraDieuKien(ma, dtpNgayMuon.Value.Date)) && dieuKien is not null)
            {
                HienThiDieuKien(dieuKien);
                KiemTraLaiCacDong();
            }
        }
    }

    private void ThemCuon(int maCuon)
    {
        if (dieuKien is null)
        {
            return;
        }

        var hopLeTruoc = dongPhieu.Where(d => d.HopLe).Select(d => d.MaCuonSach).ToList();
        string loi = string.Empty;
        DataRow? thongTin = null;
        if (!XuLy.ThucHien(this, () =>
            {
                loi = muonSachBUS.KiemTraCuon(maCuon, dieuKien, hopLeTruoc);
                thongTin = muonSachBUS.LayThongTinCuon(maCuon);
            }))
        {
            return;
        }

        dongPhieu.Add(new DongPhieuMuon
        {
            Stt = dongPhieu.Count + 1,
            MaCuonSach = maCuon,
            TenDauSach = thongTin?.Field<string>("TenDauSach") ?? string.Empty,
            TenTheLoai = thongTin?.Field<string>("TenTheLoai") ?? string.Empty,
            TenTacGia = thongTin?.Field<string>("TenTacGia") ?? string.Empty,
            HopLe = loi.Length == 0,
            KiemTra = loi.Length == 0 ? "Hợp lệ" : loi + ", không thêm"
        });
        txtMaCuon.Clear();
        txtMaCuon.Focus();
        CapNhatTrangThai();
    }

    private void KiemTraLaiCacDong()
    {
        if (dieuKien is null)
        {
            return;
        }

        var hopLe = new List<int>();
        XuLy.ThucHien(this, () =>
        {
            for (var i = 0; i < dongPhieu.Count; i++)
            {
                var dong = dongPhieu[i];
                dong.Stt = i + 1;
                var loi = muonSachBUS.KiemTraCuon(dong.MaCuonSach, dieuKien, hopLe);
                dong.HopLe = loi.Length == 0;
                dong.KiemTra = dong.HopLe ? "Hợp lệ" : loi + ", không thêm";
                if (dong.HopLe)
                {
                    hopLe.Add(dong.MaCuonSach);
                }
            }
        });
        dongPhieu.ResetBindings();
        CapNhatTrangThai();
    }

    private void btnThemCuon_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtMaCuon.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var maCuon) || maCuon <= 0)
        {
            ThongBao.Loi(this, "Mã cuốn sách phải là số (VD: 10233).");
            return;
        }

        ThemCuon(maCuon);
    }

    private void txtMaCuon_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            btnThemCuon_Click(sender, e);
            e.SuppressKeyPress = true;
        }
    }

    private void btnTraCuu_Click(object? sender, EventArgs e)
    {
        using var traCuu = new ManHinhTraCuuSach(true);
        if (traCuu.ShowDialog(this) == DialogResult.OK && traCuu.MaCuonDaChon is { } maCuon)
        {
            ThemCuon(maCuon);
        }
    }

    private void btnXoaDong_Click(object? sender, EventArgs e)
    {
        if (dgvPhieu.CurrentRow?.DataBoundItem is DongPhieuMuon dong)
        {
            dongPhieu.Remove(dong);
            KiemTraLaiCacDong();
        }
    }

    private void btnChoMuon_Click(object? sender, EventArgs e)
    {
        if (dieuKien is null)
        {
            return;
        }

        var hopLe = dongPhieu.Where(d => d.HopLe).ToList();
        if (hopLe.Count == 0)
        {
            ThongBao.Loi(this, "Phiếu chưa có cuốn sách hợp lệ nào.");
            return;
        }

        var phieu = new PhieuMuonDayDuDTO
        {
            PhieuMuon = new PhieuMuonDTO { MaDocGia = dieuKien.DocGia.MaDocGia, NgayMuon = dtpNgayMuon.Value.Date },
            MaCuonSach = hopLe.Select(d => d.MaCuonSach).ToList()
        };
        var xacNhan = $"Cho {dieuKien.DocGia.HoTen} mượn {hopLe.Count} cuốn, {lblHanTra.Text.ToLowerInvariant()}?\n\n" +
                      string.Join("\n", hopLe.Select(d => $"• {d.MaCuonSach} - {d.TenDauSach}"));
        if (!ThongBao.XacNhan(this, xacNhan) || !XuLy.ThucHien(this, () => muonSachBUS.ChoMuon(phieu)))
        {
            return;
        }

        InPhieuMuon(phieu, hopLe);
        txtMaDocGia.Clear();
        dongPhieu.Clear();
        DatLaiDieuKien();
        txtMaDocGia.Focus();
    }

    private void InPhieuMuon(PhieuMuonDayDuDTO phieu, List<DongPhieuMuon> dong)
    {
        var ban = new PhieuIn
        {
            TieuDe = "PHIẾU MƯỢN SÁCH",
            Cot = ["STT", "Mã sách", "Tên sách", "Thể loại", "Tác giả"],
            TiLeCot = [0.6F, 1F, 3F, 1.2F, 2F]
        };
        ban.ThongTin.Add(("Mã phiếu", MaHienThi.Dinh(MaHienThi.PhieuMuon, phieu.PhieuMuon.MaPhieuMuon)));
        ban.ThongTin.Add(("Họ tên độc giả", $"{dieuKien!.DocGia.HoTen} ({MaHienThi.Dinh(MaHienThi.DocGia, dieuKien.DocGia.MaDocGia)})"));
        ban.ThongTin.Add(("Ngày mượn", phieu.PhieuMuon.NgayMuon.ToString("dd/MM/yyyy")));
        ban.ThongTin.Add(("Hạn trả", phieu.PhieuMuon.HanTra.ToString("dd/MM/yyyy")));
        for (var i = 0; i < dong.Count; i++)
        {
            ban.Dong.Add([(i + 1).ToString(CultureInfo.InvariantCulture), dong[i].MaCuonSach.ToString(CultureInfo.InvariantCulture), dong[i].TenDauSach, dong[i].TenTheLoai, dong[i].TenTacGia]);
        }

        ban.Tong.Add(("Thủ thư", PhienLamViec.NhanVien?.HoTen ?? string.Empty));
        ThongBao.ThanhCong(this, $"Đã lập phiếu mượn {MaHienThi.Dinh(MaHienThi.PhieuMuon, phieu.PhieuMuon.MaPhieuMuon)}.");
        InPhieu.XemTruoc(this, ban);
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        dongPhieu.Clear();
        txtMaDocGia.Clear();
        DatLaiDieuKien();
        txtMaDocGia.Focus();
    }

    private void dgvPhieu_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvPhieu.Columns[e.ColumnIndex] == colKiemTra && dgvPhieu.Rows[e.RowIndex].DataBoundItem is DongPhieuMuon dong)
        {
            e.CellStyle!.ForeColor = dong.HopLe ? BangMau.HopLe : BangMau.Loi;
        }
    }

    private void btnTimDangMuon_Click(object? sender, EventArgs e)
    {
        int? maDG = null;
        int? maCuon = null;
        var giaTri = txtTimDangMuon.Text.Trim();
        if (rdoTheoDocGia.Checked && giaTri.Length > 0)
        {
            maDG = MaHienThi.Doc(MaHienThi.DocGia, giaTri) ?? -1;
        }
        else if (rdoTheoCuon.Checked && giaTri.Length > 0)
        {
            maCuon = int.TryParse(giaTri, out var ma) ? ma : -1;
        }

        var chiQuaHan = rdoChiQuaHan.Checked;
        XuLy.ThucHien(this, () =>
        {
            var bang = muonSachBUS.TimSachDangMuon(maDG, maCuon, chiQuaHan);
            dgvDangMuon.DataSource = bang;
            lblSoDangMuon.Text = bang.Rows.Count == 0 ? "Không có cuốn nào đang mượn phù hợp." : $"{bang.Rows.Count} cuốn đang mượn.";
        });
    }

    private void tabMuon_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabMuon.SelectedTab == tabDangMuon && dgvDangMuon.DataSource is null)
        {
            btnTimDangMuon_Click(sender, e);
        }
    }

    private void dgvDangMuon_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvDangMuon.Rows[e.RowIndex].DataBoundItem is not DataRowView v)
        {
            return;
        }

        var cot = dgvDangMuon.Columns[e.ColumnIndex];
        if (cot == colDocGia)
        {
            e.Value = $"{MaHienThi.Dinh(MaHienThi.DocGia, v.Row.Field<int>("MaDocGia"))} - {v.Row.Field<string>("HoTenDocGia")}";
            e.FormattingApplied = true;
        }
        else if (cot == colQuaHan)
        {
            var tre = (DateTime.Today - v.Row.Field<DateTime>("HanTra").Date).Days;
            e.Value = tre > 0 ? tre.ToString(CultureInfo.CurrentCulture) : string.Empty;
            e.CellStyle!.ForeColor = BangMau.Loi;
            e.FormattingApplied = true;
        }
    }
}
