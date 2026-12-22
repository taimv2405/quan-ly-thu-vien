using QuanLyThuVien.DTO;

namespace QuanLyThuVien.GUI.Forms;

public sealed class DongTraSach(LuotTraDTO luot)
{
    public LuotTraDTO Luot { get; } = luot;
    public bool Tra { get; set; }
    public int MaCuonSach => Luot.MaCuonSach;
    public string TenDauSach => Luot.TenDauSach;
    public DateTime NgayMuon => Luot.NgayMuon;
    public DateTime HanTra => Luot.HanTra;
    public int SoNgayMuon => Luot.SoNgayMuon;
    public long TienPhat => Luot.TienPhat;
}
