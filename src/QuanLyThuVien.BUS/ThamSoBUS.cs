using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class ThamSoBUS
{
    private readonly ThamSoDAL thamSoDAL = new();

    public int LayGiaTri(string ten, DateTime? ngay = null)
    {
        return thamSoDAL.LayGiaTri(ten, (ngay ?? DateTime.Today).Date)
            ?? throw new NghiepVuException($"Chưa thiết lập quy định \"{ten}\".");
    }

    public List<ThamSoDTO> LayTatCa()
    {
        return thamSoDAL.LayTatCa();
    }

    public Dictionary<string, int> LayGiaTriHienHanh()
    {
        return TenThamSo.TatCa.ToDictionary(ten => ten, ten => LayGiaTri(ten));
    }

    public string KiemTra(IReadOnlyDictionary<string, int> dsMoi) => KiemTraChiTiet(dsMoi).Loi;

    public (string Loi, string? ThamSoSai) KiemTraChiTiet(IReadOnlyDictionary<string, int> dsMoi)
    {
        foreach (var ten in TenThamSo.TatCa)
        {
            if (!dsMoi.ContainsKey(ten))
            {
                return ($"Thiếu giá trị cho quy định \"{ten}\".", ten);
            }
        }

        if (dsMoi[TenThamSo.TuoiToiThieu] < 0)
        {
            return ("Tuổi tối thiểu phải lớn hơn hoặc bằng 0.", TenThamSo.TuoiToiThieu);
        }

        if (dsMoi[TenThamSo.TuoiToiThieu] > dsMoi[TenThamSo.TuoiToiDa])
        {
            return ("Tuổi tối thiểu không được lớn hơn tuổi tối đa.", TenThamSo.TuoiToiDa);
        }

        if (dsMoi[TenThamSo.ThoiHanThe] <= 0)
        {
            return ("Thời hạn thẻ phải lớn hơn 0 tháng.", TenThamSo.ThoiHanThe);
        }

        if (dsMoi[TenThamSo.KhoangCachNamXuatBan] < 0)
        {
            return ("Khoảng cách năm xuất bản phải lớn hơn hoặc bằng 0.", TenThamSo.KhoangCachNamXuatBan);
        }

        if (dsMoi[TenThamSo.SoSachMuonToiDa] <= 0)
        {
            return ("Số sách mượn tối đa phải lớn hơn 0.", TenThamSo.SoSachMuonToiDa);
        }

        return dsMoi[TenThamSo.SoNgayMuonToiDa] <= 0
            ? ("Số ngày mượn tối đa phải lớn hơn 0.", TenThamSo.SoNgayMuonToiDa)
            : (string.Empty, null);
    }

    public bool CapNhat(IReadOnlyDictionary<string, int> dsMoi)
    {
        PhanQuyen.YeuCau(TenVaiTro.QuanLy);
        var loi = KiemTra(dsMoi);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }

        var hienHanh = LayGiaTriHienHanh();
        var thayDoi = TenThamSo.TatCa.Where(ten => hienHanh[ten] != dsMoi[ten]).ToList();
        if (thayDoi.Count == 0)
        {
            return false;
        }

        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            foreach (var ten in thayDoi)
            {
                thamSoDAL.CapNhat(new ThamSoDTO { TenThamSo = ten, GiaTri = dsMoi[ten], NgayQuyDinh = DateTime.Today }, tran);
            }

            thanhCong = true;
            return true;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }
}
