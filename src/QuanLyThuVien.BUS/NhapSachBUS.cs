using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class NhapSachBUS
{
    private readonly PhieuNhapDAL phieuNhapDAL = new();
    private readonly CuonSachDAL cuonSachDAL = new();
    private readonly DauSachDAL dauSachDAL = new();
    private readonly NhaCungCapDAL nhaCungCapDAL = new();
    private readonly TheLoaiDAL theLoaiDAL = new();
    private readonly TacGiaDAL tacGiaDAL = new();
    private readonly QuyTacDauSach quyTacDauSach = new();
    private readonly ThamSoBUS thamSoBUS = new();

    public List<NhaCungCapDTO> LayNhaCungCap() => nhaCungCapDAL.LayTatCa();

    public List<TheLoaiDTO> LayTheLoai() => theLoaiDAL.LayTatCa();

    public List<TacGiaDTO> LayTacGia() => tacGiaDAL.LayTatCa();

    public DataTable TimDauSach(string? tuKhoa)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        return dauSachDAL.Tim(tuKhoa);
    }

    public string KiemTraDauSach(DauSachDTO ds, DateTime ngayNhap)
    {
        var loi = quyTacDauSach.KiemTra(ds);
        return loi.Length > 0
            ? loi
            : QuyTacDauSach.KiemTraNamXuatBan(ds.NamXuatBan, ngayNhap, thamSoBUS.LayGiaTri(TenThamSo.KhoangCachNamXuatBan, ngayNhap));
    }

    public int TaoDauSach(DauSachDTO ds, DateTime ngayNhap)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        ds.TenDauSach = ds.TenDauSach.Trim();
        ds.NhaXuatBan = ds.NhaXuatBan.Trim();
        var loi = KiemTraDauSach(ds, ngayNhap);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        return dauSachDAL.Them(ds);
    }

    public string KiemTraThongTinChung(PhieuNhapDayDuDTO phieu)
    {
        if (phieu.PhieuNhap.NgayNhap.Date > DateTime.Today)
        {
            return "Ngày nhập không được sau hôm nay.";
        }

        if (nhaCungCapDAL.LayTatCa().All(n => n.MaNhaCungCap != phieu.PhieuNhap.MaNhaCungCap))
        {
            return "Vui lòng chọn nhà cung cấp.";
        }

        return phieu.ChiTiet.Count == 0 ? "Phiếu nhập phải có ít nhất một đầu sách." : string.Empty;
    }

    public List<string> KiemTraPhieu(PhieuNhapDayDuDTO phieu)
    {
        var ngayNhap = phieu.PhieuNhap.NgayNhap.Date;
        var khoangCach = thamSoBUS.LayGiaTri(TenThamSo.KhoangCachNamXuatBan, ngayNhap);
        var daCo = new HashSet<int>();
        var ketQua = new List<string>();
        foreach (var ct in phieu.ChiTiet)
        {
            var ds = dauSachDAL.LayTheoMa(ct.MaDauSach);
            string loi;
            if (ds is null)
            {
                loi = "Đầu sách không còn trong danh mục.";
            }
            else if (!daCo.Add(ct.MaDauSach))
            {
                loi = "Trùng đầu sách với dòng khác.";
            }
            else if (ct.SoLuong <= 0)
            {
                loi = "Số lượng phải là số nguyên dương.";
            }
            else if (ct.TriGia < 0)
            {
                loi = "Trị giá không được âm.";
            }
            else
            {
                loi = QuyTacDauSach.KiemTraNamXuatBan(ds.NamXuatBan, ngayNhap, khoangCach);
            }

            ketQua.Add(loi);
        }

        return ketQua;
    }

    public List<int> NhapSach(PhieuNhapDayDuDTO phieu)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        phieu.PhieuNhap.NgayNhap = phieu.PhieuNhap.NgayNhap.Date;
        var loi = KiemTraThongTinChung(phieu);
        if (loi.Length == 0)
        {
            loi = KiemTraPhieu(phieu).Select((l, i) => l.Length > 0 ? $"Dòng {i + 1}: {l}" : l).FirstOrDefault(l => l.Length > 0) ?? string.Empty;
        }

        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        phieu.PhieuNhap.MaNhanVien = PhienLamViec.MaNhanVien;
        var maCuon = new List<int>();
        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            var maPhieu = phieuNhapDAL.Them(phieu.PhieuNhap, tran);
            phieu.PhieuNhap.MaPhieuNhap = maPhieu;
            foreach (var ct in phieu.ChiTiet)
            {
                ct.MaPhieuNhap = maPhieu;
                phieuNhapDAL.ThemChiTiet(ct, tran);
                for (var i = 0; i < ct.SoLuong; i++)
                {
                    maCuon.Add(cuonSachDAL.Them(new CuonSachDTO { MaDauSach = ct.MaDauSach, MaPhieuNhap = maPhieu, TinhTrang = false }, tran));
                }
            }

            thanhCong = true;
            return maCuon;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }

    public DataTable TimPhieuNhap(DateTime? tuNgay, DateTime? denNgay, int? maNhaCungCap)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        if (tuNgay > denNgay)
        {
            throw new NghiepVuException("Từ ngày phải trước hoặc bằng đến ngày.");
        }

        return phieuNhapDAL.Tim(tuNgay, denNgay, maNhaCungCap);
    }

    public DataTable LayChiTietPhieu(int maPhieuNhap) => phieuNhapDAL.LayChiTiet(maPhieuNhap);

    public DataTable LayMaCuon(int maPhieuNhap) => phieuNhapDAL.LayMaCuon(maPhieuNhap);
}
