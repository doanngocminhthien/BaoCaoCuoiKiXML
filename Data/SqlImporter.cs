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

    public static (bool ThanhCong, string ThongBao) XuatSangSql(XmlStore store)
    {
        string dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
        string[] tens = ["DanhMuc", "SanPham", "NhanVien", "HoaDon"];
        var docs = new Dictionary<string, XDocument>(StringComparer.Ordinal);

        try
        {
            foreach (string ten in tens)
                docs[ten] = XDocument.Load(Path.Combine(dataDir, $"{ten}.xml"));
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi đọc file XML:\n{ex.Message}");
        }

        foreach (string ten in tens)
        {
            var (hopLe, loi) = store.KiemTraHopLe(docs[ten], ten);
            if (!hopLe)
                return (false, $"Dữ liệu {ten} không hợp lệ:\n{loi}");
        }

        using var conn = new SqlConnection(GetConnectionString());
        conn.Open();
        using var tx = conn.BeginTransaction();

        try
        {
            foreach (string bang in new[] { "ChiTietHoaDon", "HoaDon", "SanPham", "NhanVien", "DanhMuc" })
                Chay(conn, tx, $"DELETE FROM {bang}");

            int dmCount = 0, nvCount = 0, spCount = 0, hdCount = 0, ctCount = 0;

            foreach (var e in docs["DanhMuc"].Root?.Elements("DanhMuc") ?? [])
            {
                Chay(conn, tx,
                    "INSERT INTO DanhMuc (MaDM, TenDM, MoTa) VALUES (@MaDM, @TenDM, @MoTa)",
                    new SqlParameter("@MaDM", (string?)e.Element("MaDM") ?? ""),
                    new SqlParameter("@TenDM", (string?)e.Element("TenDM") ?? ""),
                    new SqlParameter("@MoTa", (string?)e.Element("MoTa") ?? ""));
                dmCount++;
            }

            foreach (var e in docs["NhanVien"].Root?.Elements("NhanVien") ?? [])
            {
                Chay(conn, tx,
                    "INSERT INTO NhanVien (MaNV, HoTen, SoDienThoai, ChucVu, TaiKhoan, MatKhau, Quyen) VALUES (@MaNV, @HoTen, @SoDienThoai, @ChucVu, @TaiKhoan, @MatKhau, @Quyen)",
                    new SqlParameter("@MaNV", (string?)e.Element("MaNV") ?? ""),
                    new SqlParameter("@HoTen", (string?)e.Element("HoTen") ?? ""),
                    new SqlParameter("@SoDienThoai", (string?)e.Element("SoDienThoai") ?? ""),
                    new SqlParameter("@ChucVu", (string?)e.Element("ChucVu") ?? ""),
                    new SqlParameter("@TaiKhoan", (string?)e.Element("TaiKhoan") ?? ""),
                    new SqlParameter("@MatKhau", (string?)e.Element("MatKhau") ?? ""),
                    new SqlParameter("@Quyen", (string?)e.Element("Quyen") ?? ""));
                nvCount++;
            }

            foreach (var e in docs["SanPham"].Root?.Elements("SanPham") ?? [])
            {
                Chay(conn, tx,
                    "INSERT INTO SanPham (MaSP, TenSP, MaDM, Hang, Size, MauSac, Gia, SoLuongTon) VALUES (@MaSP, @TenSP, @MaDM, @Hang, @Size, @MauSac, @Gia, @SoLuongTon)",
                    new SqlParameter("@MaSP", (string?)e.Element("MaSP") ?? ""),
                    new SqlParameter("@TenSP", (string?)e.Element("TenSP") ?? ""),
                    new SqlParameter("@MaDM", (string?)e.Element("MaDM") ?? ""),
                    new SqlParameter("@Hang", (string?)e.Element("Hang") ?? ""),
                    new SqlParameter("@Size", int.Parse((string?)e.Element("Size") ?? "0", CultureInfo.InvariantCulture)),
                    new SqlParameter("@MauSac", (string?)e.Element("MauSac") ?? ""),
                    new SqlParameter("@Gia", decimal.Parse((string?)e.Element("Gia") ?? "0", CultureInfo.InvariantCulture)),
                    new SqlParameter("@SoLuongTon", int.Parse((string?)e.Element("SoLuongTon") ?? "0", CultureInfo.InvariantCulture)));
                spCount++;
            }

            foreach (var e in docs["HoaDon"].Root?.Elements("HoaDon") ?? [])
            {
                Chay(conn, tx,
                    "INSERT INTO HoaDon (MaHD, NgayLap, MaNV, TenKhachHang, TongTien) VALUES (@MaHD, @NgayLap, @MaNV, @TenKhachHang, @TongTien)",
                    new SqlParameter("@MaHD", (string?)e.Element("MaHD") ?? ""),
                    new SqlParameter("@NgayLap", DateTime.ParseExact((string?)e.Element("NgayLap") ?? "", "yyyy-MM-dd", CultureInfo.InvariantCulture)),
                    new SqlParameter("@MaNV", (string?)e.Element("MaNV") ?? ""),
                    new SqlParameter("@TenKhachHang", (string?)e.Element("TenKhachHang") ?? ""),
                    new SqlParameter("@TongTien", decimal.Parse((string?)e.Element("TongTien") ?? "0", CultureInfo.InvariantCulture)));
                hdCount++;

                foreach (var ct in e.Element("ChiTietHoaDon")?.Elements("ChiTiet") ?? [])
                {
                    Chay(conn, tx,
                        "INSERT INTO ChiTietHoaDon (MaHD, MaSP, SoLuong, DonGia) VALUES (@MaHD, @MaSP, @SoLuong, @DonGia)",
                        new SqlParameter("@MaHD", (string?)ct.Element("MaHD") ?? ""),
                        new SqlParameter("@MaSP", (string?)ct.Element("MaSP") ?? ""),
                        new SqlParameter("@SoLuong", int.Parse((string?)ct.Element("SoLuong") ?? "0", CultureInfo.InvariantCulture)),
                        new SqlParameter("@DonGia", decimal.Parse((string?)ct.Element("DonGia") ?? "0", CultureInfo.InvariantCulture)));
                    ctCount++;
                }
            }

            tx.Commit();
            return (true, $"Đã xuất {dmCount} danh mục, {nvCount} nhân viên, {spCount} sản phẩm, {hdCount} hóa đơn, {ctCount} chi tiết hóa đơn sang SQL Server.");
        }
        catch (Exception ex)
        {
            try { tx.Rollback(); } catch { }
            return (false, $"Đã hoàn tác, dữ liệu SQL Server không bị thay đổi. Chi tiết: {ex.Message}");
        }
    }

    // Thực thi một câu lệnh SQL có tham số trong transaction hiện tại.
    private static void Chay(SqlConnection conn, SqlTransaction tx, string sql, params SqlParameter[] ps)
    {
        using var cmd = new SqlCommand(sql, conn, tx);
        if (ps.Length > 0)
            cmd.Parameters.AddRange(ps);
        cmd.ExecuteNonQuery();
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
