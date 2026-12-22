using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class DocGiaBUS
{
    private readonly DocGiaDAL docGiaDAL = new();
    private readonly LoaiDocGiaDAL loaiDocGiaDAL = new();
    private readonly PhieuMuonDAL phieuMuonDAL = new();
    private readonly ThamSoBUS thamSoBUS = new();

    public List<LoaiDocGiaDTO> LayLoaiDocGia()
    {
        return loaiDocGiaDAL.LayTatCa();
    }

    public DocGiaDTO? LayTheoMa(int ma)
    {
        return docGiaDAL.LayTheoMa(ma);
    }

    public static int TinhTuoi(DateTime ngaySinh, DateTime ngayLapThe)
    {
        return KiemTraDinhDang.TinhTuoi(ngaySinh, ngayLapThe);
    }

    public DateTime TinhNgayHetHan(DateTime ngayLapThe)
    {
        return ngayLapThe.Date.AddMonths(thamSoBUS.LayGiaTri(TenThamSo.ThoiHanThe, ngayLapThe));
    }

    public (int ToiThieu, int ToiDa) LayGioiHanTuoi(DateTime ngayLapThe)
    {
        return (thamSoBUS.LayGiaTri(TenThamSo.TuoiToiThieu, ngayLapThe), thamSoBUS.LayGiaTri(TenThamSo.TuoiToiDa, ngayLapThe));
    }

    public string KiemTra(DocGiaDTO dg)
    {
        if (string.IsNullOrWhiteSpace(dg.HoTen))
        {
            return "Họ và tên không được để trống.";
        }

        if (dg.HoTen.Trim().Length > 50)
        {
            return "Họ và tên tối đa 50 ký tự.";
        }

        if (LayLoaiDocGia().All(l => l.MaLoaiDocGia != dg.MaLoaiDocGia))
        {
            return "Loại độc giả không có trong danh mục.";
        }

        if (string.IsNullOrWhiteSpace(dg.DiaChi))
        {
            return "Địa chỉ không được để trống.";
        }

        if (dg.DiaChi.Trim().Length > 100)
        {
            return "Địa chỉ tối đa 100 ký tự.";
        }

        if (!KiemTraDinhDang.LaEmail(dg.Email) || dg.Email.Trim().Length > 100)
        {
            return "Email không đúng định dạng.";
        }

        if (dg.NgayLapThe.Date > DateTime.Today)
        {
            return "Ngày lập thẻ không được sau hôm nay.";
        }

        if (dg.NgaySinh.Date >= dg.NgayLapThe.Date)
        {
            return "Ngày sinh phải trước ngày lập thẻ.";
        }

        var tuoi = TinhTuoi(dg.NgaySinh, dg.NgayLapThe);
        var (toiThieu, toiDa) = LayGioiHanTuoi(dg.NgayLapThe);
        return tuoi < toiThieu || tuoi > toiDa
            ? $"Độc giả không đủ điều kiện: {tuoi} tuổi, giới hạn {toiThieu}–{toiDa} tuổi."
            : string.Empty;
    }

    public int LapThe(DocGiaDTO dg)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        ChuanHoa(dg);
        DamBaoHopLe(dg);
        return docGiaDAL.Them(dg);
    }

    public bool CapNhat(DocGiaDTO dg)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var hienTai = docGiaDAL.LayTheoMa(dg.MaDocGia) ?? throw new NghiepVuException("Độc giả không còn tồn tại.");
        if (!hienTai.TrangThai)
        {
            throw new NghiepVuException("Thẻ đã bị hủy nên không sửa được.");
        }

        ChuanHoa(dg);
        DamBaoHopLe(dg);
        return docGiaDAL.CapNhat(dg);
    }

    public string KiemTraHuyThe(int ma)
    {
        var dg = docGiaDAL.LayTheoMa(ma) ?? throw new NghiepVuException("Độc giả không còn tồn tại.");
        if (!dg.TrangThai)
        {
            return "Thẻ đã bị hủy trước đó.";
        }

        var dangMuon = phieuMuonDAL.DemSachDangMuon(ma);
        if (dangMuon > 0 || dg.TongNo > 0)
        {
            return $"Không hủy được thẻ: độc giả còn {dangMuon} cuốn chưa trả và nợ {dg.TongNo:N0} đồng.";
        }

        return string.Empty;
    }

    public bool HuyThe(int ma)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var loi = KiemTraHuyThe(ma);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        return docGiaDAL.CoGiaoDich(ma) ? docGiaDAL.DoiTrangThai(ma, false) : docGiaDAL.Xoa(ma);
    }

    public DataTable Tim(TieuChiDocGia tieuChi)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var bang = docGiaDAL.Tim(tieuChi);
        bang.Columns.Add("TinhTrangThe", typeof(TinhTrangThe));
        foreach (DataRow dong in bang.Rows)
        {
            dong["TinhTrangThe"] = XacDinhTinhTrang(dong.Field<bool>("TrangThai"), dong.Field<DateTime>("NgayLapThe"), dong.Field<DateTime>("NgayHetHan"), DateTime.Today);
        }

        if (tieuChi.TinhTrang is { } tinhTrang)
        {
            foreach (var dong in bang.Rows.Cast<DataRow>().Where(d => d.Field<TinhTrangThe>("TinhTrangThe") != tinhTrang).ToList())
            {
                bang.Rows.Remove(dong);
            }
        }

        bang.AcceptChanges();
        return bang;
    }

    public static TinhTrangThe XacDinhTinhTrang(bool trangThai, DateTime ngayLapThe, DateTime ngayHetHan, DateTime ngay)
    {
        if (!trangThai)
        {
            return TinhTrangThe.DaHuy;
        }

        return ngay.Date >= ngayLapThe.Date && ngay.Date <= ngayHetHan.Date ? TinhTrangThe.ConHan : TinhTrangThe.HetHan;
    }

    private void DamBaoHopLe(DocGiaDTO dg)
    {
        var loi = KiemTra(dg);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }
    }

    private static void ChuanHoa(DocGiaDTO dg)
    {
        dg.HoTen = dg.HoTen.Trim();
        dg.DiaChi = dg.DiaChi.Trim();
        dg.Email = dg.Email.Trim();
        dg.NgaySinh = dg.NgaySinh.Date;
        dg.NgayLapThe = dg.NgayLapThe.Date;
    }
}
