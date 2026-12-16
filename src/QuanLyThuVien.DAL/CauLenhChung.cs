namespace QuanLyThuVien.DAL;

internal static class CauLenhChung
{
    public static string GiaTriThamSoTaiNgay(string tenThamSo, string bieuThucNgay) =>
        $"""
        (SELECT TOP 1 ts.GiaTri FROM THAMSO ts
         WHERE ts.TenThamSo = '{tenThamSo}'
         ORDER BY CASE WHEN ts.NgayQuyDinh <= {bieuThucNgay} THEN 0 ELSE 1 END,
                  CASE WHEN ts.NgayQuyDinh <= {bieuThucNgay} THEN ts.NgayQuyDinh END DESC,
                  ts.NgayQuyDinh)
        """;

    public const string ChuaTra = "NOT EXISTS (SELECT 1 FROM CT_PHIEUTRA ctpt WHERE ctpt.MaCTPhieuMuon = ctpm.MaCTPhieuMuon)";
}
