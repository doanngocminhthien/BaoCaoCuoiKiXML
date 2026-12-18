using System.Data;
using System.Xml.Linq;
using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormSanPham : Form
{
    private readonly XmlStore _store;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

    private readonly TextBox _txtMa = new() { Width = 110 };
    private readonly TextBox _txtTen = new() { Width = 160 };
    private readonly ComboBox _cboMaDM = new() { Width = 110, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _txtHang = new() { Width = 100 };
    private readonly NumericUpDown _numSize = new() { Width = 60, Minimum = 15, Maximum = 50, Value = 40 };
    private readonly TextBox _txtMau = new() { Width = 90 };
    private readonly NumericUpDown _numGia = new() { Width = 110, Minimum = 0, Maximum = 1000000000, Increment = 50000, Value = 100000 };
    private readonly NumericUpDown _numSoLuong = new() { Width = 70, Minimum = 0, Maximum = 100000, Value = 1 };

    private readonly TextBox _txtTimTen = new() { Width = 140 };
    private readonly TextBox _txtXPath = new() { Width = 280, Text = "//SanPham[Gia > 1000000]" };

    public FormSanPham(XmlStore store, string quyen = "QuanLy")
    {
        _store = store;
        Text = "Quản lý Sản phẩm";
        Size = new Size(1080, 640);
        MinimumSize = new Size(920, 540);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(12);
        UiStyle.ApplyForm(this);
        UiStyle.StyleGrid(_grid);
        UiStyle.StyleTextBox(_txtMa);
        UiStyle.StyleTextBox(_txtTen);
        UiStyle.StyleComboBox(_cboMaDM);
        UiStyle.StyleTextBox(_txtHang);
        UiStyle.StyleTextBox(_txtMau);
        UiStyle.StyleTextBox(_txtTimTen);
        UiStyle.StyleTextBox(_txtXPath);

        // Panel Lọc & Tìm kiếm
        var grpFilter = new GroupBox
        {
            Text = "Tìm kiếm",
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10, 6, 10, 8)
        };
        var panelFilter = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        panelFilter.Controls.Add(UiStyle.CreateFieldLabel("Tìm tên:"));
        panelFilter.Controls.Add(_txtTimTen);
        var btnTim = new Button { Text = "Tìm kiếm" };
        UiStyle.StyleButton(btnTim, 96, UiStyle.ButtonRole.Primary);
        btnTim.Click += (_, _) => LocTheoTen();
        panelFilter.Controls.Add(btnTim);

        panelFilter.Controls.Add(UiStyle.CreateFieldLabel("XPath:"));
        panelFilter.Controls.Add(_txtXPath);
        var btnLocXPath = new Button { Text = "Lọc XPath" };
        UiStyle.StyleButton(btnLocXPath, 96, UiStyle.ButtonRole.Primary);
        btnLocXPath.Click += (_, _) => LocTheoXPath();
        panelFilter.Controls.Add(btnLocXPath);
        grpFilter.Controls.Add(panelFilter);

        // Panel Ô nhập dữ liệu (TableLayoutPanel để nhãn không rớt dòng)
        var grpInput = new GroupBox
        {
            Text = "Thông tin sản phẩm",
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10, 8, 10, 10)
        };
        var panelInput = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 8
        };
        for (int i = 0; i < 4; i++)
        {
            panelInput.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            panelInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        _txtMa.Dock = DockStyle.Fill;
        _txtTen.Dock = DockStyle.Fill;
        _cboMaDM.Dock = DockStyle.Fill;
        _txtHang.Dock = DockStyle.Fill;
        _numSize.Dock = DockStyle.Fill;
        _txtMau.Dock = DockStyle.Fill;
        _numGia.Dock = DockStyle.Fill;
        _numSoLuong.Dock = DockStyle.Fill;

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Mã SP:"), 0, 0);
        panelInput.Controls.Add(_txtMa, 1, 0);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Tên SP:"), 2, 0);
        panelInput.Controls.Add(_txtTen, 3, 0);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Mã DM:"), 4, 0);
        panelInput.Controls.Add(_cboMaDM, 5, 0);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Hãng:"), 6, 0);
        panelInput.Controls.Add(_txtHang, 7, 0);

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Size:"), 0, 1);
        panelInput.Controls.Add(_numSize, 1, 1);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Màu:"), 2, 1);
        panelInput.Controls.Add(_txtMau, 3, 1);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Giá:"), 4, 1);
        panelInput.Controls.Add(_numGia, 5, 1);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Tồn:"), 6, 1);
        panelInput.Controls.Add(_numSoLuong, 7, 1);
        grpInput.Controls.Add(panelInput);

        // Panel Nút hành động
        var btnThem = new Button { Text = "Thêm" };
        var btnSua = new Button { Text = "Sửa" };
        var btnXoa = new Button { Text = "Xóa" };
        var btnLamMoi = new Button { Text = "Làm mới" };
        var btnXuatRss = new Button { Text = "Xuất RSS" };
        UiStyle.StyleButton(btnThem, 96, UiStyle.ButtonRole.Success);
        UiStyle.StyleButton(btnSua, 96, UiStyle.ButtonRole.Primary);
        UiStyle.StyleButton(btnXoa, 96, UiStyle.ButtonRole.Danger);
        UiStyle.StyleButton(btnLamMoi, 96, UiStyle.ButtonRole.Secondary);
        UiStyle.StyleButton(btnXuatRss, 96, UiStyle.ButtonRole.Secondary);

        btnThem.Click += (_, _) => Them();
        btnSua.Click += (_, _) => Sua();
        btnXoa.Click += (_, _) => Xoa();
        btnLamMoi.Click += (_, _) => LamMoi();
        btnXuatRss.Click += (_, _) => XuatRss();

        var panelButtons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 8, 0, 8) };
        panelButtons.Controls.AddRange([btnThem, btnSua, btnXoa, btnLamMoi, btnXuatRss]);
        if (quyen != "QuanLy")
        {
            btnThem.Visible = false;
            btnSua.Visible = false;
            btnXoa.Visible = false;
            btnXuatRss.Visible = false;
        }

        _grid.SelectionChanged += (_, _) => DoDuLieuLenO();

        Controls.Add(_grid);
        Controls.Add(panelButtons);
        Controls.Add(grpInput);
        Controls.Add(grpFilter);

        TaiDanhSachDanhMuc();
        TaiDuLieu();
    }

    private void TaiDanhSachDanhMuc()
    {
        _cboMaDM.Items.Clear();
        var dms = _store.LayTatCa("DanhMuc");
        foreach (var dm in dms)
        {
            string? ma = (string?)dm.Element("MaDM");
            if (!string.IsNullOrEmpty(ma)) _cboMaDM.Items.Add(ma);
        }
        if (_cboMaDM.Items.Count > 0) _cboMaDM.SelectedIndex = 0;
    }

    private void HienThiLenLuoi(IEnumerable<XElement> items)
    {
        var dt = new DataTable();
        dt.Columns.Add("MaSP", typeof(string));
        dt.Columns.Add("TenSP", typeof(string));
        dt.Columns.Add("MaDM", typeof(string));
        dt.Columns.Add("Hang", typeof(string));
        dt.Columns.Add("Size", typeof(int));
        dt.Columns.Add("MauSac", typeof(string));
        dt.Columns.Add("Gia", typeof(decimal));
        dt.Columns.Add("SoLuongTon", typeof(int));

        foreach (var el in items)
        {
            dt.Rows.Add(
                (string?)el.Element("MaSP"),
                (string?)el.Element("TenSP"),
                (string?)el.Element("MaDM"),
                (string?)el.Element("Hang"),
                (int?)el.Element("Size") ?? 0,
                (string?)el.Element("MauSac"),
                (decimal?)el.Element("Gia") ?? 0m,
                (int?)el.Element("SoLuongTon") ?? 0
            );
        }
        _grid.DataSource = dt;
        _grid.Columns["MaSP"]!.HeaderText = "Mã SP";
        _grid.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
        _grid.Columns["MaDM"]!.HeaderText = "Mã DM";
        _grid.Columns["Hang"]!.HeaderText = "Hãng";
        _grid.Columns["Size"]!.HeaderText = "Size";
        _grid.Columns["MauSac"]!.HeaderText = "Màu sắc";
        _grid.Columns["Gia"]!.HeaderText = "Giá";
        _grid.Columns["Gia"]!.DefaultCellStyle.Format = "N0";
        _grid.Columns["Gia"]!.DefaultCellStyle.FormatProvider = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        _grid.Columns["SoLuongTon"]!.HeaderText = "Tồn kho";
    }

    private void TaiDuLieu() => HienThiLenLuoi(_store.LayTatCa("SanPham"));

    private void LocTheoTen()
    {
        string tuKhoa = _txtTimTen.Text.Trim();
        if (string.IsNullOrEmpty(tuKhoa))
        {
            TaiDuLieu();
            return;
        }
        var ds = _store.LayTatCa("SanPham")
            .Where(e => ((string?)e.Element("TenSP"))?.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) == true);
        HienThiLenLuoi(ds);
    }

    private void LocTheoXPath()
    {
        string xpath = _txtXPath.Text.Trim();
        var (ketQua, loi) = _store.TruyVanXPath("SanPham", xpath);
        if (loi != null)
        {
            MessageBox.Show(loi, "Lỗi XPath", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        HienThiLenLuoi(ketQua);
    }

    private void DoDuLieuLenO()
    {
        if (_grid.CurrentRow?.DataBoundItem is DataRowView row)
        {
            _txtMa.Text = row["MaSP"].ToString();
            _txtTen.Text = row["TenSP"].ToString();
            _cboMaDM.SelectedItem = row["MaDM"].ToString();
            _txtHang.Text = row["Hang"].ToString();
            if (int.TryParse(row["Size"].ToString(), out int size) && size >= _numSize.Minimum && size <= _numSize.Maximum)
                _numSize.Value = size;
            _txtMau.Text = row["MauSac"].ToString();
            if (decimal.TryParse(row["Gia"].ToString(), out decimal gia) && gia >= _numGia.Minimum && gia <= _numGia.Maximum)
                _numGia.Value = gia;
            if (int.TryParse(row["SoLuongTon"].ToString(), out int sl) && sl >= _numSoLuong.Minimum && sl <= _numSoLuong.Maximum)
                _numSoLuong.Value = sl;
        }
    }

    private void LamMoi()
    {
        _txtMa.Clear();
        _txtTen.Clear();
        _txtHang.Clear();
        _txtMau.Clear();
        _txtTimTen.Clear();
        TaiDanhSachDanhMuc();
        TaiDuLieu();
    }

    private XElement TaoPhanTuTuNhap() => new("SanPham",
        new XElement("MaSP", _txtMa.Text.Trim()),
        new XElement("TenSP", _txtTen.Text.Trim()),
        new XElement("MaDM", _cboMaDM.SelectedItem?.ToString() ?? string.Empty),
        new XElement("Hang", _txtHang.Text.Trim()),
        new XElement("Size", (int)_numSize.Value),
        new XElement("MauSac", _txtMau.Text.Trim()),
        new XElement("Gia", _numGia.Value),
        new XElement("SoLuongTon", (int)_numSoLuong.Value)
    );

    private void Them()
    {
        var item = TaoPhanTuTuNhap();
        var (ok, msg) = _store.Them("SanPham", item);
        MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (ok) LamMoi();
    }

    private void Sua()
    {
        var item = TaoPhanTuTuNhap();
        var (ok, msg) = _store.Sua("SanPham", "MaSP", _txtMa.Text.Trim(), item);
        MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (ok) LamMoi();
    }

    private void Xoa()
    {
        string ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            MessageBox.Show("Vui lòng chọn hoặc nhập mã sản phẩm cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var (ok, msg) = _store.Xoa("SanPham", "MaSP", ma);
            MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) LamMoi();
        }
    }

    private void XuatRss()
    {
        try
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "RSS (*.xml)|*.xml",
                FileName = "SanPham_RSS.xml"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            _store.XuatRss(sfd.FileName);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });

            if (MessageBox.Show("Bạn có muốn xem thêm dạng trang web (đã biến đổi bằng XSLT) không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string htmlPath = _store.XuatRssHtml(sfd.FileName);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(htmlPath) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi xuất RSS: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
