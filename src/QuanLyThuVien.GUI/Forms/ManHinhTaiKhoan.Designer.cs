namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhTaiKhoan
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
        MoTa = "Cấp tài khoản và vai trò cho nhân viên";
        Name = "ManHinhTaiKhoan";
        Text = "Quản lý tài khoản - Sách Xanh";
        TieuDe = "Quản lý tài khoản";
        ResumeLayout(false);
        PerformLayout();
    }
}
