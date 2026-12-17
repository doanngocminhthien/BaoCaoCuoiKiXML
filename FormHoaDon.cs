using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Xml.Linq;
using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormHoaDon : Form
{
    private readonly XmlStore _store;
    private readonly string? _maNVDangNhap;

    private readonly TextBox _txtMaHD = new() { Width = 90, ReadOnly = true };
    private readonly DateTimePicker _dtpNgayLap = new() { Width = 110, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
    private readonly ComboBox _cboNhanVien = new() { Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtKhachHang = new() { Width = 180 };

    private readonly ComboBox _cboSanPham = new() { Width = 260, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numSoLuong = new() { Width = 70, Minimum = 1, Maximum = 100000, Value = 1 };
    private readonly TextBox _txtTongTien = new() { Width = 130, ReadOnly = true, TextAlign = HorizontalAlignment.Right, Text = "0" };

    private readonly DataTable _dtChiTiet = new();
    private readonly DataGridView _gridChiTiet = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false };
    private readonly DataGridView _gridHoaDon = new() { Dock = DockStyle.Bottom, Height = 210, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, AllowUserToAddRows = false };

    public FormHoaDon(XmlStore store, string? maNVDangNhap = null, string quyen = "QuanLy")
    {
        _store = store;
        _maNVDangNhap = maNVDangNhap;
        Text = "Lập Hóa đơn";
        Size = new Size(1080, 720);
        MinimumSize = new Size(920, 600);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(12);
        UiStyle.ApplyForm(this);
        UiStyle.StyleGrid(_gridChiTiet);
        UiStyle.StyleGrid(_gridHoaDon);
        UiStyle.StyleTextBox(_txtMaHD);
        UiStyle.StyleComboBox(_cboNhanVien);
        UiStyle.StyleTextBox(_txtKhachHang);
        UiStyle.StyleComboBox(_cboSanPham);

        // 1. Trên: Thông tin hóa đơn
        var grpTop = new GroupBox
        {
            Text = "Thông tin hóa đơn",
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 8)
        };
        var panelTop = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        panelTop.Controls.Add(UiStyle.CreateFieldLabel("Mã HĐ:"));
        panelTop.Controls.Add(_txtMaHD);
        panelTop.Controls.Add(UiStyle.CreateFieldLabel("Ngày lập:"));
        panelTop.Controls.Add(_dtpNgayLap);
        panelTop.Controls.Add(UiStyle.CreateFieldLabel("Nhân viên:"));
        panelTop.Controls.Add(_cboNhanVien);
        panelTop.Controls.Add(UiStyle.CreateFieldLabel("Khách hàng:"));
        panelTop.Controls.Add(_txtKhachHang);
        grpTop.Controls.Add(panelTop);

        // 2. Giữa: Chi tiết hóa đơn
        var grpDetail = new GroupBox
        {
            Text = "Chi tiết hóa đơn",
            Dock = DockStyle.Fill,
            Padding = new Padding(10, 6, 10, 10)
        };
        var panelDetailTop = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 0, 0, 6) };
        panelDetailTop.Controls.Add(UiStyle.CreateFieldLabel("Sản phẩm:"));
        panelDetailTop.Controls.Add(_cboSanPham);
        panelDetailTop.Controls.Add(UiStyle.CreateFieldLabel("Số lượng:"));
        panelDetailTop.Controls.Add(_numSoLuong);

        var btnThemDong = new Button { Text = "Thêm vào hóa đơn" };
        var btnXoaDong = new Button { Text = "Xóa dòng" };
        var btnLuu = new Button { Text = "Lưu hóa đơn" };
        var btnInHoaDon = new Button { Text = "In hóa đơn" };
        var btnHuyHoaDon = new Button { Text = "Hủy hóa đơn" };
        UiStyle.StyleButton(btnThemDong, 130, UiStyle.ButtonRole.Primary);
        UiStyle.StyleButton(btnXoaDong, 96, UiStyle.ButtonRole.Danger);
        UiStyle.StyleButton(btnLuu, 115, UiStyle.ButtonRole.Success);
        UiStyle.StyleButton(btnInHoaDon, 105, UiStyle.ButtonRole.Secondary);
        UiStyle.StyleButton(btnHuyHoaDon, 110, UiStyle.ButtonRole.Danger);

        btnThemDong.Click += (_, _) => ThemDong();
        btnXoaDong.Click += (_, _) => XoaDong();
        btnLuu.Click += (_, _) => LuuHoaDon();
        btnInHoaDon.Click += (_, _) => InHoaDon();
        btnHuyHoaDon.Click += (_, _) => HuyHoaDon();

        panelDetailTop.Controls.Add(btnThemDong);
        panelDetailTop.Controls.Add(btnXoaDong);

        _txtTongTien.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        _txtTongTien.ForeColor = UiStyle.DangerRed;
        _txtTongTien.BackColor = Color.White;
        _txtTongTien.BorderStyle = BorderStyle.FixedSingle;
        _txtTongTien.Width = 170;
        _txtTongTien.Height = 32;

        var panelDetailBottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(0, 8, 0, 0)
        };
        if (quyen != "QuanLy")
            btnHuyHoaDon.Visible = false;
        panelDetailBottom.Controls.Add(btnHuyHoaDon);
        panelDetailBottom.Controls.Add(btnInHoaDon);
        panelDetailBottom.Controls.Add(btnLuu);
        panelDetailBottom.Controls.Add(_txtTongTien);
        panelDetailBottom.Controls.Add(new Label
        {
            Text = "Tổng tiền:",
            AutoSize = true,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = UiStyle.PrimaryBlue,
            Margin = new Padding(12, 6, 4, 0)
        });

        grpDetail.Controls.Add(_gridChiTiet);
        grpDetail.Controls.Add(panelDetailBottom);
        grpDetail.Controls.Add(panelDetailTop);

        // 3. Dưới: Danh sách hóa đơn đã lập
        _gridHoaDon.Dock = DockStyle.Fill;
        var grpHoaDon = new GroupBox
        {
            Text = "Danh sách hóa đơn đã lập",
            Dock = DockStyle.Bottom,
            Height = 230,
            Padding = new Padding(10, 6, 10, 10)
        };
        grpHoaDon.Controls.Add(_gridHoaDon);

        Controls.Add(grpDetail);
        Controls.Add(grpHoaDon);
        Controls.Add(grpTop);

        // Cấu hình bảng chi tiết
        _dtChiTiet.Columns.Add("MaSP", typeof(string));
        _dtChiTiet.Columns.Add("TenSP", typeof(string));
        _dtChiTiet.Columns.Add("SoLuong", typeof(int));
        _dtChiTiet.Columns.Add("DonGia", typeof(decimal));
        _dtChiTiet.Columns.Add("ThanhTien", typeof(decimal));
        _gridChiTiet.DataSource = _dtChiTiet;
        var viVn = CultureInfo.GetCultureInfo("vi-VN");
        _gridChiTiet.Columns["MaSP"]!.HeaderText = "Mã SP";
        _gridChiTiet.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
        _gridChiTiet.Columns["SoLuong"]!.HeaderText = "Số lượng";
        _gridChiTiet.Columns["DonGia"]!.HeaderText = "Đơn giá";
        _gridChiTiet.Columns["DonGia"]!.DefaultCellStyle.Format = "N0";
        _gridChiTiet.Columns["DonGia"]!.DefaultCellStyle.FormatProvider = viVn;
        _gridChiTiet.Columns["ThanhTien"]!.HeaderText = "Thành tiền";
        _gridChiTiet.Columns["ThanhTien"]!.DefaultCellStyle.Format = "N0";
        _gridChiTiet.Columns["ThanhTien"]!.DefaultCellStyle.FormatProvider = viVn;

        TaiNhanVien();
        TaiSanPham();
        TaoMaHDMoi();
        TaiDanhSachHoaDon();
    }

    private void TaiNhanVien()
    {
        var dt = new DataTable();
        dt.Columns.Add("MaNV", typeof(string));
        dt.Columns.Add("TenHienThi", typeof(string));
        foreach (var e in _store.LayTatCa("NhanVien"))
        {
            string ma = (string?)e.Element("MaNV") ?? "";
            string ten = (string?)e.Element("HoTen") ?? "";
            dt.Rows.Add(ma, $"{ma} - {ten}");
        }

        _cboNhanVien.DisplayMember = "TenHienThi";
        _cboNhanVien.ValueMember = "MaNV";
        _cboNhanVien.DataSource = dt;
        if (!string.IsNullOrEmpty(_maNVDangNhap))
        {
            _cboNhanVien.SelectedValue = _maNVDangNhap;
            _cboNhanVien.Enabled = false;
        }
        else
        {
            _cboNhanVien.SelectedIndex = -1;
        }
    }

    private void TaiSanPham()
    {
        var dt = new DataTable();
        dt.Columns.Add("MaSP", typeof(string));
        dt.Columns.Add("TenHienThi", typeof(string));
        dt.Columns.Add("TenSP", typeof(string));
        dt.Columns.Add("Gia", typeof(decimal));
        dt.Columns.Add("SoLuongTon", typeof(int));

        foreach (var e in _store.LayTatCa("SanPham"))
        {
            string ma = (string?)e.Element("MaSP") ?? "";
            string ten = (string?)e.Element("TenSP") ?? "";
            decimal gia = decimal.TryParse((string?)e.Element("Gia"), NumberStyles.Any, CultureInfo.InvariantCulture, out var g) ? g : 0;
            int ton = int.TryParse((string?)e.Element("SoLuongTon"), out var t) ? t : 0;
            dt.Rows.Add(ma, $"{ma} - {ten} (Tồn: {ton})", ten, gia, ton);
        }

        _cboSanPham.DataSource = dt;
        _cboSanPham.DisplayMember = "TenHienThi";
        _cboSanPham.ValueMember = "MaSP";
    }

    private void TaoMaHDMoi()
    {
        int maxSo = 0;
        foreach (var e in _store.LayTatCa("HoaDon"))
        {
            string ma = (string?)e.Element("MaHD") ?? "";
            if (ma.StartsWith("HD", StringComparison.OrdinalIgnoreCase) && int.TryParse(ma[2..], out int so) && so > maxSo)
                maxSo = so;
        }
        _txtMaHD.Text = $"HD{(maxSo + 1):D2}";
    }

    private void TaiDanhSachHoaDon()
    {
        var dt = new DataTable();
        dt.Columns.Add("Mã HĐ", typeof(string));
        dt.Columns.Add("Ngày lập", typeof(string));
        dt.Columns.Add("Nhân viên", typeof(string));
        dt.Columns.Add("Khách hàng", typeof(string));
        dt.Columns.Add("Tổng tiền", typeof(decimal));

        foreach (var e in _store.LayTatCa("HoaDon"))
        {
            decimal tong = decimal.TryParse((string?)e.Element("TongTien"), NumberStyles.Any, CultureInfo.InvariantCulture, out var t) ? t : 0;
            string ngayRaw = (string?)e.Element("NgayLap") ?? "";
            string ngayHienThi = DateTime.TryParseExact(ngayRaw, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? d.ToString("dd/MM/yyyy")
                : ngayRaw;
            dt.Rows.Add(
                (string?)e.Element("MaHD") ?? "",
                ngayHienThi,
                (string?)e.Element("MaNV") ?? "",
                (string?)e.Element("TenKhachHang") ?? "",
                tong
            );
        }
        _gridHoaDon.DataSource = dt;
        _gridHoaDon.Columns["Tổng tiền"]!.DefaultCellStyle.Format = "N0";
        _gridHoaDon.Columns["Tổng tiền"]!.DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("vi-VN");
    }

    private void ThemDong()
    {
        if (_cboSanPham.SelectedItem is not DataRowView row)
            return;

        string maSP = (string)row["MaSP"];
        string tenSP = (string)row["TenSP"];
        decimal donGia = (decimal)row["Gia"];
        int ton = (int)row["SoLuongTon"];
        int soLuong = (int)_numSoLuong.Value;

        var existing = _dtChiTiet.Rows.Cast<DataRow>().FirstOrDefault(r => (string)r["MaSP"] == maSP);
        int tongSoLuong = soLuong + (existing != null ? (int)existing["SoLuong"] : 0);

        if (tongSoLuong > ton)
        {
            MessageBox.Show($"Số lượng vượt quá tồn kho ({ton}).", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (existing != null)
        {
            existing["SoLuong"] = tongSoLuong;
            existing["ThanhTien"] = tongSoLuong * donGia;
        }
        else
        {
            _dtChiTiet.Rows.Add(maSP, tenSP, soLuong, donGia, soLuong * donGia);
        }

        CapNhatTongTien();
    }

    private void XoaDong()
    {
        if (_gridChiTiet.CurrentRow?.DataBoundItem is DataRowView row)
        {
            row.Row.Delete();
            CapNhatTongTien();
        }
    }

    private void CapNhatTongTien()
    {
        decimal tong = _dtChiTiet.Rows.Cast<DataRow>().Sum(r => (decimal)r["ThanhTien"]);
        _txtTongTien.Text = tong.ToString("N0");
    }

    private void LuuHoaDon()
    {
        if (_cboNhanVien.SelectedValue is not string maNV || string.IsNullOrWhiteSpace(maNV))
        {
            MessageBox.Show("Vui lòng chọn nhân viên lập hóa đơn.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string tenKH = _txtKhachHang.Text.Trim();
        if (string.IsNullOrWhiteSpace(tenKH))
        {
            MessageBox.Show("Vui lòng nhập tên khách hàng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_dtChiTiet.Rows.Count == 0)
        {
            MessageBox.Show("Hóa đơn phải có ít nhất một sản phẩm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Kiểm tra tồn kho thực tế từ SanPham.xml trước khi lưu
        foreach (DataRow r in _dtChiTiet.Rows)
        {
            string maSP = (string)r["MaSP"];
            int sl = (int)r["SoLuong"];
            var spElem = _store.TimTheoMa("SanPham", "MaSP", maSP);
            int ton = int.TryParse((string?)spElem?.Element("SoLuongTon"), out var t) ? t : 0;
            if (sl > ton)
            {
                MessageBox.Show($"Sản phẩm '{maSP}' không đủ tồn kho (cần {sl}, còn {ton}).", "Lỗi tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        string maHD = _txtMaHD.Text.Trim();
        decimal tongTien = _dtChiTiet.Rows.Cast<DataRow>().Sum(r => (decimal)r["ThanhTien"]);

        var hoaDonElem = new XElement("HoaDon",
            new XElement("MaHD", maHD),
            new XElement("NgayLap", _dtpNgayLap.Value.ToString("yyyy-MM-dd")),
            new XElement("MaNV", maNV),
            new XElement("TenKhachHang", tenKH),
            new XElement("TongTien", tongTien.ToString(CultureInfo.InvariantCulture)),
            new XElement("ChiTietHoaDon",
                _dtChiTiet.Rows.Cast<DataRow>().Select(r => new XElement("ChiTiet",
                    new XElement("MaHD", maHD),
                    new XElement("MaSP", (string)r["MaSP"]),
                    new XElement("SoLuong", (int)r["SoLuong"]),
                    new XElement("DonGia", ((decimal)r["DonGia"]).ToString(CultureInfo.InvariantCulture))
                ))
            )
        );

        var (ok, msg) = _store.LuuHoaDon(hoaDonElem);
        if (!ok)
        {
            MessageBox.Show(msg, "Lỗi lưu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        _txtKhachHang.Clear();
        _dtChiTiet.Clear();
        CapNhatTongTien();
        TaiSanPham();
        TaoMaHDMoi();
        TaiDanhSachHoaDon();
    }

    private void InHoaDon()
    {
        string? maHD = _gridHoaDon.CurrentRow?.Cells["Mã HĐ"].Value?.ToString();
        if (string.IsNullOrWhiteSpace(maHD))
        {
            MessageBox.Show("Vui lòng chọn một hóa đơn ở danh sách bên dưới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string htmlPath = _store.InHoaDonHtml(maHD);
            Process.Start(new ProcessStartInfo(htmlPath) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            string msg = ex.InnerException != null
                ? $"{ex.Message}\n\nChi tiết: {ex.InnerException.Message}"
                : ex.Message;
            MessageBox.Show($"Không thể in hóa đơn:\n{msg}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void HuyHoaDon()
    {
        string? maHD = _gridHoaDon.CurrentRow?.Cells["Mã HĐ"].Value?.ToString();
        if (string.IsNullOrWhiteSpace(maHD))
        {
            MessageBox.Show("Vui lòng chọn một hóa đơn ở danh sách bên dưới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc muốn hủy hóa đơn '{maHD}'? Tồn kho sẽ được hoàn lại.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var (ok, msg) = _store.HuyHoaDon(maHD);
        if (!ok)
        {
            MessageBox.Show(msg, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        TaiSanPham();
        TaiDanhSachHoaDon();
    }
}
