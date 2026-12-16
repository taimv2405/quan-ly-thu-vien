namespace QuanLyThuVien.GUI.GiaoDien;

public static class ThongBao
{
    private const string TieuDe = "Sách Xanh";

    public static void ThanhCong(IWin32Window? chu, string noiDung) =>
        MessageBox.Show(chu, noiDung, TieuDe, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Loi(IWin32Window? chu, string noiDung) =>
        MessageBox.Show(chu, noiDung, TieuDe, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static bool XacNhan(IWin32Window? chu, string noiDung) =>
        MessageBox.Show(chu, noiDung, TieuDe, MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public static void LoiHeThong(IWin32Window? chu, Exception ex) =>
        MessageBox.Show(chu, "Thao tác không thành công. Dữ liệu chưa được thay đổi.\n\nChi tiết: " + ex.Message, TieuDe,
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
