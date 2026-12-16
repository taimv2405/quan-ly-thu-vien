using System.ComponentModel;
using System.Data;
using System.Globalization;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhTraSach : FormNen
{
    private readonly TraSachBUS traSachBUS = new();
    private readonly BindingList<DongTraSach> dongTra = [];
    private DocGiaDTO? docGia;

    public ManHinhTraSach()
    {
        InitializeComponent();
        TrangTri.TheChon(tabTra);
        TrangTri.NutChinh(btnNhanTra);
        TrangTri.NutChinh(btnThuTien);
        TrangTri.NutPhu(btnXemCongNo);
        TrangTri.BangDuLieu(dgvDangMuon);
        TrangTri.BangDuLieu(dgvCongNo);
        dgvDangMuon.ReadOnly = false;
        dgvDangMuon.DataSource = dongTra;
        dtpNgayTra.MaxDate = DateTime.Today;
        dtpNgayTra.Value = DateTime.Today;
        DatLai();
    }

    private void ManHinhTraSach_Shown(object? sender, EventArgs e)
    {
        txtMaDocGia.Focus();
    }

    private void DatLai()
    {
        docGia = null;
        dongTra.Clear();
        lblHoTen.Text = string.Empty;
        CapNhatTien();
    }

    private void NapDocGia()
    {
        var nhap = txtMaDocGia.Text.Trim();
        if (docGia is not null && MaHienThi.Dinh(MaHienThi.DocGia, docGia.MaDocGia).Equals(nhap, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        DatLai();
        if (nhap.Length == 0)
        {
            return;
        }

        int? maCuonQuet = null;
        int? maDG = null;
        if (nhap.StartsWith(MaHienThi.DocGia, StringComparison.OrdinalIgnoreCase))
        {
            maDG = MaHienThi.Doc(MaHienThi.DocGia, nhap);
        }
        else if (int.TryParse(nhap, NumberStyles.None, CultureInfo.InvariantCulture, out var maCuon))
        {
            maCuonQuet = maCuon;
            if (!XuLy.ThucHien(this, () => maDG = traSachBUS.TimDocGiaTheoCuon(maCuon)))
            {
                return;
            }

            if (maDG is null)
            {
                lblHoTen.Text = $"Cuốn {maCuon} không có trong danh sách đang mượn.";
                return;
            }
        }

        if (maDG is null)
        {
            lblHoTen.Text = "Nhập mã độc giả (VD: DG0127) hoặc mã một cuốn đang mượn.";
            return;
        }

        NapLai(maDG.Value, maCuonQuet);
    }

    private void NapLai(int maDG, int? maCuonChon = null)
    {
        XuLy.ThucHien(this, () =>
        {
            docGia = traSachBUS.LayDocGia(maDG);
            txtMaDocGia.Text = MaHienThi.Dinh(MaHienThi.DocGia, maDG);
            lblHoTen.Text = docGia.HoTen;
            dongTra.Clear();
            foreach (var luot in traSachBUS.LayCuonDangMuon(maDG))
            {
                dongTra.Add(new DongTraSach(luot) { Tra = luot.MaCuonSach == maCuonChon });
            }
        });
        TinhLaiTienPhat();
        if (docGia is not null && dongTra.Count == 0)
        {
            lblHoTen.Text += "  –  không có cuốn nào đang mượn.";
        }

        if (rdoCongNoDocGia.Checked && tabTra.SelectedTab == tabCongNo)
        {
            NapCongNo();
        }
    }

    private void TinhLaiTienPhat()
    {
        TraSachBUS.TinhTienPhat(dongTra.Select(d => d.Luot), dtpNgayTra.Value.Date);
        dongTra.ResetBindings();
        CapNhatTien();
    }

    private long TienPhatKyNay => dongTra.Where(d => d.Tra).Sum(d => d.TienPhat);

    private void CapNhatTien()
    {
        var tongNo = docGia?.TongNo ?? 0;
        lblTienPhat.Text = $"Tiền phạt kỳ này: {TienPhatKyNay:N0}";
        lblTongNo.Text = $"Tổng nợ: {tongNo + TienPhatKyNay:N0}";
        btnNhanTra.Enabled = dongTra.Any(d => d.Tra);
        grpThuTien.Enabled = tongNo > 0;
        txtTongNo.Text = tongNo.ToString("N0");
        if (tongNo <= 0)
        {
            txtSoTienThu.Clear();
            lblConLai.Text = string.Empty;
            lblLoiThu.Text = docGia is null ? string.Empty : "Độc giả không còn nợ.";
        }
        else
        {
            txtSoTienThu_TextChanged(null, EventArgs.Empty);
        }
    }

    private void txtMaDocGia_Leave(object? sender, EventArgs e)
    {
        NapDocGia();
    }

    private void txtMaDocGia_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            NapDocGia();
            e.SuppressKeyPress = true;
        }
    }

    private void dtpNgayTra_ValueChanged(object? sender, EventArgs e)
    {
        if (Created)
        {
            TinhLaiTienPhat();
        }
    }

    private void dgvDangMuon_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (dgvDangMuon.IsCurrentCellDirty)
        {
            dgvDangMuon.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }
    }

    private void dgvDangMuon_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvDangMuon.Columns[e.ColumnIndex] == colTra)
        {
            CapNhatTien();
        }
    }

    private void btnNhanTra_Click(object? sender, EventArgs e)
    {
        if (docGia is null)
        {
            return;
        }

        var tra = dongTra.Where(d => d.Tra).ToList();
        if (tra.Count == 0)
        {
            ThongBao.Loi(this, "Chưa chọn cuốn nào để trả.");
            return;
        }

        var xacNhan = $"Nhận trả {tra.Count} cuốn của {docGia.HoTen}?\n\nTiền phạt kỳ này: {TienPhatKyNay:N0} đồng\nTổng nợ sau khi trả: {docGia.TongNo + TienPhatKyNay:N0} đồng";
        var phieu = new PhieuTraDayDuDTO
        {
            PhieuTra = new PhieuTraDTO { MaDocGia = docGia.MaDocGia, NgayTra = dtpNgayTra.Value.Date },
            LuotTra = tra.Select(d => d.Luot).ToList()
        };
        if (!ThongBao.XacNhan(this, xacNhan) || !XuLy.ThucHien(this, () => traSachBUS.NhanTra(phieu)))
        {
            return;
        }

        InPhieuTra(phieu);
        var maDG = docGia.MaDocGia;
        NapLai(maDG);
        if (docGia?.TongNo > 0 && ThongBao.XacNhan(this, $"Độc giả đang nợ {docGia.TongNo:N0} đồng. Thu tiền phạt ngay?"))
        {
            txtSoTienThu.Text = docGia.TongNo.ToString(CultureInfo.InvariantCulture);
            txtSoTienThu.Focus();
        }
    }

    private void InPhieuTra(PhieuTraDayDuDTO phieu)
    {
        var ban = new PhieuIn
        {
            TieuDe = "PHIẾU TRẢ SÁCH",
            Cot = ["STT", "Mã sách", "Ngày mượn", "Số ngày mượn", "Tiền phạt"],
            TiLeCot = [0.6F, 1F, 1.4F, 1.2F, 1.4F]
        };
        ban.ThongTin.Add(("Mã phiếu", MaHienThi.Dinh(MaHienThi.PhieuTra, phieu.PhieuTra.MaPhieuTra)));
        ban.ThongTin.Add(("Họ tên độc giả", docGia!.HoTen));
        ban.ThongTin.Add(("Ngày trả", phieu.PhieuTra.NgayTra.ToString("dd/MM/yyyy")));
        for (var i = 0; i < phieu.LuotTra.Count; i++)
        {
            var l = phieu.LuotTra[i];
            ban.Dong.Add([(i + 1).ToString(CultureInfo.InvariantCulture), l.MaCuonSach.ToString(CultureInfo.InvariantCulture), l.NgayMuon.ToString("dd/MM/yyyy"), l.SoNgayMuon.ToString(CultureInfo.InvariantCulture), l.TienPhat.ToString("N0")]);
        }

        ban.Tong.Add(("Tiền phạt kỳ này", phieu.PhieuTra.TienPhatKyNay.ToString("N0") + " đồng"));
        ban.Tong.Add(("Tổng nợ", phieu.PhieuTra.TongNo.ToString("N0") + " đồng"));
        ThongBao.ThanhCong(this, $"Đã lập phiếu trả {MaHienThi.Dinh(MaHienThi.PhieuTra, phieu.PhieuTra.MaPhieuTra)}.");
        InPhieu.XemTruoc(this, ban);
    }

    private long? DocSoTien()
    {
        var chuoi = txtSoTienThu.Text.Replace(".", string.Empty).Replace(",", string.Empty).Trim();
        return long.TryParse(chuoi, NumberStyles.None, CultureInfo.InvariantCulture, out var soTien) ? soTien : null;
    }

    private void txtSoTienThu_TextChanged(object? sender, EventArgs e)
    {
        if (docGia is null)
        {
            return;
        }

        var soTien = DocSoTien();
        var loi = soTien is null ? (txtSoTienThu.Text.Length == 0 ? string.Empty : "Số tiền thu phải là số.") : TraSachBUS.KiemTraSoTien(soTien.Value, docGia.TongNo);
        lblLoiThu.Text = loi;
        TrangTri.DanhDauLoi(txtSoTienThu, loi.Length > 0);
        lblConLai.Text = soTien is not null && loi.Length == 0 ? (docGia.TongNo - soTien.Value).ToString("N0") : string.Empty;
        btnThuTien.Enabled = soTien is not null && loi.Length == 0;
    }

    private void btnThuTien_Click(object? sender, EventArgs e)
    {
        if (docGia is null || DocSoTien() is not { } soTien)
        {
            return;
        }

        var phieu = new PhieuThuDTO { MaDocGia = docGia.MaDocGia, SoTienThu = soTien };
        if (!ThongBao.XacNhan(this, $"Xác nhận đã nhận {soTien:N0} đồng từ {docGia.HoTen}?") || !XuLy.ThucHien(this, () => traSachBUS.LapPhieuThu(phieu)))
        {
            return;
        }

        var ban = new PhieuIn { TieuDe = "PHIẾU THU TIỀN PHẠT" };
        ban.ThongTin.Add(("Mã phiếu", MaHienThi.Dinh(MaHienThi.PhieuThu, phieu.MaPhieuThu)));
        ban.ThongTin.Add(("Họ tên độc giả", docGia.HoTen));
        ban.ThongTin.Add(("Ngày thu", phieu.NgayThu.ToString("dd/MM/yyyy")));
        ban.ThongTin.Add(("Tổng nợ", phieu.TongNo.ToString("N0") + " đồng"));
        ban.ThongTin.Add(("Số tiền thu", phieu.SoTienThu.ToString("N0") + " đồng"));
        ban.ThongTin.Add(("Còn lại", phieu.ConLai.ToString("N0") + " đồng"));
        ban.Tong.Add(("Thủ thư", PhienLamViec.NhanVien?.HoTen ?? string.Empty));
        ThongBao.ThanhCong(this, $"Đã lập phiếu thu {MaHienThi.Dinh(MaHienThi.PhieuThu, phieu.MaPhieuThu)}. Còn nợ {phieu.ConLai:N0} đồng.");
        InPhieu.XemTruoc(this, ban);
        txtSoTienThu.Clear();
        NapLai(docGia.MaDocGia);
    }

    private void tabTra_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabTra.SelectedTab == tabCongNo)
        {
            rdoCongNoDocGia.Enabled = docGia is not null;
            if (docGia is null)
            {
                rdoDanhSachNo.Checked = true;
            }

            NapCongNo();
        }
    }

    private void btnXemCongNo_Click(object? sender, EventArgs e)
    {
        NapCongNo();
    }

    private void NapCongNo()
    {
        XuLy.ThucHien(this, () =>
        {
            dgvCongNo.Columns.Clear();
            if (rdoCongNoDocGia.Checked && docGia is not null)
            {
                var bang = traSachBUS.LayCongNo(docGia.MaDocGia);
                dgvCongNo.DataSource = bang;
                DatCot("Ngay", "Ngày", "dd/MM/yyyy");
                DatCot("Loai", "Loại", null);
                DatCot("NoiDung", "Nội dung", null);
                DatCot("SoTien", "Số tiền", "N0");
                DatCot("ConLai", "Còn lại sau thu", "N0");
                lblCongNo.Text = bang.Rows.Count == 0 && docGia.TongNo == 0
                    ? $"{docGia.HoTen} không có công nợ."
                    : $"{docGia.HoTen} – tổng nợ hiện tại: {docGia.TongNo:N0} đồng.";
            }
            else
            {
                var bang = traSachBUS.LayDocGiaDangNo();
                dgvCongNo.DataSource = bang;
                DatCot("MaDocGia", "Mã độc giả", null);
                DatCot("HoTen", "Họ tên", null);
                DatCot("TongNo", "Tổng nợ", "N0");
                lblCongNo.Text = $"{bang.Rows.Count} độc giả đang nợ, sắp xếp giảm dần theo số nợ.";
            }
        });
    }

    private void DatCot(string ten, string tieuDe, string? dinhDang)
    {
        if (dgvCongNo.Columns[ten] is not { } cot)
        {
            return;
        }

        cot.HeaderText = tieuDe;
        if (dinhDang is not null)
        {
            cot.DefaultCellStyle.Format = dinhDang;
        }

        if (dinhDang == "N0")
        {
            cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    private void dgvCongNo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvCongNo.Columns[e.ColumnIndex].Name == "MaDocGia" && e.Value is int ma)
        {
            e.Value = MaHienThi.Dinh(MaHienThi.DocGia, ma);
            e.FormattingApplied = true;
        }
    }

    private void dgvDangMuon_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvDangMuon.Columns[e.ColumnIndex] == colTienPhat && e.Value is long tien && tien > 0)
        {
            e.CellStyle!.ForeColor = BangMau.Loi;
        }
    }
}
