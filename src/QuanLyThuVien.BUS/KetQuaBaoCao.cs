using System.Data;

namespace QuanLyThuVien.BUS;

public sealed record KetQuaBaoCao(string TieuDe, string KyBaoCao, DataTable Bang, string TongKet);
