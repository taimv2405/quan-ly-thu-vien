using QuanLyThuVien.BUS;

namespace QuanLyThuVien.GUI.GiaoDien;

public static class XuLy
{
    public static bool ThucHien(IWin32Window? chu, Action hanhDong)
    {
        try
        {
            using (new ConTroCho())
            {
                hanhDong();
            }

            return true;
        }
        catch (NghiepVuException ex)
        {
            ThongBao.Loi(chu, ex.Message);
        }
        catch (Exception ex)
        {
            ThongBao.LoiHeThong(chu, ex);
        }

        return false;
    }

    private sealed class ConTroCho : IDisposable
    {
        private readonly Cursor truoc = Cursor.Current ?? Cursors.Default;

        public ConTroCho()
        {
            Cursor.Current = Cursors.WaitCursor;
        }

        public void Dispose()
        {
            Cursor.Current = truoc;
        }
    }
}
