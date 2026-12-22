using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class TraSachBUS
{
    public const long TienPhatMoiNgay = 1000;

    private readonly PhieuMuonDAL phieuMuonDAL = new();
    private readonly PhieuTraDAL phieuTraDAL = new();
    private readonly PhieuThuDAL phieuThuDAL = new();
    private readonly DocGiaDAL docGiaDAL = new();
    private readonly CuonSachDAL cuonSachDAL = new();

    public DocGiaDTO LayDocGia(int maDG)
    {
        return docGiaDAL.LayTheoMa(maDG) ?? throw new NghiepVuException($"Không tìm thấy độc giả {MaHienThi.Dinh(MaHienThi.DocGia, maDG)}.");
    }

    public int? TimDocGiaTheoCuon(int maCuon)
    {
        return phieuMuonDAL.TimDocGiaDangMuonCuon(maCuon);
    }

    public List<LuotTraDTO> LayCuonDangMuon(int maDG)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        return phieuMuonDAL.LaySachDangMuon(maDG).Rows.Cast<DataRow>().Select(d => new LuotTraDTO
        {
            MaCTPhieuMuon = d.Field<int>("MaCTPhieuMuon"),
            MaCuonSach = d.Field<int>("MaCuonSach"),
            TenDauSach = d.Field<string>("TenDauSach")!,
            NgayMuon = d.Field<DateTime>("NgayMuon"),
            HanTra = d.Field<DateTime>("HanTra")
        }).ToList();
    }

    public static void TinhTienPhat(IEnumerable<LuotTraDTO> dsLuotMuon, DateTime ngayTra)
    {
        foreach (var luot in dsLuotMuon)
        {
            luot.SoNgayMuon = Math.Max(0, (ngayTra.Date - luot.NgayMuon.Date).Days);
            luot.SoNgayTre = Math.Max(0, (ngayTra.Date - luot.HanTra.Date).Days);
            luot.TienPhat = luot.SoNgayTre * TienPhatMoiNgay;
        }
    }

    public int NhanTra(PhieuTraDayDuDTO phieu)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var ngayTra = phieu.PhieuTra.NgayTra.Date;
        if (ngayTra > DateTime.Today)
        {
            throw new NghiepVuException("Ngày trả không được sau hôm nay.");
        }

        if (phieu.LuotTra.Count == 0)
        {
            throw new NghiepVuException("Chưa chọn cuốn sách nào để trả.");
        }

        var maDG = phieu.PhieuTra.MaDocGia;
        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            var dangMuon = phieuMuonDAL.LaySachDangMuon(maDG, tran).Rows.Cast<DataRow>()
                .ToDictionary(d => d.Field<int>("MaCTPhieuMuon"));
            var luotTra = new List<LuotTraDTO>();
            foreach (var maLuot in phieu.LuotTra.Select(l => l.MaCTPhieuMuon).Distinct())
            {
                if (!dangMuon.TryGetValue(maLuot, out var dong))
                {
                    throw new NghiepVuException("Có cuốn không còn trong danh sách đang mượn của độc giả; vui lòng tải lại.");
                }

                var luot = new LuotTraDTO
                {
                    MaCTPhieuMuon = maLuot,
                    MaCuonSach = dong.Field<int>("MaCuonSach"),
                    TenDauSach = dong.Field<string>("TenDauSach")!,
                    NgayMuon = dong.Field<DateTime>("NgayMuon"),
                    HanTra = dong.Field<DateTime>("HanTra")
                };
                if (ngayTra < luot.NgayMuon.Date)
                {
                    throw new NghiepVuException($"Ngày trả trước ngày mượn của cuốn {luot.MaCuonSach} ({luot.NgayMuon:dd/MM/yyyy}).");
                }

                luotTra.Add(luot);
            }

            TinhTienPhat(luotTra, ngayTra);
            var tienPhat = luotTra.Sum(l => l.TienPhat);
            var tongNo = docGiaDAL.CapNhatTongNo(maDG, tienPhat, tran) ?? throw new NghiepVuException("Không cập nhật được tổng nợ.");
            phieu.PhieuTra.NgayTra = ngayTra;
            phieu.PhieuTra.TienPhatKyNay = tienPhat;
            phieu.PhieuTra.TongNo = tongNo;
            phieu.PhieuTra.MaNhanVien = PhienLamViec.MaNhanVien;
            var maPhieu = phieuTraDAL.Them(phieu.PhieuTra, tran);
            foreach (var luot in luotTra)
            {
                phieuTraDAL.ThemChiTiet(new CTPhieuTraDTO { MaCTPhieuMuon = luot.MaCTPhieuMuon, MaPhieuTra = maPhieu, SoNgayMuon = luot.SoNgayMuon, TienPhat = luot.TienPhat }, tran);
                cuonSachDAL.CapNhatTinhTrang(luot.MaCuonSach, false, tran);
            }

            phieu.PhieuTra.MaPhieuTra = maPhieu;
            phieu.LuotTra = luotTra;
            thanhCong = true;
            return maPhieu;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }

    public static string KiemTraSoTien(long soTien, long tongNo)
    {
        if (tongNo <= 0)
        {
            return "Độc giả không còn nợ.";
        }

        if (soTien <= 0)
        {
            return "Số tiền thu phải lớn hơn 0.";
        }

        return soTien > tongNo ? $"Số tiền thu vượt quá số tiền đang nợ ({tongNo:N0} đồng)." : string.Empty;
    }

    public int LapPhieuThu(PhieuThuDTO phieu)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            var docGia = docGiaDAL.LayTheoMa(phieu.MaDocGia, tran) ?? throw new NghiepVuException("Độc giả không còn tồn tại.");
            var loi = KiemTraSoTien(phieu.SoTienThu, docGia.TongNo);
            if (loi.Length > 0)
            {
                throw new NghiepVuException(loi);
            }

            var conLai = docGiaDAL.CapNhatTongNo(phieu.MaDocGia, -phieu.SoTienThu, tran)
                ?? throw new NghiepVuException("Số tiền thu vượt quá số tiền đang nợ.");
            phieu.NgayThu = DateTime.Today;
            phieu.TongNo = conLai + phieu.SoTienThu;
            phieu.ConLai = conLai;
            phieu.MaNhanVien = PhienLamViec.MaNhanVien;
            phieu.MaPhieuThu = phieuThuDAL.Them(phieu, tran);
            thanhCong = true;
            return phieu.MaPhieuThu;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }

    public DataTable LayCongNo(int maDG)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var bang = new DataTable();
        bang.Columns.Add("Ngay", typeof(DateTime));
        bang.Columns.Add("Loai", typeof(string));
        bang.Columns.Add("NoiDung", typeof(string));
        bang.Columns.Add("SoTien", typeof(long));
        bang.Columns.Add("ConLai", typeof(long));
        foreach (DataRow d in phieuTraDAL.LayPhieuCoPhat(maDG).Rows)
        {
            bang.Rows.Add(d.Field<DateTime>("NgayTra"), "Phạt trả trễ",
                $"{d.Field<int>("MaCuonSach")} - {d.Field<string>("TenDauSach")}, trễ {d.Field<int>("SoNgayTre")} ngày", d.Field<long>("TienPhat"), DBNull.Value);
        }

        foreach (DataRow d in phieuThuDAL.LayTheoDocGia(maDG).Rows)
        {
            bang.Rows.Add(d.Field<DateTime>("NgayThu"), "Thu tiền",
                $"Phiếu thu {MaHienThi.Dinh(MaHienThi.PhieuThu, d.Field<int>("MaPhieuThu"))}", -d.Field<long>("SoTienThu"), d.Field<long>("ConLai"));
        }

        bang.DefaultView.Sort = "Ngay ASC";
        return bang.DefaultView.ToTable();
    }

    public DataTable LayDocGiaDangNo()
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        return docGiaDAL.LayDangNo();
    }
}
