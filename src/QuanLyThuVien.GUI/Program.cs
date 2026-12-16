using System.Configuration;
using System.Globalization;
using QuanLyThuVien.BUS;
using QuanLyThuVien.GUI.Forms;
using QuanLyThuVien.GUI.GiaoDien;

namespace QuanLyThuVien.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var vanHoa = CultureInfo.GetCultureInfo("vi-VN");
        CultureInfo.DefaultThreadCurrentCulture = vanHoa;
        CultureInfo.DefaultThreadCurrentUICulture = vanHoa;
        CultureInfo.CurrentCulture = vanHoa;
        CultureInfo.CurrentUICulture = vanHoa;
        ApplicationConfiguration.Initialize();

        var chuoiKetNoi = ConfigurationManager.ConnectionStrings["QLThuVien"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(chuoiKetNoi))
        {
            ThongBao.Loi(null, "Thiếu chuỗi kết nối \"QLThuVien\" trong tệp cấu hình SachXanh.dll.config.");
            return;
        }

        KetNoiBUS.CauHinh(chuoiKetNoi);
        if (!KetNoiBUS.KiemTraKetNoi(out var loi))
        {
            ThongBao.Loi(null, "Không kết nối được cơ sở dữ liệu QLThuVien.\n\n" + loi);
            return;
        }

        while (true)
        {
            using (var dangNhap = new ManHinhDangNhap())
            {
                if (dangNhap.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            using var manHinhChinh = new ManHinhChinh();
            Application.Run(manHinhChinh);
            if (!manHinhChinh.DangXuat)
            {
                return;
            }
        }
    }
}
