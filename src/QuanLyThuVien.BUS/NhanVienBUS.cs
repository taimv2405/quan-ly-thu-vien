using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class NhanVienBUS
{
    private readonly NhanVienDAL nhanVienDAL = new();
    private readonly TaiKhoanDAL taiKhoanDAL = new();
    private readonly VaiTroDAL vaiTroDAL = new();

    public DataTable Tim(string? tuKhoa)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        return nhanVienDAL.Tim(tuKhoa, MaHienThi.Doc(MaHienThi.NhanVien, tuKhoa));
    }

    public NhanVienDTO? LayTheoMa(int ma)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        return nhanVienDAL.LayTheoMa(ma);
    }

    public string KiemTra(NhanVienDTO nv)
    {
        if (string.IsNullOrWhiteSpace(nv.HoTen))
        {
            return "Họ tên không được để trống.";
        }

        if (nv.HoTen.Trim().Length > 50)
        {
            return "Họ tên tối đa 50 ký tự.";
        }

        if (nv.NgayVaoLam == default)
        {
            return "Ngày vào làm không được để trống.";
        }

        if (nv.NgayVaoLam.Date > DateTime.Today)
        {
            return "Ngày vào làm không được sau hôm nay.";
        }

        if (nv.NgaySinh is { } ngaySinh && ngaySinh.Date >= nv.NgayVaoLam.Date)
        {
            return "Ngày sinh phải trước ngày vào làm.";
        }

        if ((nv.DiaChi?.Trim().Length ?? 0) > 100)
        {
            return "Địa chỉ tối đa 100 ký tự.";
        }

        if (!string.IsNullOrWhiteSpace(nv.DienThoai) && !KiemTraDinhDang.LaDienThoai(nv.DienThoai))
        {
            return "Điện thoại chỉ gồm chữ số (8 đến 15 số).";
        }

        if (!string.IsNullOrWhiteSpace(nv.Email) && (!KiemTraDinhDang.LaEmail(nv.Email) || nv.Email.Trim().Length > 100))
        {
            return "Email không đúng định dạng.";
        }

        return string.Empty;
    }

    public int Them(NhanVienDTO nv)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        ChuanHoa(nv);
        DamBaoHopLe(nv);
        nv.TrangThai = true;
        return nhanVienDAL.Them(nv);
    }

    public bool CapNhat(NhanVienDTO nv)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        ChuanHoa(nv);
        DamBaoHopLe(nv);
        var hienTai = nhanVienDAL.LayTheoMa(nv.MaNhanVien) ?? throw new NghiepVuException("Nhân viên không còn tồn tại.");
        nv.TrangThai = hienTai.TrangThai;
        return nhanVienDAL.CapNhat(nv);
    }

    public bool CoGiaoDich(int ma)
    {
        return nhanVienDAL.CoGiaoDich(ma);
    }

    public bool Xoa(int ma)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        KiemTraTacDongLenChinhMinhVaAdmin(ma);
        if (nhanVienDAL.CoGiaoDich(ma))
        {
            throw new NghiepVuException("Nhân viên đã lập phiếu nên không xóa được; hãy chuyển sang nghỉ việc.");
        }

        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            taiKhoanDAL.XoaTheoNhanVien(ma, tran);
            thanhCong = nhanVienDAL.Xoa(ma, tran);
            return thanhCong;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }

    public bool ChuyenNghiViec(int ma)
    {
        PhanQuyen.YeuCau(TenVaiTro.Admin);
        KiemTraTacDongLenChinhMinhVaAdmin(ma);
        var tran = DataProvider.Instance.BatDauGiaoDich();
        var thanhCong = false;
        try
        {
            thanhCong = nhanVienDAL.DoiTrangThai(ma, false, tran);
            taiKhoanDAL.KhoaTheoNhanVien(ma, tran);
            return thanhCong;
        }
        finally
        {
            DataProvider.KetThucGiaoDich(tran, thanhCong);
        }
    }

    private void KiemTraTacDongLenChinhMinhVaAdmin(int ma)
    {
        if (ma == PhienLamViec.MaNhanVien)
        {
            throw new NghiepVuException("Không thể xóa hoặc chuyển nghỉ việc chính nhân viên đang đăng nhập.");
        }

        var taiKhoan = taiKhoanDAL.LayTheoNhanVien(ma);
        if (taiKhoan is not { TrangThai: true })
        {
            return;
        }

        var vaiTro = vaiTroDAL.LayTheoMa(taiKhoan.MaVaiTro);
        var nhanVien = nhanVienDAL.LayTheoMa(ma);
        if (vaiTro?.TenVaiTro == TenVaiTro.Admin && nhanVien?.TrangThai == true && taiKhoanDAL.DemAdminHoatDong() <= 1)
        {
            throw new NghiepVuException("Đây là tài khoản Admin hoạt động cuối cùng; hệ thống phải còn ít nhất một Admin.");
        }
    }

    private void DamBaoHopLe(NhanVienDTO nv)
    {
        var loi = KiemTra(nv);
        if (loi.Length > 0)
        {
            throw new NghiepVuException(loi);
        }
    }

    private static void ChuanHoa(NhanVienDTO nv)
    {
        nv.HoTen = nv.HoTen.Trim();
        nv.DiaChi = string.IsNullOrWhiteSpace(nv.DiaChi) ? null : nv.DiaChi.Trim();
        nv.DienThoai = string.IsNullOrWhiteSpace(nv.DienThoai) ? null : nv.DienThoai.Replace(" ", string.Empty);
        nv.Email = string.IsNullOrWhiteSpace(nv.Email) ? null : nv.Email.Trim();
        nv.NgaySinh = nv.NgaySinh?.Date;
        nv.NgayVaoLam = nv.NgayVaoLam.Date;
    }
}
