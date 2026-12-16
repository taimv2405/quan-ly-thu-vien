namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhNhapSach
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
        MoTa = "Lập phiếu nhập sách nhận từ nhà cung cấp";
        Name = "ManHinhNhapSach";
        Text = "Quản lý nhập sách - Sách Xanh";
        TieuDe = "Nhập sách";
        ResumeLayout(false);
        PerformLayout();
    }
}
