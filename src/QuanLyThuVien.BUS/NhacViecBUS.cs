using QuanLyThuVien.DAL;

namespace QuanLyThuVien.BUS;

public class NhacViecBUS
{
    private readonly PhieuMuonDAL phieuMuonDAL = new();
    private readonly DocGiaDAL docGiaDAL = new();

    public int DemSachQuaHan()
    {
        return phieuMuonDAL.DemSachQuaHan(DateTime.Today);
    }

    public int DemDocGiaDangNo()
    {
        return docGiaDAL.DemDocGiaDangNo();
    }
}
