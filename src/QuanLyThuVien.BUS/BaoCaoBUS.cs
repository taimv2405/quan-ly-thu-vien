using System.Data;
using ClosedXML.Excel;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class BaoCaoBUS
{
    private readonly BaoCaoDAL baoCaoDAL = new();

    public static string KiemTraKy(int thang, int nam, DateTime homNay)
    {
        if (thang is < 1 or > 12 || nam < 1900)
        {
            return "Kỳ báo cáo không hợp lệ.";
        }

        return new DateTime(nam, thang, 1) > new DateTime(homNay.Year, homNay.Month, 1)
            ? "Không lập báo cáo cho tháng sau tháng hiện tại."
            : string.Empty;
    }

    public KetQuaBaoCao LapBCTheLoai(int thang, int nam)
    {
        PhanQuyen.YeuCau(TenVaiTro.QuanLy);
        var loi = KiemTraKy(thang, nam, DateTime.Today);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        var dem = baoCaoDAL.DemLuotMuonTheoTheLoai(thang, nam).Rows.Cast<DataRow>()
            .Select(d => (MaTheLoai: d.Field<int>("MaTheLoai"), Ten: d.Field<string>("TenTheLoai")!, SoLuot: d.Field<int>("SoLuotMuon")))
            .ToList();
        var tong = dem.Sum(d => d.SoLuot);
        var chiTiet = dem.Select(d => new CTBCMuonTheoTheLoaiDTO
        {
            MaTheLoai = d.MaTheLoai,
            SoLuotMuon = d.SoLuot,
            TiLe = tong == 0 ? 0 : Math.Round(d.SoLuot * 100m / tong, 2, MidpointRounding.AwayFromZero)
        }).ToList();
        var bc = new BCMuonTheoTheLoaiDTO { Thang = (byte)thang, Nam = nam, TongSoLuotMuon = tong };

        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            bc.MaBaoCao = baoCaoDAL.LuuBCTheLoai(bc, chiTiet, tran);
            thanhCong = true;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }

        var bang = new DataTable();
        bang.Columns.Add("STT", typeof(int));
        bang.Columns.Add("Tên thể loại", typeof(string));
        bang.Columns.Add("Số lượt mượn", typeof(int));
        bang.Columns.Add("Tỉ lệ (%)", typeof(decimal));
        for (var i = 0; i < dem.Count; i++)
        {
            bang.Rows.Add(i + 1, dem[i].Ten, dem[i].SoLuot, chiTiet[i].TiLe);
        }

        return new KetQuaBaoCao("Báo cáo thống kê tình hình mượn sách theo thể loại", $"Tháng {thang:00}/{nam}", bang, $"Tổng số lượt mượn: {tong}");
    }

    public KetQuaBaoCao LapBCTraTre(DateTime ngay)
    {
        PhanQuyen.YeuCau(TenVaiTro.QuanLy);
        ngay = ngay.Date;
        if (ngay > DateTime.Today)
        {
            throw new NghiepVuException("Không lập báo cáo cho ngày sau hôm nay.");
        }

        var luot = baoCaoDAL.LayLuotMuonQuaHan(ngay).Rows.Cast<DataRow>().ToList();
        var bc = new BCSachTraTreDTO { NgayThongKe = ngay };
        var chiTiet = luot.Select(d => new CTBCSachTraTreDTO
        {
            MaCTPhieuMuon = d.Field<int>("MaCTPhieuMuon"),
            SoNgayTraTre = d.Field<int>("SoNgayTraTre")
        }).ToList();

        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            bc.MaBaoCao = baoCaoDAL.LuuBCTraTre(bc, chiTiet, tran);
            thanhCong = true;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }

        var bang = new DataTable();
        bang.Columns.Add("STT", typeof(int));
        bang.Columns.Add("Tên sách", typeof(string));
        bang.Columns.Add("Ngày mượn", typeof(DateTime));
        bang.Columns.Add("Số ngày trả trễ", typeof(int));
        for (var i = 0; i < luot.Count; i++)
        {
            bang.Rows.Add(i + 1, $"{luot[i].Field<string>("TenDauSach")} (mã {luot[i].Field<int>("MaCuonSach")})", luot[i].Field<DateTime>("NgayMuon"), luot[i].Field<int>("SoNgayTraTre"));
        }

        return new KetQuaBaoCao("Báo cáo thống kê sách trả trễ", $"Ngày {ngay:dd/MM/yyyy}", bang, $"Số cuốn trả trễ: {luot.Count}");
    }

    public void XuatExcel(KetQuaBaoCao baoCao, string duongDan)
    {
        PhanQuyen.YeuCau(TenVaiTro.QuanLy);
        using var soLamViec = new XLWorkbook();
        var trang = soLamViec.Worksheets.Add("Báo cáo");
        var soCot = baoCao.Bang.Columns.Count;
        trang.Cell(1, 1).Value = baoCao.TieuDe.ToUpperInvariant();
        trang.Range(1, 1, 1, soCot).Merge().Style.Font.SetBold().Font.SetFontSize(14).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        trang.Cell(2, 1).Value = baoCao.KyBaoCao;
        trang.Range(2, 1, 2, soCot).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
        var bangExcel = trang.Cell(4, 1).InsertTable(baoCao.Bang, "BaoCao", true);
        bangExcel.Theme = XLTableTheme.TableStyleMedium7;
        for (var i = 0; i < soCot; i++)
        {
            if (baoCao.Bang.Columns[i].DataType == typeof(DateTime))
            {
                trang.Column(i + 1).Style.DateFormat.Format = "dd/MM/yyyy";
            }
        }

        var dongTong = 5 + baoCao.Bang.Rows.Count + 1;
        trang.Cell(dongTong, 1).Value = baoCao.TongKet;
        trang.Cell(dongTong, 1).Style.Font.SetBold();
        trang.Columns().AdjustToContents();
        soLamViec.SaveAs(duongDan);
    }
}
