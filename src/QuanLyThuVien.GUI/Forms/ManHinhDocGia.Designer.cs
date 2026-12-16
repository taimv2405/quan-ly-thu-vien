namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhDocGia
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
        MoTa = "Lập thẻ, sửa, hủy thẻ và tìm độc giả";
        Name = "ManHinhDocGia";
        Text = "Quản lý độc giả - Sách Xanh";
        TieuDe = "Quản lý độc giả";
        ResumeLayout(false);
        PerformLayout();
    }
}
