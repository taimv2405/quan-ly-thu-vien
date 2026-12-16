using System.Data;
using QuanLyThuVien.BUS;
using QuanLyThuVien.DTO;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI.Forms;

public partial class ManHinhDanhMuc : FormNen
{
    private readonly DanhMucBUS danhMucBUS = new();
    private readonly LoaiDanhMuc? chiThe;
    private readonly Dictionary<TabPage, LoaiDanhMuc> loaiTheoThe;
    private int? maDangChon;
    private bool dangNap;

    public ManHinhDanhMuc()
        : this(null)
    {
    }

    public ManHinhDanhMuc(LoaiDanhMuc? chiThe)
    {
        this.chiThe = chiThe;
        InitializeComponent();
        TrangTri.NutChinh(btnThem);
        TrangTri.NutPhu(btnSua);
        TrangTri.NutPhu(btnXoa);
        TrangTri.BangDuLieu(dgvDanhMuc);
        TrangTri.TheChon(tabDanhMuc);
        nudNamXuatBan.Maximum = DateTime.Today.Year;
        nudNamXuatBan.Value = DateTime.Today.Year;
        loaiTheoThe = new()
        {
            [tabDauSach] = LoaiDanhMuc.DauSach,
            [tabTheLoai] = LoaiDanhMuc.TheLoai,
            [tabTacGia] = LoaiDanhMuc.TacGia,
            [tabNhaCungCap] = LoaiDanhMuc.NhaCungCap
        };
    }

    public LoaiDanhMuc? ChiThe => chiThe;

    private LoaiDanhMuc LoaiHienTai => loaiTheoThe[tabDanhMuc.SelectedTab!];

    private void ManHinhDanhMuc_Load(object? sender, EventArgs e)
    {
        foreach (var (the, loai) in loaiTheoThe)
        {
            if ((chiThe is not null && chiThe != loai) || !DanhMucBUS.DuocQuanLy(loai))
            {
                tabDanhMuc.TabPages.Remove(the);
            }
        }

        if (tabDanhMuc.TabCount == 0)
        {
            ThongBao.Loi(this, "Tài khoản của bạn không có quyền quản lý danh mục sách.");
            Close();
            return;
        }

        XuLy.ThucHien(this, () =>
        {
            cboTheLoai.DataSource = danhMucBUS.LayTheLoai().Select(t => new MucChon<int>(t.MaTheLoai, t.TenTheLoai)).ToList();
            cboTacGia.DataSource = danhMucBUS.LayTacGia().Select(t => new MucChon<int>(t.MaTacGia, t.TenTacGia)).ToList();
        });
        DoiThe();
    }

    private void tabDanhMuc_SelectedIndexChanged(object? sender, EventArgs e)
    {
        DoiThe();
    }

    private void DoiThe()
    {
        if (tabDanhMuc.SelectedTab is null)
        {
            return;
        }

        var loai = LoaiHienTai;
        pnlDauSach.Visible = loai == LoaiDanhMuc.DauSach;
        pnlNhaCungCap.Visible = loai == LoaiDanhMuc.NhaCungCap;
        lblTen.Text = loai switch
        {
            LoaiDanhMuc.DauSach => "Tên sách *",
            LoaiDanhMuc.TheLoai => "Tên thể loại *",
            LoaiDanhMuc.TacGia => "Tên tác giả *",
            _ => "Tên nhà cung cấp *"
        };
        txtTen.MaxLength = loai is LoaiDanhMuc.DauSach or LoaiDanhMuc.NhaCungCap ? 100 : 50;
        lblGhiChu.Text = loai switch
        {
            LoaiDanhMuc.DauSach => "Đầu sách thường được tạo khi nhập sách. Đầu sách đã có cuốn thì không xóa được.",
            LoaiDanhMuc.TheLoai => "Thể loại có đầu sách thì không xóa được; phải còn ít nhất một thể loại.",
            LoaiDanhMuc.TacGia => "Tác giả có đầu sách thì không xóa được.",
            _ => "Nhà cung cấp đã có phiếu nhập thì không xóa được."
        };
        TaoCot(loai);
        LamMoiForm();
        txtTimKiem.Clear();
        NapDanhSach(null);
    }

    private void TaoCot(LoaiDanhMuc loai)
    {
        dgvDanhMuc.DataSource = null;
        dgvDanhMuc.Columns.Clear();
        var (cotMa, tenCot) = loai switch
        {
            LoaiDanhMuc.DauSach => ("MaDauSach", "TenDauSach"),
            LoaiDanhMuc.TheLoai => ("MaTheLoai", "TenTheLoai"),
            LoaiDanhMuc.TacGia => ("MaTacGia", "TenTacGia"),
            _ => ("MaNhaCungCap", "TenNhaCungCap")
        };
        ThemCot(cotMa, "Mã", 50);
        ThemCot(tenCot, loai == LoaiDanhMuc.DauSach ? "Tên sách" : lblTen.Text.TrimEnd(' ', '*'), 170);
        switch (loai)
        {
            case LoaiDanhMuc.DauSach:
                ThemCot("TenTheLoai", "Thể loại", 70);
                ThemCot("TenTacGia", "Tác giả", 110);
                ThemCot("NamXuatBan", "Năm XB", 50);
                ThemCot("NhaXuatBan", "Nhà xuất bản", 100);
                ThemCot("SoThamChieu", "Số cuốn", 50);
                break;
            case LoaiDanhMuc.NhaCungCap:
                ThemCot("DiaChi", "Địa chỉ", 130);
                ThemCot("DienThoai", "Điện thoại", 80);
                ThemCot("Email", "Email", 110);
                ThemCot("SoThamChieu", "Số phiếu nhập", 60);
                break;
            default:
                ThemCot("SoThamChieu", "Số đầu sách", 60);
                break;
        }
    }

    private void ThemCot(string tenDuLieu, string tieuDe, float doRong)
    {
        dgvDanhMuc.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = tenDuLieu,
            Name = "col" + tenDuLieu,
            HeaderText = tieuDe,
            FillWeight = doRong
        });
    }

    private string CotMa => dgvDanhMuc.Columns[0].DataPropertyName;

    private void NapDanhSach(int? chonMa)
    {
        var loai = LoaiHienTai;
        XuLy.ThucHien(this, () =>
        {
            dangNap = true;
            try
            {
                dgvDanhMuc.DataSource = danhMucBUS.LayDanhSach(loai, txtTimKiem.Text);
                dgvDanhMuc.ClearSelection();
                dgvDanhMuc.CurrentCell = null;
            }
            finally
            {
                dangNap = false;
            }

            maDangChon = null;
            if (chonMa is not null)
            {
                foreach (DataGridViewRow dong in dgvDanhMuc.Rows)
                {
                    if (dong.DataBoundItem is DataRowView v && v.Row.Field<int>(CotMa) == chonMa)
                    {
                        dgvDanhMuc.CurrentCell = dong.Cells[0];
                        dong.Selected = true;
                        dgvDanhMuc_SelectionChanged(null, EventArgs.Empty);
                        break;
                    }
                }
            }

            btnSua.Enabled = maDangChon is not null;
            btnXoa.Enabled = maDangChon is not null;
        });
    }

    private object DocForm()
    {
        var ma = maDangChon ?? 0;
        return LoaiHienTai switch
        {
            LoaiDanhMuc.DauSach => new DauSachDTO
            {
                MaDauSach = ma,
                TenDauSach = txtTen.Text,
                MaTheLoai = (cboTheLoai.SelectedItem as MucChon<int>)?.GiaTri ?? 0,
                MaTacGia = (cboTacGia.SelectedItem as MucChon<int>)?.GiaTri ?? 0,
                NamXuatBan = (int)nudNamXuatBan.Value,
                NhaXuatBan = txtNhaXuatBan.Text
            },
            LoaiDanhMuc.TheLoai => new TheLoaiDTO { MaTheLoai = ma, TenTheLoai = txtTen.Text },
            LoaiDanhMuc.TacGia => new TacGiaDTO { MaTacGia = ma, TenTacGia = txtTen.Text },
            _ => new NhaCungCapDTO
            {
                MaNhaCungCap = ma,
                TenNhaCungCap = txtTen.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtDienThoai.Text,
                Email = txtEmail.Text
            }
        };
    }

    private void LamMoiForm()
    {
        maDangChon = null;
        txtTen.Clear();
        txtNhaXuatBan.Clear();
        txtDiaChi.Clear();
        txtDienThoai.Clear();
        txtEmail.Clear();
        nudNamXuatBan.Value = DateTime.Today.Year;
        TrangTri.DanhDauLoi(txtTen, false);
    }

    private void btnThem_Click(object? sender, EventArgs e)
    {
        maDangChon = null;
        Luu(laThem: true);
    }

    private void btnSua_Click(object? sender, EventArgs e)
    {
        if (maDangChon is not null)
        {
            Luu(laThem: false);
        }
    }

    private void Luu(bool laThem)
    {
        var loai = LoaiHienTai;
        var doiTuong = DocForm();
        var loi = string.Empty;
        if (!XuLy.ThucHien(this, () => loi = danhMucBUS.KiemTra(loai, doiTuong)))
        {
            return;
        }

        TrangTri.DanhDauLoi(txtTen, loi.StartsWith("Tên", StringComparison.Ordinal) || loi.StartsWith("Đầu sách đã có", StringComparison.Ordinal));
        if (loi.Length > 0)
        {
            ThongBao.Loi(this, loi);
            return;
        }

        var ma = maDangChon ?? 0;
        var thanhCong = laThem
            ? XuLy.ThucHien(this, () => ma = danhMucBUS.Them(loai, doiTuong))
            : XuLy.ThucHien(this, () => danhMucBUS.CapNhat(loai, doiTuong));
        if (thanhCong)
        {
            lblGhiChu.Text = laThem ? $"Đã thêm \"{txtTen.Text.Trim()}\"." : $"Đã lưu thay đổi \"{txtTen.Text.Trim()}\".";
            NapDanhSach(ma);
        }
    }

    private void btnXoa_Click(object? sender, EventArgs e)
    {
        if (maDangChon is not { } ma)
        {
            return;
        }

        var loai = LoaiHienTai;
        var loi = string.Empty;
        if (!XuLy.ThucHien(this, () => loi = danhMucBUS.KiemTraXoa(loai, ma)))
        {
            return;
        }

        if (loi.Length > 0)
        {
            ThongBao.Loi(this, loi);
            return;
        }

        var ten = txtTen.Text.Trim();
        if (ThongBao.XacNhan(this, $"Xóa \"{ten}\" khỏi danh mục?") && XuLy.ThucHien(this, () => danhMucBUS.Xoa(loai, ma)))
        {
            lblGhiChu.Text = $"Đã xóa \"{ten}\".";
            LamMoiForm();
            NapDanhSach(null);
        }
    }

    private void txtTimKiem_TextChanged(object? sender, EventArgs e)
    {
        NapDanhSach(maDangChon);
    }

    private void dgvDanhMuc_SelectionChanged(object? sender, EventArgs e)
    {
        if (dangNap || dgvDanhMuc.CurrentRow?.DataBoundItem is not DataRowView v || !dgvDanhMuc.CurrentRow.Selected)
        {
            return;
        }

        var dong = v.Row;
        maDangChon = dong.Field<int>(CotMa);
        txtTen.Text = Convert.ToString(dong[dgvDanhMuc.Columns[1].DataPropertyName]);
        switch (LoaiHienTai)
        {
            case LoaiDanhMuc.DauSach:
                Chon(cboTheLoai, dong.Field<int>("MaTheLoai"));
                Chon(cboTacGia, dong.Field<int>("MaTacGia"));
                nudNamXuatBan.Value = Math.Clamp(dong.Field<int>("NamXuatBan"), (int)nudNamXuatBan.Minimum, (int)nudNamXuatBan.Maximum);
                txtNhaXuatBan.Text = dong.Field<string>("NhaXuatBan");
                break;
            case LoaiDanhMuc.NhaCungCap:
                txtDiaChi.Text = dong.Field<string?>("DiaChi");
                txtDienThoai.Text = dong.Field<string?>("DienThoai");
                txtEmail.Text = dong.Field<string?>("Email");
                break;
        }

        btnSua.Enabled = true;
        btnXoa.Enabled = true;
    }

    private static void Chon(ComboBox hop, int ma)
    {
        hop.SelectedItem = hop.Items.OfType<MucChon<int>>().FirstOrDefault(m => m.GiaTri == ma);
    }

    private void dgvDanhMuc_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 0 || e.Value is not int ma)
        {
            return;
        }

        e.Value = MaHienThi.Dinh(LoaiHienTai switch
        {
            LoaiDanhMuc.DauSach => MaHienThi.DauSach,
            LoaiDanhMuc.TheLoai => MaHienThi.TheLoai,
            LoaiDanhMuc.TacGia => MaHienThi.TacGia,
            _ => MaHienThi.NhaCungCap
        }, ma);
        e.FormattingApplied = true;
    }
}
