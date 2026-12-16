using QuanLyThuVien.BUS;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhBaoCao : FormNen
{
    private readonly BaoCaoBUS baoCaoBUS = new();
    private KetQuaBaoCao? ketQua;

    public ManHinhBaoCao()
    {
        InitializeComponent();
        TrangTri.TheChon(tabLoaiBaoCao);
        tabLoaiBaoCao.ItemSize = new Size(200, 28);
        TrangTri.NutChinh(btnLapBaoCao);
        TrangTri.NutChinh(btnXuatExcel);
        TrangTri.NutPhu(btnDong);
        TrangTri.BangDuLieu(dgvBaoCao);
        cboThang.DataSource = Enumerable.Range(1, 12).Select(t => new MucChon<int>(t, t.ToString("00"))).ToList();
        cboThang.SelectedIndex = DateTime.Today.Month - 1;
        nudNam.Maximum = DateTime.Today.Year;
        nudNam.Value = DateTime.Today.Year;
        dtpNgay.MaxDate = DateTime.Today;
        dtpNgay.Value = DateTime.Today;
        DoiLoai();
    }

    private bool LaBaoCaoTheLoai => tabLoaiBaoCao.SelectedTab == tabTheLoai;

    private void tabLoaiBaoCao_SelectedIndexChanged(object? sender, EventArgs e)
    {
        DoiLoai();
    }

    private void DoiLoai()
    {
        cboThang.Enabled = LaBaoCaoTheLoai;
        nudNam.Enabled = LaBaoCaoTheLoai;
        dtpNgay.Enabled = !LaBaoCaoTheLoai;
        HienThi(null);
    }

    private void HienThi(KetQuaBaoCao? baoCao)
    {
        ketQua = baoCao;
        dgvBaoCao.DataSource = baoCao?.Bang;
        lblTong.Text = baoCao?.TongKet ?? string.Empty;
        lblKy.Text = baoCao is null ? string.Empty : $"{baoCao.TieuDe} – {baoCao.KyBaoCao}";
        btnXuatExcel.Enabled = baoCao is not null;
        if (baoCao is null)
        {
            return;
        }

        foreach (DataGridViewColumn cot in dgvBaoCao.Columns)
        {
            cot.FillWeight = cot.Name is "STT" ? 30 : cot.Name.StartsWith("Tên", StringComparison.Ordinal) ? 200 : 80;
            if (cot.ValueType == typeof(DateTime))
            {
                cot.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
            else if (cot.ValueType == typeof(decimal))
            {
                cot.DefaultCellStyle.Format = "0.00'%'";
            }

            if (cot.ValueType != typeof(string))
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }
    }

    private void btnLapBaoCao_Click(object? sender, EventArgs e)
    {
        KetQuaBaoCao? baoCao = null;
        var thang = (cboThang.SelectedItem as MucChon<int>)?.GiaTri ?? 0;
        var nam = (int)nudNam.Value;
        var ngay = dtpNgay.Value.Date;
        if (!XuLy.ThucHien(this, () => baoCao = LaBaoCaoTheLoai ? baoCaoBUS.LapBCTheLoai(thang, nam) : baoCaoBUS.LapBCTraTre(ngay)))
        {
            return;
        }

        HienThi(baoCao);
        if (baoCao!.Bang.Rows.Count == 0)
        {
            ThongBao.ThanhCong(this, "Không có sách trả trễ tại ngày đã chọn. Báo cáo rỗng đã được lưu.");
        }
    }

    private void btnXuatExcel_Click(object? sender, EventArgs e)
    {
        if (ketQua is null)
        {
            return;
        }

        using var hopThoai = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = (LaBaoCaoTheLoai ? "BaoCaoMuonTheoTheLoai_" : "BaoCaoSachTraTre_") + ketQua.KyBaoCao.Replace("/", "-").Replace(" ", "_") + ".xlsx"
        };
        if (hopThoai.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var baoCao = ketQua;
        if (XuLy.ThucHien(this, () => baoCaoBUS.XuatExcel(baoCao, hopThoai.FileName)))
        {
            ThongBao.ThanhCong(this, "Đã xuất báo cáo ra tệp:\n" + hopThoai.FileName);
        }
    }

    private void btnDong_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
