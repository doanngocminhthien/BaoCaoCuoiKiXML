using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace QuanLyGiay.Data;

public class XmlStore
{
    private readonly string _dataDir;

    public XmlStore(string? dataDir = null)
    {
        _dataDir = dataDir ?? Path.Combine(AppContext.BaseDirectory, "Data");
    }

    public XDocument Doc(string tenFile)
    {
        string xmlPath = GetXmlPath(tenFile);
        if (!File.Exists(xmlPath))
            throw new FileNotFoundException($"Không tìm thấy file dữ liệu: {xmlPath}");

        return XDocument.Load(xmlPath);
    }

    public List<XElement> LayTatCa(string tenFile)
        => Doc(tenFile).Root?.Elements().ToList() ?? [];

    public XElement? TimTheoMa(string tenFile, string tenTruongMa, string ma)
        => Doc(tenFile).Root?.Elements()
            .FirstOrDefault(e => string.Equals((string?)e.Element(tenTruongMa), ma, StringComparison.Ordinal));

    public (bool HopLe, string Loi) KiemTraKhoaNgoai(string tenFile, XElement? phanTu, string? maXoa = null)
    {
        string ten = Path.GetFileNameWithoutExtension(tenFile);
        if (ten.Equals("SanPham", StringComparison.OrdinalIgnoreCase) && phanTu != null)
        {
            string? maDM = (string?)phanTu.Element("MaDM");
            if (!string.IsNullOrWhiteSpace(maDM))
            {
                bool tonTaiDM = Doc("DanhMuc").Root?.Elements("DanhMuc")
                    .Any(e => string.Equals((string?)e.Element("MaDM"), maDM, StringComparison.Ordinal)) ?? false;
                if (!tonTaiDM)
                    return (false, $"Mã danh mục '{maDM}' không tồn tại trong Danh mục.");
            }
        }
        else if (ten.Equals("DanhMuc", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(maXoa))
        {
            bool dangDung = Doc("SanPham").Root?.Elements("SanPham")
                .Any(e => string.Equals((string?)e.Element("MaDM"), maXoa, StringComparison.Ordinal)) ?? false;
            if (dangDung)
                return (false, $"Không thể xóa danh mục '{maXoa}' vì vẫn còn sản phẩm thuộc danh mục này.");
        }
        else if (ten.Equals("NhanVien", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(maXoa))
        {
            bool dangDung = Doc("HoaDon").Root?.Elements("HoaDon")
                .Any(e => string.Equals((string?)e.Element("MaNV"), maXoa, StringComparison.Ordinal)) ?? false;
            if (dangDung)
                return (false, $"Không thể xóa nhân viên '{maXoa}' vì nhân viên này đã lập hóa đơn.");
        }
        else if (ten.Equals("SanPham", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(maXoa))
        {
            bool dangDung = Doc("HoaDon").Root?.Elements("HoaDon")
                .Elements("ChiTietHoaDon")
                .Elements("ChiTiet")
                .Any(e => string.Equals((string?)e.Element("MaSP"), maXoa, StringComparison.Ordinal)) ?? false;
            if (dangDung)
                return (false, $"Không thể xóa sản phẩm '{maXoa}' vì sản phẩm đã có trong hóa đơn.");
        }
        return (true, string.Empty);
    }

    public (bool ThanhCong, string ThongBao) Them(string tenFile, XElement phanTuMoi)
    {
        var (fkHopLe, fkLoi) = KiemTraKhoaNgoai(tenFile, phanTuMoi);
        if (!fkHopLe)
            return (false, fkLoi);

        XDocument doc = Doc(tenFile);
        if (doc.Root is null)
            return (false, "File XML không có phần tử gốc.");

        doc.Root.Add(phanTuMoi);
        return KiemTraVaLuu(doc, tenFile, "Thêm mới thành công.");
    }

    public (bool ThanhCong, string ThongBao) Sua(string tenFile, string tenTruongMa, string ma, XElement phanTuMoi)
    {
        var (fkHopLe, fkLoi) = KiemTraKhoaNgoai(tenFile, phanTuMoi);
        if (!fkHopLe)
            return (false, fkLoi);

        XDocument doc = Doc(tenFile);
        XElement? target = doc.Root?.Elements()
            .FirstOrDefault(e => string.Equals((string?)e.Element(tenTruongMa), ma, StringComparison.Ordinal));

        if (target is null)
            return (false, $"Không tìm thấy bản ghi có mã '{ma}'.");

        target.ReplaceWith(phanTuMoi);
        return KiemTraVaLuu(doc, tenFile, "Cập nhật thành công.");
    }

    public (bool ThanhCong, string ThongBao) Xoa(string tenFile, string tenTruongMa, string ma)
    {
        var (fkHopLe, fkLoi) = KiemTraKhoaNgoai(tenFile, null, ma);
        if (!fkHopLe)
            return (false, fkLoi);

        XDocument doc = Doc(tenFile);
        XElement? target = doc.Root?.Elements()
            .FirstOrDefault(e => string.Equals((string?)e.Element(tenTruongMa), ma, StringComparison.Ordinal));

        if (target is null)
            return (false, $"Không tìm thấy bản ghi có mã '{ma}'.");

        target.Remove();
        return KiemTraVaLuu(doc, tenFile, "Xóa thành công.");
    }

    public (bool HopLe, string Loi) KiemTraHopLe(XDocument doc, string tenFile)
    {
        string xsdPath = GetXsdPath(tenFile);
        if (!File.Exists(xsdPath))
            return (false, $"Không tìm thấy file lược đồ XSD: {xsdPath}");

        var schemas = new XmlSchemaSet();
        schemas.Add(string.Empty, xsdPath);

        var errors = new List<string>();
        doc.Validate(schemas, (_, e) =>
        {
            errors.Add(DichLoiXsd(e.Message));
        });

        return errors.Count == 0
            ? (true, string.Empty)
            : (false, "Dữ liệu không hợp lệ:\n- " + string.Join("\n- ", errors));
    }

    private static readonly Dictionary<string, string> NhanPhanTu = new(StringComparer.Ordinal)
    {
        ["MaDM"] = "Mã danh mục",
        ["TenDM"] = "Tên danh mục",
        ["MoTa"] = "Mô tả",
        ["MaHD"] = "Mã hóa đơn",
        ["NgayLap"] = "Ngày lập",
        ["MaNV"] = "Mã nhân viên",
        ["TenKhachHang"] = "Tên khách hàng",
        ["TongTien"] = "Tổng tiền",
        ["ChiTietHoaDon"] = "Chi tiết hóa đơn",
        ["ChiTiet"] = "Chi tiết",
        ["MaSP"] = "Mã sản phẩm",
        ["SoLuong"] = "Số lượng",
        ["DonGia"] = "Đơn giá",
        ["HoTen"] = "Họ tên",
        ["SoDienThoai"] = "Số điện thoại",
        ["ChucVu"] = "Chức vụ",
        ["TaiKhoan"] = "Tài khoản",
        ["MatKhau"] = "Mật khẩu",
        ["Quyen"] = "Quyền",
        ["TenSP"] = "Tên sản phẩm",
        ["Hang"] = "Hãng",
        ["Size"] = "Size",
        ["MauSac"] = "Màu sắc",
        ["Gia"] = "Giá",
        ["SoLuongTon"] = "Số lượng tồn"
    };

    private static string DichLoiXsd(string message)
    {
        if (message.Contains("duplicate key sequence", StringComparison.OrdinalIgnoreCase))
        {
            var m = System.Text.RegularExpressions.Regex.Match(message, @"duplicate key sequence '([^']*)'");
            return m.Success ? $"Mã '{m.Groups[1].Value}' đã tồn tại, không được trùng." : "Mã đã tồn tại, không được trùng.";
        }

        if (message.Contains("keyref", StringComparison.OrdinalIgnoreCase))
        {
            var m = System.Text.RegularExpressions.Regex.Match(message, @"key sequence '([^']*)'");
            return m.Success ? $"Mã '{m.Groups[1].Value}' không tồn tại trong danh mục liên quan." : "Mã không tồn tại trong danh mục liên quan.";
        }

        var elemMatch = System.Text.RegularExpressions.Regex.Match(message, @"The '([^']+)' element is invalid");
        string tenPhanTu = elemMatch.Success ? elemMatch.Groups[1].Value : string.Empty;
        string nhan = string.IsNullOrEmpty(tenPhanTu)
            ? "Dữ liệu"
            : NhanPhanTu.GetValueOrDefault(tenPhanTu, tenPhanTu);

        if (message.Contains("MinLength", StringComparison.OrdinalIgnoreCase))
            return $"{nhan} không được để trống.";
        if (message.Contains("Pattern", StringComparison.OrdinalIgnoreCase))
            return $"{nhan} sai định dạng.";
        if (message.Contains("MinExclusive", StringComparison.OrdinalIgnoreCase))
            return $"{nhan} phải lớn hơn 0.";
        if (message.Contains("MinInclusive", StringComparison.OrdinalIgnoreCase))
            return tenPhanTu == "Size" ? $"{nhan} phải từ 15 đến 50." : $"{nhan} không được nhỏ hơn 0.";
        if (message.Contains("MaxLength", StringComparison.OrdinalIgnoreCase))
            return $"{nhan} vượt quá độ dài cho phép.";
        if (message.Contains("MaxInclusive", StringComparison.OrdinalIgnoreCase))
            return tenPhanTu == "Size" ? $"{nhan} phải từ 15 đến 50." : $"{nhan} vượt quá giá trị cho phép.";

        return $"{nhan} không hợp lệ.";
    }

    public (List<XElement> KetQua, string? Loi) TruyVanXPath(string tenFile, string bieuThucXPath)
    {
        if (string.IsNullOrWhiteSpace(bieuThucXPath))
            return ([], "Biểu thức XPath không được để trống.");

        try
        {
            XDocument doc = Doc(tenFile);
            return (doc.XPathSelectElements(bieuThucXPath).ToList(), null);
        }
        catch (XPathException ex)
        {
            return ([], $"Biểu thức XPath sai cú pháp: {ex.Message}");
        }
        catch (Exception ex)
        {
            return ([], $"Lỗi khi truy vấn XPath: {ex.Message}");
        }
    }

    private (bool ThanhCong, string ThongBao) KiemTraVaLuu(XDocument doc, string tenFile, string thongBaoThanhCong)
    {
        var (hopLe, loi) = KiemTraHopLe(doc, tenFile);
        if (!hopLe)
            return (false, loi);

        doc.Save(GetXmlPath(tenFile));
        return (true, thongBaoThanhCong);
    }

    public (bool ThanhCong, string ThongBao) HuyHoaDon(string maHD)
    {
        XDocument hoaDonDoc = Doc("HoaDon");
        XElement? hoaDon = hoaDonDoc.Root?.Elements("HoaDon")
            .FirstOrDefault(e => string.Equals((string?)e.Element("MaHD"), maHD, StringComparison.Ordinal));
        if (hoaDon is null)
            return (false, $"Không tìm thấy hóa đơn có mã '{maHD}'.");

        XDocument sanPhamDoc = Doc("SanPham");
        foreach (XElement ct in hoaDon.Element("ChiTietHoaDon")?.Elements("ChiTiet") ?? [])
        {
            string? maSP = (string?)ct.Element("MaSP");
            int soLuong = (int?)ct.Element("SoLuong") ?? 0;
            XElement? sp = sanPhamDoc.Root?.Elements("SanPham")
                .FirstOrDefault(e => string.Equals((string?)e.Element("MaSP"), maSP, StringComparison.Ordinal));
            if (sp is null)
                return (false, $"Không tìm thấy sản phẩm có mã '{maSP}'.");

            int ton = (int?)sp.Element("SoLuongTon") ?? 0;
            sp.SetElementValue("SoLuongTon", ton + soLuong);
        }

        hoaDon.Remove();

        var (spHopLe, spLoi) = KiemTraHopLe(sanPhamDoc, "SanPham");
        if (!spHopLe)
            return (false, spLoi);

        var (hdHopLe, hdLoi) = KiemTraHopLe(hoaDonDoc, "HoaDon");
        if (!hdHopLe)
            return (false, hdLoi);

        sanPhamDoc.Save(GetXmlPath("SanPham"));
        hoaDonDoc.Save(GetXmlPath("HoaDon"));
        return (true, "Hủy hóa đơn thành công.");
    }

    public (bool ThanhCong, string ThongBao) LuuHoaDon(XElement hoaDonMoi)
    {
        XDocument hoaDonDoc = Doc("HoaDon");
        if (hoaDonDoc.Root is null)
            return (false, "File XML hóa đơn không có phần tử gốc.");

        XDocument sanPhamDoc = Doc("SanPham");
        foreach (var ct in hoaDonMoi.Element("ChiTietHoaDon")?.Elements("ChiTiet") ?? [])
        {
            string? maSP = (string?)ct.Element("MaSP");
            int sl = (int?)ct.Element("SoLuong") ?? 0;
            var spElem = sanPhamDoc.Root?.Elements("SanPham")
                .FirstOrDefault(e => string.Equals((string?)e.Element("MaSP"), maSP, StringComparison.Ordinal));
            if (spElem is null)
                return (false, $"Không tìm thấy sản phẩm '{maSP}'.");

            int ton = (int?)spElem.Element("SoLuongTon") ?? 0;
            if (sl > ton)
                return (false, $"Sản phẩm '{maSP}' không đủ tồn kho (cần {sl}, còn {ton}).");

            spElem.SetElementValue("SoLuongTon", ton - sl);
        }

        hoaDonDoc.Root.Add(hoaDonMoi);

        var (spHopLe, spLoi) = KiemTraHopLe(sanPhamDoc, "SanPham");
        if (!spHopLe)
            return (false, spLoi);

        var (hdHopLe, hdLoi) = KiemTraHopLe(hoaDonDoc, "HoaDon");
        if (!hdHopLe)
            return (false, hdLoi);

        sanPhamDoc.Save(GetXmlPath("SanPham"));
        hoaDonDoc.Save(GetXmlPath("HoaDon"));
        return (true, "Lưu hóa đơn thành công.");
    }

    private string GetXmlPath(string tenFile)
        => Path.Combine(_dataDir, Path.ChangeExtension(tenFile, ".xml"));

    private string GetXsdPath(string tenFile)
        => Path.Combine(_dataDir, Path.ChangeExtension(tenFile, ".xsd"));

    public string InHoaDonHtml(string maHD)
    {
        string xsltPath = Path.Combine(_dataDir, "HoaDon.xslt");
        string outputPath = Path.Combine(Path.GetTempPath(), $"HoaDon_{maHD}.html");

        var xslt = new XslCompiledTransform();
        xslt.Load(xsltPath, new XsltSettings(enableDocumentFunction: true, enableScript: false), new XmlUrlResolver());

        var args = new XsltArgumentList();
        args.AddParam("maHD", "", maHD);
        args.AddParam("dataDir", "", new Uri(Path.Combine(AppContext.BaseDirectory, "Data") + Path.DirectorySeparatorChar).AbsoluteUri);

        using var reader = XmlReader.Create(GetXmlPath("HoaDon"));
        using var writer = XmlWriter.Create(outputPath, xslt.OutputSettings);
        xslt.Transform(reader, args, writer, new XmlUrlResolver());
        return outputPath;
    }

    public void XuatRss(string duongDan)
    {
        var danhMucs = LayTatCa("DanhMuc")
            .Where(dm => !string.IsNullOrEmpty((string?)dm.Element("MaDM")))
            .ToDictionary(
                dm => (string)dm.Element("MaDM")!,
                dm => (string?)dm.Element("TenDM") ?? "");

        string lastBuildDate = DateTime.UtcNow.ToString("r", System.Globalization.CultureInfo.InvariantCulture);
        var viCulture = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");

        var items = LayTatCa("SanPham")
            .Where(sp => ((int?)sp.Element("SoLuongTon") ?? 0) > 0)
            .Select(sp =>
            {
                string maSP = (string?)sp.Element("MaSP") ?? "";
                string tenSP = (string?)sp.Element("TenSP") ?? "";
                string hang = (string?)sp.Element("Hang") ?? "";
                string maDM = (string?)sp.Element("MaDM") ?? "";
                string size = (string?)sp.Element("Size") ?? "";
                string mauSac = (string?)sp.Element("MauSac") ?? "";
                decimal gia = (decimal?)sp.Element("Gia") ?? 0;
                int ton = (int?)sp.Element("SoLuongTon") ?? 0;
                string tenDM = danhMucs.TryGetValue(maDM, out var dm) ? dm : maDM;

                return new XElement("item",
                    new XElement("title", $"{tenSP} - {hang}"),
                    new XElement("description", $"Giá: {gia.ToString("N0", viCulture)} đ | Size {size} | Màu {mauSac} | Còn {ton}"),
                    new XElement("category", tenDM),
                    new XElement("guid", new XAttribute("isPermaLink", "false"), maSP),
                    new XElement("pubDate", lastBuildDate)
                );
            });

        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("rss",
                new XAttribute("version", "2.0"),
                new XElement("channel",
                    new XElement("title", "Cửa hàng bán giày - Sản phẩm"),
                    new XElement("link", "http://localhost/cuahanggiay"),
                    new XElement("description", "Danh sách sản phẩm đang bán"),
                    new XElement("language", "vi-vn"),
                    new XElement("lastBuildDate", lastBuildDate),
                    items
                )
            )
        );

        doc.Save(duongDan);
    }

    public string XuatRssHtml(string duongDanRss)
    {
        string xsltPath = Path.Combine(_dataDir, "Rss.xslt");
        string outputPath = Path.ChangeExtension(duongDanRss, ".html");

        var xslt = new XslCompiledTransform();
        xslt.Load(xsltPath);

        using var reader = XmlReader.Create(duongDanRss);
        using var writer = XmlWriter.Create(outputPath, xslt.OutputSettings);
        xslt.Transform(reader, writer);
        return outputPath;
    }
}
