namespace QuanLyThuVien.GUI.Forms;

partial class FormNen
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
        pnlTieuDe = new Panel();
        picLogo = new PictureBox();
        lblMoTa = new Label();
        lblTieuDe = new Label();
        pnlTieuDe.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        SuspendLayout();
        pnlTieuDe.BackColor = Color.FromArgb(31, 74, 61);
        pnlTieuDe.Controls.Add(picLogo);
        pnlTieuDe.Controls.Add(lblMoTa);
        pnlTieuDe.Controls.Add(lblTieuDe);
        pnlTieuDe.Dock = DockStyle.Top;
        pnlTieuDe.Location = new Point(0, 0);
        pnlTieuDe.Name = "pnlTieuDe";
        pnlTieuDe.Size = new Size(900, 64);
        pnlTieuDe.TabIndex = 0;
        picLogo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        picLogo.Location = new Point(844, 12);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(40, 40);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 2;
        picLogo.TabStop = false;
        lblMoTa.AutoSize = true;
        lblMoTa.Font = new Font("Segoe UI", 9F);
        lblMoTa.ForeColor = Color.FromArgb(220, 235, 227);
        lblMoTa.Location = new Point(16, 38);
        lblMoTa.Name = "lblMoTa";
        lblMoTa.Size = new Size(0, 15);
        lblMoTa.TabIndex = 1;
        lblTieuDe.AutoSize = true;
        lblTieuDe.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.White;
        lblTieuDe.Location = new Point(14, 10);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(0, 25);
        lblTieuDe.TabIndex = 0;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 245);
        ClientSize = new Size(900, 560);
        Controls.Add(pnlTieuDe);
        Font = new Font("Segoe UI", 9.75F);
        Name = "FormNen";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Sách Xanh";
        pnlTieuDe.ResumeLayout(false);
        pnlTieuDe.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        ResumeLayout(false);
    }

    private Panel pnlTieuDe;
    private PictureBox picLogo;
    private Label lblMoTa;
    private Label lblTieuDe;
}
