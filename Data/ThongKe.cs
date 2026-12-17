using System.Globalization;
using System.Xml.Linq;

namespace QuanLyGiay.Data;

public static class ThongKe
{
    public static List<(DateTime Ngay, int SoHoaDon, decimal TongTien)> DoanhThuTheoNgay(
        XmlStore store, DateTime tuNgay, DateTime denNgay)
    {
        DateTime start = tuNgay.Date;
        DateTime end = denNgay.Date;

        return store.LayTatCa("HoaDon")
            .Select(hd => new
            {
                Ok = DateTime.TryParse((string?)hd.Element("NgayLap"), CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngay),
                Ngay = ngay.Date,
                TongTien = decimal.TryParse((string?)hd.Element("TongTien"), NumberStyles.Any, CultureInfo.InvariantCulture, out var tien) ? tien : 0m
            })
            .Where(x => x.Ok && x.Ngay >= start && x.Ngay <= end)
            .GroupBy(x => x.Ngay)
            .OrderBy(g => g.Key)
            .Select(g => (g.Key, g.Count(), g.Sum(x => x.TongTien)))
            .ToList();
    }

    public static List<(string MaSP, string TenSP, int TongSoLuong, decimal TongDoanhThu)> SanPhamBanChay(XmlStore store)
    {
        var tenSanPhams = store.LayTatCa("SanPham")
            .ToDictionary(
                sp => (string?)sp.Element("MaSP") ?? string.Empty,
                sp => (string?)sp.Element("TenSP") ?? string.Empty,
                StringComparer.Ordinal);

        return store.LayTatCa("HoaDon")
            .Elements("ChiTietHoaDon")
            .Elements("ChiTiet")
            .Select(ct => new
            {
                MaSP = (string?)ct.Element("MaSP") ?? string.Empty,
                SoLuong = int.TryParse((string?)ct.Element("SoLuong"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var sl) ? sl : 0,
                DonGia = decimal.TryParse((string?)ct.Element("DonGia"), NumberStyles.Any, CultureInfo.InvariantCulture, out var dg) ? dg : 0m
            })
            .GroupBy(x => x.MaSP)
            .Select(g => (
                MaSP: g.Key,
                TenSP: tenSanPhams.GetValueOrDefault(g.Key, string.Empty),
                TongSoLuong: g.Sum(x => x.SoLuong),
                TongDoanhThu: g.Sum(x => x.SoLuong * x.DonGia)))
            .OrderByDescending(x => x.TongSoLuong)
            .ToList();
    }

    public static List<(string MaNV, string HoTen, int SoHoaDon, decimal TongTien)> DoanhThuTheoNhanVien(XmlStore store)
    {
        var nhanViens = store.LayTatCa("NhanVien")
            .ToDictionary(
                nv => (string?)nv.Element("MaNV") ?? string.Empty,
                nv => (string?)nv.Element("HoTen") ?? string.Empty,
                StringComparer.Ordinal);

        return store.LayTatCa("HoaDon")
            .Select(hd => new
            {
                MaNV = (string?)hd.Element("MaNV") ?? string.Empty,
                TongTien = decimal.TryParse((string?)hd.Element("TongTien"), NumberStyles.Any, CultureInfo.InvariantCulture, out var tien) ? tien : 0m
            })
            .GroupBy(x => x.MaNV)
            .Select(g => (
                MaNV: g.Key,
                HoTen: nhanViens.GetValueOrDefault(g.Key, string.Empty),
                SoHoaDon: g.Count(),
                TongTien: g.Sum(x => x.TongTien)))
            .OrderByDescending(x => x.TongTien)
            .ToList();
    }

    public static List<(string MaSP, string TenSP, string Hang, string Size, string MauSac, int SoLuongTon)> TonKhoThap(
        XmlStore store, int nguong)
    {
        return store.LayTatCa("SanPham")
            .Select(sp => new
            {
                MaSP = (string?)sp.Element("MaSP") ?? string.Empty,
                TenSP = (string?)sp.Element("TenSP") ?? string.Empty,
                Hang = (string?)sp.Element("Hang") ?? string.Empty,
                Size = (string?)sp.Element("Size") ?? string.Empty,
                MauSac = (string?)sp.Element("MauSac") ?? string.Empty,
                SoLuongTon = int.TryParse((string?)sp.Element("SoLuongTon"), NumberStyles.Integer, CultureInfo.InvariantCulture, out var ton) ? ton : 0
            })
            .Where(x => x.SoLuongTon <= nguong)
            .OrderBy(x => x.SoLuongTon)
            .Select(x => (x.MaSP, x.TenSP, x.Hang, x.Size, x.MauSac, x.SoLuongTon))
            .ToList();
    }
}
