namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhQuyDinh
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
        MoTa = "Giá trị đang áp dụng khi lập thẻ, nhập sách, cho mượn";
        Name = "ManHinhQuyDinh";
        Text = "Thay đổi quy định - Sách Xanh";
        TieuDe = "Thay đổi quy định";
        ResumeLayout(false);
        PerformLayout();
    }
}
