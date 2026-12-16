namespace QuanLyThuVien.GUI.Forms;

partial class ManHinhDangNhap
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
        pnlThuongHieu = new Panel();
        lblKhauHieu = new Label();
        lblTenPhanMem = new Label();
        picLogo = new PictureBox();
        grpTaiKhoan = new GroupBox();
        txtMatKhau = new TextBox();
        txtTenDangNhap = new TextBox();
        lblMatKhau = new Label();
        lblTenDangNhap = new Label();
        lblThongBao = new Label();
        pnlNut = new Panel();
        btnThoat = new Button();
        btnDangNhap = new Button();
        pnlThuongHieu.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
        grpTaiKhoan.SuspendLayout();
        pnlNut.SuspendLayout();
        SuspendLayout();
        pnlThuongHieu.BackColor = Color.FromArgb(31, 74, 61);
        pnlThuongHieu.Controls.Add(lblKhauHieu);
        pnlThuongHieu.Controls.Add(lblTenPhanMem);
        pnlThuongHieu.Controls.Add(picLogo);
        pnlThuongHieu.Dock = DockStyle.Top;
        pnlThuongHieu.Location = new Point(0, 0);
        pnlThuongHieu.Name = "pnlThuongHieu";
        pnlThuongHieu.Size = new Size(560, 100);
        pnlThuongHieu.TabIndex = 0;
        lblKhauHieu.AutoSize = true;
        lblKhauHieu.Font = new Font("Segoe UI", 9.75F);
        lblKhauHieu.ForeColor = Color.FromArgb(220, 235, 227);
        lblKhauHieu.Location = new Point(98, 60);
        lblKhauHieu.Name = "lblKhauHieu";
        lblKhauHieu.Size = new Size(317, 17);
        lblKhauHieu.TabIndex = 2;
        lblKhauHieu.Text = "Phần mềm quản lý thư viện · Đăng nhập bằng tài khoản được cấp";
        lblTenPhanMem.AutoSize = true;
        lblTenPhanMem.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTenPhanMem.ForeColor = Color.White;
        lblTenPhanMem.Location = new Point(94, 18);
        lblTenPhanMem.Name = "lblTenPhanMem";
        lblTenPhanMem.Size = new Size(144, 37);
        lblTenPhanMem.TabIndex = 1;
        lblTenPhanMem.Text = "Sách Xanh";
        picLogo.Location = new Point(22, 18);
        picLogo.Name = "picLogo";
        picLogo.Size = new Size(64, 64);
        picLogo.SizeMode = PictureBoxSizeMode.Zoom;
        picLogo.TabIndex = 0;
        picLogo.TabStop = false;
        grpTaiKhoan.Controls.Add(txtMatKhau);
        grpTaiKhoan.Controls.Add(txtTenDangNhap);
        grpTaiKhoan.Controls.Add(lblMatKhau);
        grpTaiKhoan.Controls.Add(lblTenDangNhap);
        grpTaiKhoan.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
        grpTaiKhoan.ForeColor = Color.FromArgb(31, 74, 61);
        grpTaiKhoan.Location = new Point(24, 116);
        grpTaiKhoan.Name = "grpTaiKhoan";
        grpTaiKhoan.Size = new Size(512, 112);
        grpTaiKhoan.TabIndex = 1;
        grpTaiKhoan.TabStop = false;
        grpTaiKhoan.Text = "Tài khoản";
        txtMatKhau.Font = new Font("Segoe UI", 11F);
        txtMatKhau.Location = new Point(160, 66);
        txtMatKhau.MaxLength = 100;
        txtMatKhau.Name = "txtMatKhau";
        txtMatKhau.PasswordChar = '●';
        txtMatKhau.Size = new Size(330, 27);
        txtMatKhau.TabIndex = 1;
        txtTenDangNhap.Font = new Font("Segoe UI", 11F);
        txtTenDangNhap.Location = new Point(160, 28);
        txtTenDangNhap.MaxLength = 30;
        txtTenDangNhap.Name = "txtTenDangNhap";
        txtTenDangNhap.Size = new Size(330, 27);
        txtTenDangNhap.TabIndex = 0;
        lblMatKhau.AutoSize = true;
        lblMatKhau.Font = new Font("Segoe UI", 10.5F);
        lblMatKhau.ForeColor = Color.FromArgb(91, 107, 99);
        lblMatKhau.Location = new Point(18, 69);
        lblMatKhau.Name = "lblMatKhau";
        lblMatKhau.Size = new Size(66, 19);
        lblMatKhau.TabIndex = 3;
        lblMatKhau.Text = "Mật khẩu";
        lblTenDangNhap.AutoSize = true;
        lblTenDangNhap.Font = new Font("Segoe UI", 10.5F);
        lblTenDangNhap.ForeColor = Color.FromArgb(91, 107, 99);
        lblTenDangNhap.Location = new Point(18, 31);
        lblTenDangNhap.Name = "lblTenDangNhap";
        lblTenDangNhap.Size = new Size(101, 19);
        lblTenDangNhap.TabIndex = 2;
        lblTenDangNhap.Text = "Tên đăng nhập";
        lblThongBao.Font = new Font("Segoe UI", 9.75F);
        lblThongBao.ForeColor = Color.FromArgb(179, 38, 30);
        lblThongBao.Location = new Point(24, 236);
        lblThongBao.Name = "lblThongBao";
        lblThongBao.Size = new Size(512, 22);
        lblThongBao.TabIndex = 2;
        pnlNut.BackColor = Color.FromArgb(232, 237, 234);
        pnlNut.Controls.Add(btnThoat);
        pnlNut.Controls.Add(btnDangNhap);
        pnlNut.Dock = DockStyle.Bottom;
        pnlNut.Location = new Point(0, 268);
        pnlNut.Name = "pnlNut";
        pnlNut.Size = new Size(560, 60);
        pnlNut.TabIndex = 3;
        btnThoat.Location = new Point(436, 12);
        btnThoat.Name = "btnThoat";
        btnThoat.Size = new Size(100, 36);
        btnThoat.TabIndex = 1;
        btnThoat.Text = "Thoát";
        btnThoat.Click += btnThoat_Click;
        btnDangNhap.Location = new Point(300, 12);
        btnDangNhap.Name = "btnDangNhap";
        btnDangNhap.Size = new Size(128, 36);
        btnDangNhap.TabIndex = 0;
        btnDangNhap.Text = "Đăng nhập";
        btnDangNhap.Click += btnDangNhap_Click;
        AcceptButton = btnDangNhap;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(244, 247, 245);
        CancelButton = btnThoat;
        ClientSize = new Size(560, 328);
        Controls.Add(pnlNut);
        Controls.Add(lblThongBao);
        Controls.Add(grpTaiKhoan);
        Controls.Add(pnlThuongHieu);
        Font = new Font("Segoe UI", 9.75F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ManHinhDangNhap";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập - Sách Xanh";
        Shown += ManHinhDangNhap_Shown;
        pnlThuongHieu.ResumeLayout(false);
        pnlThuongHieu.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
        grpTaiKhoan.ResumeLayout(false);
        grpTaiKhoan.PerformLayout();
        pnlNut.ResumeLayout(false);
        ResumeLayout(false);
    }

    private Panel pnlThuongHieu;
    private Label lblKhauHieu;
    private Label lblTenPhanMem;
    private PictureBox picLogo;
    private GroupBox grpTaiKhoan;
    private TextBox txtMatKhau;
    private TextBox txtTenDangNhap;
    private Label lblMatKhau;
    private Label lblTenDangNhap;
    private Label lblThongBao;
    private Panel pnlNut;
    private Button btnThoat;
    private Button btnDangNhap;
}
