using System.Data;
using QuanLyThuVien.DAL;
using QuanLyThuVien.DTO;

namespace QuanLyThuVien.BUS;

public class SachBUS
{
    private readonly CuonSachDAL cuonSachDAL = new();
    private readonly TheLoaiDAL theLoaiDAL = new();
    private readonly TacGiaDAL tacGiaDAL = new();

    public DataTable TimSach(TieuChiTraCuuSach tieuChi)
    {
        return cuonSachDAL.Tim(tieuChi);
    }

    public int DemCuonConChoMuon(int maDauSach)
    {
        return cuonSachDAL.DemCuonConChoMuon(maDauSach);
    }

    public List<TheLoaiDTO> LayTheLoai()
    {
        return theLoaiDAL.LayTatCa();
    }

    public List<TacGiaDTO> LayTacGia()
    {
        return tacGiaDAL.LayTatCa();
    }
}
