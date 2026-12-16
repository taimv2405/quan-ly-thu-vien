namespace QuanLyThuVien.BUS;

public static class PhanQuyen
{
    public static void YeuCau(params string[] vaiTro)
    {
        if (!PhienLamViec.DaDangNhap)
        {
            throw new NghiepVuException("Vui lòng đăng nhập trước khi sử dụng chức năng này.");
        }

        if (!PhienLamViec.LaVaiTro(vaiTro))
        {
            throw new NghiepVuException("Tài khoản của bạn không có quyền sử dụng chức năng này.");
        }
    }
}
