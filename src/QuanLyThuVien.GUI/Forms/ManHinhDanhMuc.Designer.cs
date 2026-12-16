namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhDanhMuc
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        SuspendLayout();
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        MoTa = "Đầu sách, thể loại, tác giả, nhà cung cấp";
        Name = "ManHinhDanhMuc";
        Text = "Quản lý danh mục sách - Sách Xanh";
        TieuDe = "Quản lý danh mục sách";
        ResumeLayout(false);
        PerformLayout();
    }
}
