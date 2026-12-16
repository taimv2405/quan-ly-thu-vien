namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhTraSach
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
        MoTa = "Nhận sách trả, tính tiền phạt và thu tiền";
        Name = "ManHinhTraSach";
        Text = "Quản lý trả sách - Sách Xanh";
        TieuDe = "Trả sách";
        ResumeLayout(false);
        PerformLayout();
    }
}
