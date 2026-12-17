using System.Globalization;
using System.Xml.Linq;
using Microsoft.Data.SqlClient;

namespace QuanLyGiay.Data;

public static class SqlImporter
{
    private const string DefaultConnectionString =
        "Server=DESKTOP-QJDAMOA;Database=QuanLyGiay;Integrated Security=True;TrustServerCertificate=True";

    private static string GetConnectionString()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "ketnoi.txt");
        if (File.Exists(path))
        {
            string custom = File.ReadAllText(path).Trim();
            if (!string.IsNullOrEmpty(custom))
                return custom;
        }
        return DefaultConnectionString;
    }

    public static (bool ThanhCong, string ThongBao) NhapTuSql(XmlStore store)
    {
        XDocument danhMucDoc, sanPhamDoc, nhanVienDoc, hoaDonDoc;

        try
        {
            using var conn = new SqlConnection(GetConnectionString());
            conn.Open();

            danhMucDoc = DocDanhMuc(conn);
            sanPhamDoc = DocSanPham(conn);
            nhanVienDoc = DocNhanVien(conn);
            hoaDonDoc = DocHoaDon(conn);
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi kết nối hoặc đọc dữ liệu SQL Server:\n{ex.Message}");
        }

        (string Ten, XDocument Doc)[] docs =
        [
            ("DanhMuc", danhMucDoc),
            ("SanPham", sanPhamDoc),
            ("NhanVien", nhanVienDoc),
            ("HoaDon", hoaDonDoc)
        ];

        foreach (var (ten, doc) in docs)
        {
            var (hopLe, loi) = store.KiemTraHopLe(doc, ten);
            if (!hopLe)
                return (false, $"Dữ liệu {ten} không hợp lệ:\n{loi}");
        }

        bool coQuanLy = nhanVienDoc.Root?.Elements("NhanVien")
            .Any(e => string.Equals((string?)e.Element("Quyen"), "QuanLy", StringComparison.Ordinal)) ?? false;
        if (!coQuanLy)
            return (false, "Dữ liệu nhân viên phải có ít nhất một tài khoản quyền QuanLy.");

        string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
        string backupDir = Path.Combine(dataDir, "SaoLuu", DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture));
        Directory.CreateDirectory(backupDir);

        foreach (var (ten, _) in docs)
        {
            string src = Path.Combine(dataDir, $"{ten}.xml");
            if (File.Exists(src))
                File.Copy(src, Path.Combine(backupDir, $"{ten}.xml"), overwrite: true);
        }

        foreach (var (ten, doc) in docs)
            doc.Save(Path.Combine(dataDir, $"{ten}.xml"));

        return (true, $"Nhập dữ liệu từ SQL Server thành công.\nĐã sao lưu dữ liệu cũ tại: {backupDir}");
    }

    private static XDocument DocDanhMuc(SqlConnection conn)
    {
        var root = new XElement("DanhMucs");
        using var cmd = new SqlCommand("SELECT MaDM, TenDM, MoTa FROM DanhMuc", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            root.Add(new XElement("DanhMuc",
                new XElement("MaDM", r["MaDM"]?.ToString() ?? ""),
                new XElement("TenDM", r["TenDM"]?.ToString() ?? ""),
                new XElement("MoTa", r["MoTa"] == DBNull.Value ? "" : r["MoTa"].ToString() ?? "")
            ));
        }
        return new XDocument(root);
    }

    private static XDocument DocSanPham(SqlConnection conn)
    {
        var root = new XElement("SanPhams");
        using var cmd = new SqlCommand("SELECT MaSP, TenSP, MaDM, Hang, Size, MauSac, Gia, SoLuongTon FROM SanPham", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            root.Add(new XElement("SanPham",
                new XElement("MaSP", r["MaSP"]?.ToString() ?? ""),
                new XElement("TenSP", r["TenSP"]?.ToString() ?? ""),
                new XElement("MaDM", r["MaDM"]?.ToString() ?? ""),
                new XElement("Hang", r["Hang"]?.ToString() ?? ""),
                new XElement("Size", Convert.ToString(r["Size"], CultureInfo.InvariantCulture) ?? ""),
                new XElement("MauSac", r["MauSac"]?.ToString() ?? ""),
                new XElement("Gia", Convert.ToString(r["Gia"], CultureInfo.InvariantCulture) ?? ""),
                new XElement("SoLuongTon", Convert.ToString(r["SoLuongTon"], CultureInfo.InvariantCulture) ?? "")
            ));
        }
        return new XDocument(root);
    }

    private static XDocument DocNhanVien(SqlConnection conn)
    {
        var root = new XElement("NhanViens");
        using var cmd = new SqlCommand("SELECT MaNV, HoTen, SoDienThoai, ChucVu, TaiKhoan, MatKhau, Quyen FROM NhanVien", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            root.Add(new XElement("NhanVien",
                new XElement("MaNV", r["MaNV"]?.ToString() ?? ""),
                new XElement("HoTen", r["HoTen"]?.ToString() ?? ""),
                new XElement("SoDienThoai", r["SoDienThoai"]?.ToString() ?? ""),
                new XElement("ChucVu", r["ChucVu"]?.ToString() ?? ""),
                new XElement("TaiKhoan", r["TaiKhoan"]?.ToString() ?? ""),
                new XElement("MatKhau", r["MatKhau"]?.ToString() ?? ""),
                new XElement("Quyen", r["Quyen"]?.ToString() ?? "")
            ));
        }
        return new XDocument(root);
    }

    private static XDocument DocHoaDon(SqlConnection conn)
    {
        var chiTietByMaHD = new Dictionary<string, List<XElement>>(StringComparer.Ordinal);
        using (var cmdCt = new SqlCommand("SELECT MaHD, MaSP, SoLuong, DonGia FROM ChiTietHoaDon", conn))
        using (var rCt = cmdCt.ExecuteReader())
        {
            while (rCt.Read())
            {
                string maHD = rCt["MaHD"]?.ToString() ?? "";
                if (!chiTietByMaHD.TryGetValue(maHD, out var list))
                {
                    list = [];
                    chiTietByMaHD[maHD] = list;
                }
                list.Add(new XElement("ChiTiet",
                    new XElement("MaHD", maHD),
                    new XElement("MaSP", rCt["MaSP"]?.ToString() ?? ""),
                    new XElement("SoLuong", Convert.ToString(rCt["SoLuong"], CultureInfo.InvariantCulture) ?? ""),
                    new XElement("DonGia", Convert.ToString(rCt["DonGia"], CultureInfo.InvariantCulture) ?? "")
                ));
            }
        }

        var root = new XElement("HoaDons");
        using var cmdHd = new SqlCommand("SELECT MaHD, NgayLap, MaNV, TenKhachHang, TongTien FROM HoaDon", conn);
        using var rHd = cmdHd.ExecuteReader();
        while (rHd.Read())
        {
            string maHD = rHd["MaHD"]?.ToString() ?? "";
            string ngayLap = Convert.ToDateTime(rHd["NgayLap"], CultureInfo.InvariantCulture)
                .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

            var chiTietEl = new XElement("ChiTietHoaDon");
            if (chiTietByMaHD.TryGetValue(maHD, out var items))
                chiTietEl.Add(items);

            root.Add(new XElement("HoaDon",
                new XElement("MaHD", maHD),
                new XElement("NgayLap", ngayLap),
                new XElement("MaNV", rHd["MaNV"]?.ToString() ?? ""),
                new XElement("TenKhachHang", rHd["TenKhachHang"]?.ToString() ?? ""),
                new XElement("TongTien", Convert.ToString(rHd["TongTien"], CultureInfo.InvariantCulture) ?? ""),
                chiTietEl
            ));
        }
        return new XDocument(root);
    }
}
