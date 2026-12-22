namespace QuanLyThuVien.GUI.Forms;

partial class HopThoaiDauSachMoi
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
        lblTenSach = new Label();
        txtTenSach = new TextBox();
        lblTheLoai = new Label();
        cboTheLoai = new ComboBox();
        lblTacGia = new Label();
        cboTacGia = new ComboBox();
        lblNamXuatBan = new Label();
        nudNamXuatBan = new NumericUpDown();
        lblNhaXuatBan = new Label();
        txtNhaXuatBan = new TextBox();
        lblLoi = new Label();
        btnLuu = new Button();
        btnHuy = new Button();
        ((System.ComponentModel.ISupportInitialize)nudNamXuatBan).BeginInit();
        SuspendLayout();
        lblTenSach.AutoSize = true;
        lblTenSach.Location = new Point(20, 87);
        lblTenSach.Name = "lblTenSach";
        lblTenSach.Text = "Tên sách *";
        txtTenSach.Location = new Point(130, 84);
        txtTenSach.MaxLength = 100;
        txtTenSach.Name = "txtTenSach";
        txtTenSach.Size = new Size(380, 25);
        txtTenSach.TabIndex = 0;
        lblTheLoai.AutoSize = true;
        lblTheLoai.Location = new Point(20, 121);
        lblTheLoai.Name = "lblTheLoai";
        lblTheLoai.Text = "Thể loại *";
        cboTheLoai.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTheLoai.Location = new Point(130, 118);
        cboTheLoai.Name = "cboTheLoai";
        cboTheLoai.Size = new Size(180, 25);
        cboTheLoai.TabIndex = 1;
        lblTacGia.AutoSize = true;
        lblTacGia.Location = new Point(20, 155);
        lblTacGia.Name = "lblTacGia";
        lblTacGia.Text = "Tác giả *";
        cboTacGia.DropDownStyle = ComboBoxStyle.DropDownList;
        cboTacGia.Location = new Point(130, 152);
        cboTacGia.Name = "cboTacGia";
        cboTacGia.Size = new Size(260, 25);
        cboTacGia.TabIndex = 2;
        lblNamXuatBan.AutoSize = true;
        lblNamXuatBan.Location = new Point(20, 189);
        lblNamXuatBan.Name = "lblNamXuatBan";
        lblNamXuatBan.Text = "Năm xuất bản *";
        nudNamXuatBan.Location = new Point(130, 186);
        nudNamXuatBan.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
        nudNamXuatBan.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudNamXuatBan.Name = "nudNamXuatBan";
        nudNamXuatBan.Size = new Size(90, 25);
        nudNamXuatBan.TabIndex = 3;
        nudNamXuatBan.Value = new decimal(new int[] { 2026, 0, 0, 0 });
        lblNhaXuatBan.AutoSize = true;
        lblNhaXuatBan.Location = new Point(20, 223);
        lblNhaXuatBan.Name = "lblNhaXuatBan";
        lblNhaXuatBan.Text = "Nhà xuất bản *";
        txtNhaXuatBan.Location = new Point(130, 220);
        txtNhaXuatBan.MaxLength = 100;
        txtNhaXuatBan.Name = "txtNhaXuatBan";
        txtNhaXuatBan.Size = new Size(380, 25);
        txtNhaXuatBan.TabIndex = 4;
        lblLoi.ForeColor = Color.FromArgb(179, 38, 30);
        lblLoi.Location = new Point(20, 254);
        lblLoi.Name = "lblLoi";
        lblLoi.Size = new Size(490, 40);
        lblLoi.TabIndex = 5;
        btnLuu.Location = new Point(302, 300);
        btnLuu.Name = "btnLuu";
        btnLuu.Size = new Size(100, 32);
        btnLuu.TabIndex = 6;
        btnLuu.Text = "Lưu";
        btnLuu.Click += btnLuu_Click;
        btnHuy.Location = new Point(410, 300);
        btnHuy.Name = "btnHuy";
        btnHuy.Size = new Size(100, 32);
        btnHuy.TabIndex = 7;
        btnHuy.Text = "Hủy";
        btnHuy.Click += btnHuy_Click;
        AcceptButton = btnLuu;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnHuy;
        ClientSize = new Size(530, 350);
        Controls.Add(btnHuy);
        Controls.Add(btnLuu);
        Controls.Add(lblLoi);
        Controls.Add(txtNhaXuatBan);
        Controls.Add(lblNhaXuatBan);
        Controls.Add(nudNamXuatBan);
        Controls.Add(lblNamXuatBan);
        Controls.Add(cboTacGia);
        Controls.Add(lblTacGia);
        Controls.Add(cboTheLoai);
        Controls.Add(lblTheLoai);
        Controls.Add(txtTenSach);
        Controls.Add(lblTenSach);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        MoTa = "Đầu sách nhập lần đầu được thêm vào danh mục";
        Name = "HopThoaiDauSachMoi";
        Text = "Thêm đầu sách mới - Sách Xanh";
        TieuDe = "Đầu sách mới";
        Load += HopThoaiDauSachMoi_Load;
        ((System.ComponentModel.ISupportInitialize)nudNamXuatBan).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private Label lblTenSach;
    private TextBox txtTenSach;
    private Label lblTheLoai;
    private ComboBox cboTheLoai;
    private Label lblTacGia;
    private ComboBox cboTacGia;
    private Label lblNamXuatBan;
    private NumericUpDown nudNamXuatBan;
    private Label lblNhaXuatBan;
    private TextBox txtNhaXuatBan;
    private Label lblLoi;
    private Button btnLuu;
    private Button btnHuy;
}
