using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class DanhMucBUS
{
    private readonly DauSachDAL dauSachDAL = new();
    private readonly TheLoaiDAL theLoaiDAL = new();
    private readonly TacGiaDAL tacGiaDAL = new();
    private readonly NhaCungCapDAL nhaCungCapDAL = new();
    private readonly QuyTacDauSach quyTacDauSach = new();

    public static bool DuocQuanLy(LoaiDanhMuc loai) =>
        PhienLamViec.LaVaiTro(TenVaiTro.Admin) || (loai == LoaiDanhMuc.TheLoai && PhienLamViec.LaVaiTro(TenVaiTro.QuanLy));

    public DataTable LayDanhSach(LoaiDanhMuc loai, string? tuKhoa = null)
    {
        YeuCauQuyen(loai);
        return loai switch
        {
            LoaiDanhMuc.DauSach => dauSachDAL.LayDanhSach(tuKhoa, MaHienThi.Doc(MaHienThi.DauSach, tuKhoa)),
            LoaiDanhMuc.TheLoai => theLoaiDAL.LayDanhSach(tuKhoa, MaHienThi.Doc(MaHienThi.TheLoai, tuKhoa)),
            LoaiDanhMuc.TacGia => tacGiaDAL.LayDanhSach(tuKhoa, MaHienThi.Doc(MaHienThi.TacGia, tuKhoa)),
            _ => nhaCungCapDAL.LayDanhSach(tuKhoa, MaHienThi.Doc(MaHienThi.NhaCungCap, tuKhoa))
        };
    }

    public List<TheLoaiDTO> LayTheLoai() => theLoaiDAL.LayTatCa();

    public List<TacGiaDTO> LayTacGia() => tacGiaDAL.LayTatCa();

    public string KiemTra(LoaiDanhMuc loai, object doiTuong)
    {
        return (loai, doiTuong) switch
        {
            (LoaiDanhMuc.DauSach, DauSachDTO ds) => quyTacDauSach.KiemTra(ds),
            (LoaiDanhMuc.TheLoai, TheLoaiDTO tl) => KiemTraTheLoai(tl),
            (LoaiDanhMuc.TacGia, TacGiaDTO tg) => KiemTraTen(tg.TenTacGia, "Tên tác giả", 50),
            (LoaiDanhMuc.NhaCungCap, NhaCungCapDTO ncc) => KiemTraNhaCungCap(ncc),
            _ => throw new ArgumentException("Đối tượng không thuộc danh mục.", nameof(doiTuong))
        };
    }

    public int Them(LoaiDanhMuc loai, object doiTuong)
    {
        ChuanBiGhi(loai, doiTuong);
        return doiTuong switch
        {
            DauSachDTO ds => dauSachDAL.Them(ds),
            TheLoaiDTO tl => theLoaiDAL.Them(tl),
            TacGiaDTO tg => tacGiaDAL.Them(tg),
            NhaCungCapDTO ncc => nhaCungCapDAL.Them(ncc),
            _ => throw new ArgumentException("Đối tượng không thuộc danh mục.", nameof(doiTuong))
        };
    }

    public bool CapNhat(LoaiDanhMuc loai, object doiTuong)
    {
        ChuanBiGhi(loai, doiTuong);
        return doiTuong switch
        {
            DauSachDTO ds => dauSachDAL.CapNhat(ds),
            TheLoaiDTO tl => theLoaiDAL.CapNhat(tl),
            TacGiaDTO tg => tacGiaDAL.CapNhat(tg),
            NhaCungCapDTO ncc => nhaCungCapDAL.CapNhat(ncc),
            _ => throw new ArgumentException("Đối tượng không thuộc danh mục.", nameof(doiTuong))
        };
    }

    public string KiemTraXoa(LoaiDanhMuc loai, int ma)
    {
        switch (loai)
        {
            case LoaiDanhMuc.DauSach:
                var soCuon = dauSachDAL.DemCuonSach(ma);
                return soCuon > 0 ? $"Đầu sách đang có {soCuon} cuốn sách nên không xóa được." : string.Empty;
            case LoaiDanhMuc.TheLoai:
                var soDauSach = theLoaiDAL.DemDauSach(ma);
                if (soDauSach > 0)
                {
                    return $"Thể loại đang có {soDauSach} đầu sách nên không xóa được.";
                }

                return theLoaiDAL.DemTatCa() <= 1 ? "Phải còn ít nhất một thể loại." : string.Empty;
            case LoaiDanhMuc.TacGia:
                var soDauSachTG = tacGiaDAL.DemDauSach(ma);
                return soDauSachTG > 0 ? $"Tác giả đang có {soDauSachTG} đầu sách nên không xóa được." : string.Empty;
            default:
                var soPhieu = nhaCungCapDAL.DemPhieuNhap(ma);
                return soPhieu > 0 ? $"Nhà cung cấp đã có {soPhieu} phiếu nhập nên không xóa được." : string.Empty;
        }
    }

    public bool Xoa(LoaiDanhMuc loai, int ma)
    {
        YeuCauQuyen(loai);
        var loi = KiemTraXoa(loai, ma);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        return loai switch
        {
            LoaiDanhMuc.DauSach => dauSachDAL.Xoa(ma),
            LoaiDanhMuc.TheLoai => theLoaiDAL.Xoa(ma),
            LoaiDanhMuc.TacGia => tacGiaDAL.Xoa(ma),
            _ => nhaCungCapDAL.Xoa(ma)
        };
    }

    private void ChuanBiGhi(LoaiDanhMuc loai, object doiTuong)
    {
        YeuCauQuyen(loai);
        ChuanHoa(doiTuong);
        var loi = KiemTra(loai, doiTuong);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }
    }

    private static void YeuCauQuyen(LoaiDanhMuc loai)
    {
        if (loai == LoaiDanhMuc.TheLoai)
        {
            PhanQuyen.YeuCau(TenVaiTro.Admin, TenVaiTro.QuanLy);
        }
        else
        {
            PhanQuyen.YeuCau(TenVaiTro.Admin);
        }
    }

    private string KiemTraTheLoai(TheLoaiDTO tl)
    {
        var loi = KiemTraTen(tl.TenTheLoai, "Tên thể loại", 50);
        if (loi.Length > 0)
        {
            return loi;
        }

        return theLoaiDAL.TonTaiTen(tl.TenTheLoai.Trim(), tl.MaTheLoai) ? "Tên thể loại đã có trong danh mục." : string.Empty;
    }

    private string KiemTraNhaCungCap(NhaCungCapDTO ncc)
    {
        var loi = KiemTraTen(ncc.TenNhaCungCap, "Tên nhà cung cấp", 100);
        if (loi.Length > 0)
        {
            return loi;
        }

        if (nhaCungCapDAL.TonTaiTen(ncc.TenNhaCungCap.Trim(), ncc.MaNhaCungCap))
        {
            return "Tên nhà cung cấp đã có trong danh mục.";
        }

        if ((ncc.DiaChi?.Length ?? 0) > 100)
        {
            return "Địa chỉ tối đa 100 ký tự.";
        }

        if (!string.IsNullOrWhiteSpace(ncc.DienThoai) && !KiemTraDinhDang.LaDienThoai(ncc.DienThoai))
        {
            return "Điện thoại chỉ gồm chữ số (8 đến 15 số).";
        }

        return !string.IsNullOrWhiteSpace(ncc.Email) && !KiemTraDinhDang.LaEmail(ncc.Email)
            ? "Email không đúng định dạng."
            : string.Empty;
    }

    private static string KiemTraTen(string ten, string nhan, int doDaiToiDa)
    {
        if (string.IsNullOrWhiteSpace(ten))
        {
            return $"{nhan} không được để trống.";
        }

        return ten.Trim().Length > doDaiToiDa ? $"{nhan} tối đa {doDaiToiDa} ký tự." : string.Empty;
    }

    private static void ChuanHoa(object doiTuong)
    {
        switch (doiTuong)
        {
            case DauSachDTO ds:
                ds.TenDauSach = ds.TenDauSach.Trim();
                ds.NhaXuatBan = ds.NhaXuatBan.Trim();
                break;
            case TheLoaiDTO tl:
                tl.TenTheLoai = tl.TenTheLoai.Trim();
                break;
            case TacGiaDTO tg:
                tg.TenTacGia = tg.TenTacGia.Trim();
                break;
            case NhaCungCapDTO ncc:
                ncc.TenNhaCungCap = ncc.TenNhaCungCap.Trim();
                ncc.DiaChi = string.IsNullOrWhiteSpace(ncc.DiaChi) ? null : ncc.DiaChi.Trim();
                ncc.DienThoai = string.IsNullOrWhiteSpace(ncc.DienThoai) ? null : ncc.DienThoai.Replace(" ", string.Empty);
                ncc.Email = string.IsNullOrWhiteSpace(ncc.Email) ? null : ncc.Email.Trim();
                break;
        }
    }
}
