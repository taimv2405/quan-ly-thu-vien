using System.Drawing.Printing;

namespace QuanLyThuVien.GUI.GiaoDien;

public static class InPhieu
{
    private const float LeTrai = 60F;
    private const float DongCach = 6F;

    public static void XemTruoc(IWin32Window? chu, PhieuIn phieu)
    {
        using var taiLieu = new PrintDocument { DocumentName = phieu.TieuDe };
        var dongDaIn = 0;
        taiLieu.BeginPrint += (_, _) => dongDaIn = 0;
        taiLieu.PrintPage += (_, e) => dongDaIn = VeTrang(e, phieu, dongDaIn);
        using var hopThoai = new PrintPreviewDialog
        {
            Document = taiLieu,
            Width = 900,
            Height = 700,
            Icon = TaiNguyen.BieuTuong,
            Text = phieu.TieuDe + " - Sách Xanh"
        };
        hopThoai.ShowDialog(chu);
    }

    private static int VeTrang(PrintPageEventArgs e, PhieuIn phieu, int batDau)
    {
        var g = e.Graphics!;
        var vung = e.MarginBounds;
        var rong = vung.Width + (vung.Left - LeTrai) * 2;
        using var chuTieuDe = new Font(KieuChu.Ho, 16F, FontStyle.Bold);
        using var chuThuong = new Font(KieuChu.Ho, 10F);
        using var chuDam = new Font(KieuChu.Ho, 10F, FontStyle.Bold);
        using var butVien = new Pen(Color.Gray, 0.5F);
        var y = (float)vung.Top;

        if (batDau == 0)
        {
            g.DrawString("SÁCH XANH - PHẦN MỀM QUẢN LÝ THƯ VIỆN", chuThuong, Brushes.DimGray, LeTrai, y);
            y += chuThuong.GetHeight(g) + DongCach * 2;
            var coTieuDe = g.MeasureString(phieu.TieuDe, chuTieuDe);
            g.DrawString(phieu.TieuDe, chuTieuDe, Brushes.Black, LeTrai + (rong - coTieuDe.Width) / 2, y);
            y += coTieuDe.Height + DongCach * 2;
            foreach (var (nhan, giaTri) in phieu.ThongTin)
            {
                g.DrawString(nhan + ":", chuDam, Brushes.Black, LeTrai, y);
                var lechGiaTri = Math.Max(160F, g.MeasureString(nhan + ":", chuDam).Width + 12F);
                g.DrawString(giaTri, chuThuong, Brushes.Black, LeTrai + lechGiaTri, y);
                y += chuThuong.GetHeight(g) + DongCach;
            }

            y += DongCach;
        }

        var viTriCot = TinhViTriCot(phieu, rong);
        var caoDong = chuThuong.GetHeight(g) + DongCach;
        if (phieu.Cot.Length > 0)
        {
            VeDong(g, phieu.Cot, viTriCot, y, chuDam, butVien, caoDong);
            y += caoDong;
        }

        var chiSo = batDau;
        while (chiSo < phieu.Dong.Count && y + caoDong < vung.Bottom)
        {
            VeDong(g, phieu.Dong[chiSo], viTriCot, y, chuThuong, butVien, caoDong);
            y += caoDong;
            chiSo++;
        }

        if (chiSo < phieu.Dong.Count)
        {
            e.HasMorePages = true;
            return chiSo;
        }

        y += DongCach;
        foreach (var (nhan, giaTri) in phieu.Tong)
        {
            g.DrawString(nhan + ": " + giaTri, chuDam, Brushes.Black, LeTrai, y);
            y += chuDam.GetHeight(g) + DongCach;
        }

        y += DongCach * 3;
        g.DrawString("In lúc " + DateTime.Now.ToString("HH:mm dd/MM/yyyy"), chuThuong, Brushes.DimGray, LeTrai, y);
        e.HasMorePages = false;
        return 0;
    }

    private static float[] TinhViTriCot(PhieuIn phieu, float rong)
    {
        var soCot = phieu.Cot.Length;
        var tiLe = phieu.TiLeCot.Length == soCot ? phieu.TiLeCot : Enumerable.Repeat(1F, soCot).ToArray();
        var tong = tiLe.Sum();
        var viTri = new float[soCot + 1];
        viTri[0] = LeTrai;
        for (var i = 0; i < soCot; i++)
        {
            viTri[i + 1] = viTri[i] + rong * tiLe[i] / tong;
        }

        return viTri;
    }

    private static void VeDong(Graphics g, string[] o, float[] viTriCot, float y, Font chu, Pen but, float cao)
    {
        for (var i = 0; i < viTriCot.Length - 1 && i < o.Length; i++)
        {
            var hop = new RectangleF(viTriCot[i], y, viTriCot[i + 1] - viTriCot[i], cao);
            g.DrawRectangle(but, hop.X, hop.Y, hop.Width, hop.Height);
            using var dinhDang = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            g.DrawString(o[i], chu, Brushes.Black, new RectangleF(hop.X + 4, hop.Y, hop.Width - 8, hop.Height), dinhDang);
        }
    }
}
