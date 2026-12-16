namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhBaoCao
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
        MoTa = "Thống kê lượt mượn theo thể loại và sách trả trễ";
        Name = "ManHinhBaoCao";
        Text = "Lập báo cáo - Sách Xanh";
        TieuDe = "Lập báo cáo";
        ResumeLayout(false);
        PerformLayout();
    }
}
