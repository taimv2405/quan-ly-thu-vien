namespace QuanLyThuVien.GUI.GiaoDien;

public sealed class MauMenu : ProfessionalColorTable
{
    public override Color MenuStripGradientBegin => BangMau.XanhDam;
    public override Color MenuStripGradientEnd => BangMau.XanhDam;
    public override Color MenuItemSelected => BangMau.XanhVua;
    public override Color MenuItemSelectedGradientBegin => BangMau.XanhVua;
    public override Color MenuItemSelectedGradientEnd => BangMau.XanhVua;
    public override Color MenuItemPressedGradientBegin => BangMau.XanhVua;
    public override Color MenuItemPressedGradientEnd => BangMau.XanhVua;
    public override Color MenuItemBorder => BangMau.XanhLa;
    public override Color MenuBorder => BangMau.XanhDam;
    public override Color ToolStripDropDownBackground => BangMau.Trang;
    public override Color ImageMarginGradientBegin => BangMau.XanhNhat;
    public override Color ImageMarginGradientMiddle => BangMau.XanhNhat;
    public override Color ImageMarginGradientEnd => BangMau.XanhNhat;
}

public sealed class VeMenu() : ToolStripProfessionalRenderer(new MauMenu())
{
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
    {
        if (e.Item.Owner is MenuStrip)
        {
            e.TextColor = e.Item.Enabled ? BangMau.Trang : ColorTranslator.FromHtml("#7FA394");
        }
        else if (!e.Item.Enabled)
        {
            e.TextColor = Color.Gray;
        }

        base.OnRenderItemText(e);
    }
}
