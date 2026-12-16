using QuanLyThuVien.DAL;

namespace QuanLyThuVien.BUS;

public static class KetNoiBUS
{
    public static void CauHinh(string chuoiKetNoi)
    {
        DataProvider.Instance.CauHinh(chuoiKetNoi);
    }

    public static bool KiemTraKetNoi(out string loi)
    {
        try
        {
            DataProvider.Instance.ExecuteScalar("SELECT 1");
            loi = string.Empty;
            return true;
        }
        catch (Exception ex)
        {
            loi = ex.Message;
            return false;
        }
    }
}
