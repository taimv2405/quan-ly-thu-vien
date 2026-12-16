namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhNhanVien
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
        MoTa = "Thêm, sửa hồ sơ nhân viên thư viện";
        Name = "ManHinhNhanVien";
        Text = "Quản lý nhân viên - Sách Xanh";
        TieuDe = "Quản lý nhân viên";
        ResumeLayout(false);
        PerformLayout();
    }
}
