using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhTraCuuSach : FormNen
{
    private readonly SachBUS sachBUS = new();
    private readonly bool cheDoChon;

    public ManHinhTraCuuSach()
        : this(false)
    {
    }

    public ManHinhTraCuuSach(bool cheDoChon)
    {
        this.cheDoChon = cheDoChon;
        InitializeComponent();
        TrangTri.NutChinh(btnTraCuu);
        TrangTri.BangDuLieu(dgvKetQua);
        if (cheDoChon)
        {
            MoTa = "Nhấp đúp một dòng để chọn cuốn sách";
        }
    }

    public int? MaCuonDaChon { get; private set; }

    public int? MaDauSachDaChon { get; private set; }

    private void ManHinhTraCuuSach_Load(object? sender, EventArgs e)
    {
        XuLy.ThucHien(this, () =>
        {
            cboTheLoai.DataSource = MucChon<int?>.CoTatCa(sachBUS.LayTheLoai().Select(tl => new MucChon<int?>(tl.MaTheLoai, tl.TenTheLoai)));
            cboTacGia.DataSource = MucChon<int?>.CoTatCa(sachBUS.LayTacGia().Select(tg => new MucChon<int?>(tg.MaTacGia, tg.TenTacGia)));
            cboTinhTrang.DataSource = MucChon<bool?>.CoTatCa([new(false, "Chưa có người mượn"), new(true, "Đang được mượn")]);
        });
    }

    private void btnTraCuu_Click(object? sender, EventArgs e)
    {
        int? maCuon = null;
        if (!string.IsNullOrWhiteSpace(txtMaSach.Text))
        {
            maCuon = int.TryParse(txtMaSach.Text.Trim(), out var ma) && ma > 0 ? ma : null;
            if (maCuon is null)
            {
                TrangTri.DanhDauLoi(txtMaSach, true);
                ThongBao.Loi(this, "Mã sách phải là số nguyên dương.");
                return;
            }
        }

        TrangTri.DanhDauLoi(txtMaSach, false);
        var tieuChi = new TieuChiTraCuuSach
        {
            MaCuonSach = maCuon,
            TenSach = txtTenSach.Text,
            MaTheLoai = (cboTheLoai.SelectedItem as MucChon<int?>)?.GiaTri,
            MaTacGia = (cboTacGia.SelectedItem as MucChon<int?>)?.GiaTri,
            TinhTrang = (cboTinhTrang.SelectedItem as MucChon<bool?>)?.GiaTri
        };

        XuLy.ThucHien(this, () => HienThiKetQua(sachBUS.TimSach(tieuChi)));
    }

    private void HienThiKetQua(DataTable ketQua)
    {
        ketQua.Columns.Add("STT", typeof(int));
        for (var i = 0; i < ketQua.Rows.Count; i++)
        {
            ketQua.Rows[i]["STT"] = i + 1;
        }

        dgvKetQua.DataSource = ketQua;
        if (ketQua.Rows.Count == 0)
        {
            lblSoKetQua.Text = "Không có sách phù hợp.";
            ThongBao.Loi(this, "Không có sách phù hợp với tiêu chí tra cứu.");
            return;
        }

        var soDauSach = ketQua.AsEnumerable().Select(d => d.Field<int>("MaDauSach")).Distinct().Count();
        var conChoMuon = ketQua.AsEnumerable().Count(d => !d.Field<bool>("TinhTrang"));
        lblSoKetQua.Text = $"Tìm được {ketQua.Rows.Count} cuốn ({soDauSach} đầu sách), còn {conChoMuon} cuốn cho mượn.";
    }

    private void dgvKetQua_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || dgvKetQua.Columns[e.ColumnIndex] != colTinhTrang || e.Value is not bool dangMuon)
        {
            return;
        }

        e.Value = dangMuon ? "Đang được mượn" : "Chưa có người mượn";
        e.CellStyle!.ForeColor = dangMuon ? BangMau.Loi : BangMau.HopLe;
        e.FormattingApplied = true;
    }

    private void dgvKetQua_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (!cheDoChon || e.RowIndex < 0 || dgvKetQua.Rows[e.RowIndex].DataBoundItem is not DataRowView dong)
        {
            return;
        }

        MaCuonDaChon = dong.Row.Field<int>("MaCuonSach");
        MaDauSachDaChon = dong.Row.Field<int>("MaDauSach");
        DialogResult = DialogResult.OK;
        Close();
    }
}
