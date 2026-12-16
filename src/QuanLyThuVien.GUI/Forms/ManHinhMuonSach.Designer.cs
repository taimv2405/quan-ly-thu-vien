namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhMuonSach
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
        MoTa = "Kiểm tra độc giả, chọn sách và lập phiếu mượn";
        Name = "ManHinhMuonSach";
        Text = "Quản lý mượn sách - Sách Xanh";
        TieuDe = "Mượn sách";
        ResumeLayout(false);
        PerformLayout();
    }
}
