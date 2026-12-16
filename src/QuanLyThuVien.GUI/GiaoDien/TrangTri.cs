namespace QuanLyThuVien.GUI.GiaoDien;

public static class TrangTri
{
    public static void NutChinh(Button nut) => ToNut(nut, BangMau.XanhDam);

    public static void NutPhu(Button nut) => ToNut(nut, BangMau.XanhVua);

    public static void BangDuLieu(DataGridView bang)
    {
        bang.BackgroundColor = BangMau.Trang;
        bang.BorderStyle = BorderStyle.FixedSingle;
        bang.EnableHeadersVisualStyles = false;
        bang.ColumnHeadersDefaultCellStyle.BackColor = BangMau.XanhNhat;
        bang.ColumnHeadersDefaultCellStyle.ForeColor = BangMau.XanhDam;
        bang.ColumnHeadersDefaultCellStyle.Font = KieuChu.Dam;
        bang.ColumnHeadersDefaultCellStyle.SelectionBackColor = BangMau.XanhNhat;
        bang.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        bang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        bang.DefaultCellStyle.SelectionBackColor = BangMau.XanhNhat;
        bang.DefaultCellStyle.SelectionForeColor = Color.Black;
        bang.GridColor = BangMau.VienNhat;
        bang.RowHeadersVisible = false;
        bang.AllowUserToAddRows = false;
        bang.AllowUserToDeleteRows = false;
        bang.AllowUserToResizeRows = false;
        bang.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        bang.MultiSelect = false;
        bang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
    }

    public static void TheChon(TabControl the)
    {
        the.DrawMode = TabDrawMode.OwnerDrawFixed;
        the.SizeMode = TabSizeMode.Fixed;
        the.ItemSize = new Size(150, 28);
        the.DrawItem += (_, e) =>
        {
            var dangChon = e.Index == the.SelectedIndex;
            using var nen = new SolidBrush(dangChon ? BangMau.XanhDam : BangMau.XanhNhat);
            e.Graphics.FillRectangle(nen, e.Bounds);
            TextRenderer.DrawText(e.Graphics, the.TabPages[e.Index].Text, dangChon ? KieuChu.Dam : KieuChu.Thuong, e.Bounds,
                dangChon ? BangMau.Trang : BangMau.XanhDam, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
    }

    public static void DanhDauLoi(Control dieuKhien, bool coLoi)
    {
        dieuKhien.BackColor = coLoi ? BangMau.NenLoi : BangMau.Trang;
    }

    private static void ToNut(Button nut, Color mau)
    {
        nut.BackColor = nut.Enabled ? mau : BangMau.VienNhat;
        nut.EnabledChanged += (_, _) => nut.BackColor = nut.Enabled ? mau : BangMau.VienNhat;
        nut.ForeColor = BangMau.Trang;
        nut.FlatStyle = FlatStyle.Flat;
        nut.FlatAppearance.BorderSize = 0;
        nut.FlatAppearance.MouseOverBackColor = BangMau.XanhLa;
        nut.Font = KieuChu.Dam;
        nut.Cursor = Cursors.Hand;
        nut.UseVisualStyleBackColor = false;
    }
}
