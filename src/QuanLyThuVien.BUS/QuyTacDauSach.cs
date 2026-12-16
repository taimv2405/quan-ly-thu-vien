using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class QuyTacDauSach
{
    private readonly DauSachDAL dauSachDAL = new();
    private readonly TheLoaiDAL theLoaiDAL = new();
    private readonly TacGiaDAL tacGiaDAL = new();

    public string KiemTra(DauSachDTO ds)
    {
        if (string.IsNullOrWhiteSpace(ds.TenDauSach))
        {
            return "Tên sách không được để trống.";
        }

        if (ds.TenDauSach.Trim().Length > 100)
        {
            return "Tên sách tối đa 100 ký tự.";
        }

        if (theLoaiDAL.LayTatCa().All(tl => tl.MaTheLoai != ds.MaTheLoai))
        {
            return "Thể loại không có trong danh mục.";
        }

        if (tacGiaDAL.LayTatCa().All(tg => tg.MaTacGia != ds.MaTacGia))
        {
            return "Tác giả không có trong danh mục.";
        }

        if (ds.NamXuatBan < 1 || ds.NamXuatBan > DateTime.Today.Year)
        {
            return "Năm xuất bản không hợp lệ.";
        }

        if (string.IsNullOrWhiteSpace(ds.NhaXuatBan))
        {
            return "Nhà xuất bản không được để trống.";
        }

        if (ds.NhaXuatBan.Trim().Length > 100)
        {
            return "Nhà xuất bản tối đa 100 ký tự.";
        }

        var maTrung = dauSachDAL.TimTrung(ds.TenDauSach.Trim(), ds.MaTacGia, ds.NamXuatBan, ds.MaDauSach);
        return maTrung is null
            ? string.Empty
            : $"Đầu sách đã có trong danh mục ({MaHienThi.Dinh(MaHienThi.DauSach, maTrung.Value)}) với cùng tên, tác giả và năm xuất bản.";
    }

    public static string KiemTraNamXuatBan(int namXuatBan, DateTime ngayNhap, int khoangCach)
    {
        var chenhLech = ngayNhap.Year - namXuatBan;
        if (chenhLech < 0)
        {
            return $"Năm xuất bản {namXuatBan} sau ngày nhập.";
        }

        return chenhLech > khoangCach
            ? $"XB quá {khoangCach} năm (chỉ nhận sách từ năm {ngayNhap.Year - khoangCach})."
            : string.Empty;
    }
}
