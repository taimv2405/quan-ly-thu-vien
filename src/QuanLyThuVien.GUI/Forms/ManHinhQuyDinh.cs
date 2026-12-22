using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhQuyDinh : FormNen
{
    private readonly ThamSoBUS thamSoBUS = new();
    private readonly Dictionary<string, (NumericUpDown O, string Ten)> oNhap;
    private Dictionary<string, int> hienHanh = [];
    private bool dangNap;

    public ManHinhQuyDinh()
    {
        InitializeComponent();
        TrangTri.NutChinh(btnLuu);
        TrangTri.NutPhu(btnHuy);
        TrangTri.BangDuLieu(dgvSoSanh);
        oNhap = new()
        {
            [TenThamSo.TuoiToiThieu] = (nudTuoiToiThieu, "Tuổi tối thiểu"),
            [TenThamSo.TuoiToiDa] = (nudTuoiToiDa, "Tuổi tối đa"),
            [TenThamSo.ThoiHanThe] = (nudThoiHanThe, "Thời hạn thẻ (tháng)"),
            [TenThamSo.KhoangCachNamXuatBan] = (nudKhoangCachNamXB, "Khoảng cách năm xuất bản"),
            [TenThamSo.SoSachMuonToiDa] = (nudSoSachMuonToiDa, "Số sách mượn tối đa"),
            [TenThamSo.SoNgayMuonToiDa] = (nudSoNgayMuonToiDa, "Số ngày mượn tối đa")
        };
    }

    private void ManHinhQuyDinh_Load(object? sender, EventArgs e)
    {
        NapGiaTri();
    }

    private void NapGiaTri()
    {
        XuLy.ThucHien(this, () =>
        {
            hienHanh = thamSoBUS.LayGiaTriHienHanh();
            dangNap = true;
            try
            {
                foreach (var (ten, (o, _)) in oNhap)
                {
                    o.Value = Math.Clamp(hienHanh[ten], (int)o.Minimum, (int)o.Maximum);
                }
            }
            finally
            {
                dangNap = false;
            }

            CapNhatSoSanh();
        });
    }

    private Dictionary<string, int> GiaTriMoi() => oNhap.ToDictionary(p => p.Key, p => (int)p.Value.O.Value);

    private string CapNhatSoSanh()
    {
        var moi = GiaTriMoi();
        dgvSoSanh.Rows.Clear();
        foreach (var (ten, (_, nhan)) in oNhap)
        {
            if (hienHanh.TryGetValue(ten, out var cu) && cu != moi[ten])
            {
                dgvSoSanh.Rows.Add(nhan, cu, moi[ten]);
            }
        }

        var (loi, thamSoSai) = thamSoBUS.KiemTraChiTiet(moi);
        foreach (var (ten, (o, _)) in oNhap)
        {
            TrangTri.DanhDauLoi(o, ten == thamSoSai);
        }

        lblGhiChu.Text = loi.Length > 0 ? loi : "Quy định mới áp dụng cho các lần lập thẻ, nhập sách, cho mượn tiếp theo.";
        lblGhiChu.ForeColor = loi.Length > 0 ? BangMau.Loi : BangMau.XanhDam;
        btnLuu.Enabled = loi.Length == 0 && dgvSoSanh.Rows.Count > 0;
        return loi;
    }

    private void GiaTri_ValueChanged(object? sender, EventArgs e)
    {
        if (!dangNap)
        {
            CapNhatSoSanh();
        }
    }

    private void btnLuu_Click(object? sender, EventArgs e)
    {
        var loi = CapNhatSoSanh();
        if (loi.Length > 0)
        {
            ThongBao.Loi(this, loi);
            return;
        }

        var bangSoSanh = string.Join("\n", dgvSoSanh.Rows.Cast<DataGridViewRow>().Select(d => $"• {d.Cells[0].Value}: {d.Cells[1].Value} → {d.Cells[2].Value}"));
        if (!ThongBao.XacNhan(this, "Lưu các quy định mới?\n\n" + bangSoSanh))
        {
            return;
        }

        var moi = GiaTriMoi();
        if (XuLy.ThucHien(this, () => thamSoBUS.CapNhat(moi)))
        {
            ThongBao.ThanhCong(this, "Đã lưu quy định mới. Quy định áp dụng cho các lần lập thẻ, nhập sách, cho mượn tiếp theo.");
            NapGiaTri();
        }
    }

    private void btnHuy_Click(object? sender, EventArgs e)
    {
        NapGiaTri();
    }

    private void lnkTheLoai_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var manHinh = new ManHinhDanhMuc(LoaiDanhMuc.TheLoai);
        manHinh.ShowDialog(this);
    }
}
