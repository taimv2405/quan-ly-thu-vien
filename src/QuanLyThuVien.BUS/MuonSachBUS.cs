using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class MuonSachBUS
{
    private readonly DocGiaDAL docGiaDAL = new();
    private readonly PhieuMuonDAL phieuMuonDAL = new();
    private readonly CuonSachDAL cuonSachDAL = new();
    private readonly ThamSoBUS thamSoBUS = new();

    public KetQuaDieuKienDTO KiemTraDieuKien(int maDG, DateTime? ngayMuon = null)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var ngay = (ngayMuon ?? DateTime.Today).Date;
        var dong = docGiaDAL.Tim(new TieuChiDocGia { MaDocGia = maDG }).Rows.Cast<DataRow>().SingleOrDefault()
            ?? throw new NghiepVuException($"Không tìm thấy độc giả {MaHienThi.Dinh(MaHienThi.DocGia, maDG)}.");
        var docGia = docGiaDAL.LayTheoMa(maDG)!;
        var ngayHetHan = dong.Field<DateTime>("NgayHetHan");
        var ketQua = new KetQuaDieuKienDTO
        {
            DocGia = docGia,
            NgayHetHan = ngayHetHan,
            SoToiDa = thamSoBUS.LayGiaTri(TenThamSo.SoSachMuonToiDa, ngay)
        };

        if (!docGia.TrangThai)
        {
            ketQua.MoTaThe = "thẻ đã bị hủy";
        }
        else if (ngay < docGia.NgayLapThe.Date || ngay > ngayHetHan.Date)
        {
            ketQua.MoTaThe = $"thẻ hết hạn ngày {ngayHetHan:dd/MM/yyyy}";
        }
        else
        {
            ketQua.TheConHan = true;
            ketQua.MoTaThe = $"còn hạn đến {ngayHetHan:dd/MM/yyyy}";
        }

        var dangMuon = phieuMuonDAL.LaySachDangMuon(maDG).Rows.Cast<DataRow>().ToList();
        ketQua.SoDangMuon = dangMuon.Count;
        ketQua.DauSachDangMuon = dangMuon.Select(d => d.Field<int>("MaDauSach")).ToHashSet();
        ketQua.SachQuaHan = dangMuon
            .Where(d => d.Field<DateTime>("HanTra").Date < ngay)
            .Select(d => $"{d.Field<int>("MaCuonSach")} - {d.Field<string>("TenDauSach")} (hạn {d.Field<DateTime>("HanTra"):dd/MM/yyyy})")
            .ToList();
        return ketQua;
    }

    public DataRow? LayThongTinCuon(int maCuon)
    {
        return cuonSachDAL.Tim(new TieuChiTraCuuSach { MaCuonSach = maCuon }).Rows.Cast<DataRow>().SingleOrDefault();
    }

    public string KiemTraCuon(int maCuon, KetQuaDieuKienDTO dieuKien, IReadOnlyCollection<int> dsTrongPhieu)
    {
        var cuon = cuonSachDAL.LayTheoMa(maCuon);
        if (cuon is null)
        {
            return "Không có cuốn sách này";
        }

        if (dsTrongPhieu.Contains(maCuon))
        {
            return "Cuốn đã có trong phiếu";
        }

        if (cuon.TinhTrang)
        {
            return "Đang có người mượn";
        }

        if (dieuKien.DauSachDangMuon.Contains(cuon.MaDauSach))
        {
            return "Độc giả đang mượn cuốn khác cùng tên sách";
        }

        var dauSachTrongPhieu = dsTrongPhieu.Select(cuonSachDAL.LayTheoMa).Where(c => c is not null).Select(c => c!.MaDauSach);
        if (dauSachTrongPhieu.Contains(cuon.MaDauSach))
        {
            return "Cùng tên sách với một dòng trong phiếu";
        }

        return dsTrongPhieu.Count >= dieuKien.SoConDuocMuon
            ? $"Vượt số cuốn còn được mượn ({dieuKien.SoConDuocMuon})"
            : string.Empty;
    }

    public DateTime TinhHanTra(DateTime ngayMuon)
    {
        return ngayMuon.Date.AddDays(thamSoBUS.LayGiaTri(TenThamSo.SoNgayMuonToiDa, ngayMuon));
    }

    public int ChoMuon(PhieuMuonDayDuDTO phieu)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        var ngayMuon = phieu.PhieuMuon.NgayMuon.Date;
        if (ngayMuon > DateTime.Today)
        {
            throw new NghiepVuException("Ngày mượn không được sau hôm nay.");
        }

        if (phieu.MaCuonSach.Count == 0)
        {
            throw new NghiepVuException("Phiếu mượn chưa có cuốn sách nào.");
        }

        var dieuKien = KiemTraDieuKien(phieu.PhieuMuon.MaDocGia, ngayMuon);
        if (!dieuKien.DuocMuon)
        {
            throw new NghiepVuException(dieuKien.KetLuan);
        }

        var daKiemTra = new List<int>();
        foreach (var maCuon in phieu.MaCuonSach)
        {
            var loi = KiemTraCuon(maCuon, dieuKien, daKiemTra);
            if (loi.Length > 0)
            {
                throw new NghiepVuException($"Cuốn {maCuon}: {loi}.");
            }

            daKiemTra.Add(maCuon);
        }

        phieu.PhieuMuon.NgayMuon = ngayMuon;
        phieu.PhieuMuon.HanTra = TinhHanTra(ngayMuon);
        phieu.PhieuMuon.MaNhanVien = PhienLamViec.MaNhanVien;
        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            if (phieuMuonDAL.DemSachDangMuon(phieu.PhieuMuon.MaDocGia, tran) + phieu.MaCuonSach.Count > dieuKien.SoToiDa)
            {
                throw new NghiepVuException("Độc giả vừa mượn thêm sách ở quầy khác; vượt số sách mượn tối đa.");
            }

            var maPhieu = phieuMuonDAL.Them(phieu.PhieuMuon, tran);
            foreach (var maCuon in phieu.MaCuonSach)
            {
                if (!cuonSachDAL.CapNhatTinhTrang(maCuon, true, tran))
                {
                    throw new NghiepVuException($"Cuốn {maCuon} vừa được cho mượn ở quầy khác.");
                }

                phieuMuonDAL.ThemChiTiet(new CTPhieuMuonDTO { MaPhieuMuon = maPhieu, MaCuonSach = maCuon }, tran);
            }

            phieu.PhieuMuon.MaPhieuMuon = maPhieu;
            thanhCong = true;
            return maPhieu;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }

    public DataTable TimSachDangMuon(int? maDG, int? maCuon, bool chiQuaHan)
    {
        PhanQuyen.YeuCau(TenVaiTro.ThuThu);
        return phieuMuonDAL.TimSachDangMuon(maDG, maCuon, chiQuaHan ? DateTime.Today : null);
    }
}
