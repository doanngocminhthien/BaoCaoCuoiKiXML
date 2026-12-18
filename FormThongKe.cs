using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormThongKe : Form
{
    private readonly XmlStore _store;

    private readonly DateTimePicker _dtpTuNgay = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 120 };
    private readonly DateTimePicker _dtpDenNgay = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Width = 120 };
    private readonly DataGridView _gridDoanhThu = TaoGrid();
    private readonly Label _lblTongDoanhThu = new() { Dock = DockStyle.Bottom, Height = 32, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 10, 0), Font = new Font("Segoe UI", 10, FontStyle.Bold) };

    private readonly DataGridView _gridBanChay = TaoGrid();
    private readonly DataGridView _gridNhanVien = TaoGrid();

    private readonly NumericUpDown _numNguong = new() { Minimum = 0, Maximum = 100000, Value = 5, Width = 80 };
    private readonly DataGridView _gridTonKho = TaoGrid();

    public FormThongKe(XmlStore store)
    {
        _store = store;
        Text = "Thống kê";
        Size = new Size(960, 600);
        MinimumSize = new Size(800, 480);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(12);
        UiStyle.ApplyForm(this);

        _dtpTuNgay.Value = DateTime.Today.AddDays(-30);
        _dtpDenNgay.Value = DateTime.Today;

        var tabs = new TabControl { Dock = DockStyle.Fill };
        tabs.TabPages.Add(TaoTabDoanhThu());
        tabs.TabPages.Add(TaoTab("Sản phẩm bán chạy", _gridBanChay));
        tabs.TabPages.Add(TaoTab("Doanh thu theo nhân viên", _gridNhanVien));
        tabs.TabPages.Add(TaoTabTonKho());

        Controls.Add(tabs);

        TaiDoanhThu();
        TaiSanPhamBanChay();
        TaiDoanhThuNhanVien();
        TaiTonKhoThap();
    }

    private static DataGridView TaoGrid()
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        };
        UiStyle.StyleGrid(grid);
        return grid;
    }

    private TabPage TaoTab(string title, DataGridView grid)
    {
        var page = new TabPage(title) { Padding = new Padding(8), BackColor = UiStyle.FormBg };
        var btnLamMoi = new Button { Text = "Làm mới" };
        UiStyle.StyleButton(btnLamMoi, 96, UiStyle.ButtonRole.Primary);
        btnLamMoi.Click += (_, _) =>
        {
            if (grid == _gridBanChay) TaiSanPhamBanChay();
            else if (grid == _gridNhanVien) TaiDoanhThuNhanVien();
        };
        var panelTop = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(0, 0, 0, 8) };
        panelTop.Controls.Add(btnLamMoi);
        page.Controls.Add(grid);
        page.Controls.Add(panelTop);
        return page;
    }

    private TabPage TaoTabDoanhThu()
    {
        var page = new TabPage("Doanh thu") { Padding = new Padding(8), BackColor = UiStyle.FormBg };

        var btnThongKe = new Button { Text = "Thống kê", Margin = new Padding(15, 0, 0, 0) };
        UiStyle.StyleButton(btnThongKe, 96, UiStyle.ButtonRole.Primary);
        btnThongKe.Click += (_, _) => TaiDoanhThu();

        var panelTop = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
        panelTop.Controls.Add(new Label { Text = "Từ ngày:", AutoSize = true, Margin = new Padding(0, 5, 5, 0) });
        panelTop.Controls.Add(_dtpTuNgay);
        panelTop.Controls.Add(new Label { Text = "Đến ngày:", AutoSize = true, Margin = new Padding(15, 5, 5, 0) });
        panelTop.Controls.Add(_dtpDenNgay);
        panelTop.Controls.Add(btnThongKe);

        page.Controls.Add(_gridDoanhThu);
        page.Controls.Add(_lblTongDoanhThu);
        page.Controls.Add(panelTop);
        return page;
    }

    private TabPage TaoTabTonKho()
    {
        var page = new TabPage("Tồn kho thấp") { Padding = new Padding(8), BackColor = UiStyle.FormBg };

        var btnLoc = new Button { Text = "Lọc", AutoSize = true, Margin = new Padding(15, 0, 0, 0) };
        UiStyle.StyleButton(btnLoc, 96, UiStyle.ButtonRole.Primary);
        btnLoc.Click += (_, _) => TaiTonKhoThap();

        var panelTop = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(10) };
        panelTop.Controls.Add(new Label { Text = "Ngưỡng tồn kho (≤):", AutoSize = true, Margin = new Padding(0, 5, 5, 0) });
        panelTop.Controls.Add(_numNguong);
        panelTop.Controls.Add(btnLoc);

        page.Controls.Add(_gridTonKho);
        page.Controls.Add(panelTop);
        return page;
    }

    private void TaiDoanhThu()
    {
        var viVn = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        var rows = ThongKe.DoanhThuTheoNgay(_store, _dtpTuNgay.Value, _dtpDenNgay.Value);
        _gridDoanhThu.DataSource = rows.Select(r => new
        {
            Ngay = r.Ngay.ToString("dd/MM/yyyy"),
            r.SoHoaDon,
            TongTien = r.TongTien.ToString("N0", viVn)
        }).ToList();
        _gridDoanhThu.Columns["Ngay"]!.HeaderText = "Ngày";
        _gridDoanhThu.Columns["SoHoaDon"]!.HeaderText = "Số hóa đơn";
        _gridDoanhThu.Columns["TongTien"]!.HeaderText = "Tổng tiền";

        int tongHd = rows.Sum(r => r.SoHoaDon);
        decimal tongTien = rows.Sum(r => r.TongTien);
        _lblTongDoanhThu.Text = $"Tổng số hóa đơn: {tongHd}   |   Tổng doanh thu: {tongTien.ToString("N0", viVn)} VNĐ";
    }

    private void TaiSanPhamBanChay()
    {
        var viVn = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        var rows = ThongKe.SanPhamBanChay(_store);
        _gridBanChay.DataSource = rows.Select(r => new
        {
            r.MaSP,
            r.TenSP,
            r.TongSoLuong,
            TongDoanhThu = r.TongDoanhThu.ToString("N0", viVn)
        }).ToList();
        _gridBanChay.Columns["MaSP"]!.HeaderText = "Mã SP";
        _gridBanChay.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
        _gridBanChay.Columns["TongSoLuong"]!.HeaderText = "Tổng số lượng";
        _gridBanChay.Columns["TongDoanhThu"]!.HeaderText = "Tổng doanh thu";
    }

    private void TaiDoanhThuNhanVien()
    {
        var viVn = System.Globalization.CultureInfo.GetCultureInfo("vi-VN");
        var rows = ThongKe.DoanhThuTheoNhanVien(_store);
        _gridNhanVien.DataSource = rows.Select(r => new
        {
            r.MaNV,
            r.HoTen,
            r.SoHoaDon,
            TongTien = r.TongTien.ToString("N0", viVn)
        }).ToList();
        _gridNhanVien.Columns["MaNV"]!.HeaderText = "Mã NV";
        _gridNhanVien.Columns["HoTen"]!.HeaderText = "Họ tên";
        _gridNhanVien.Columns["SoHoaDon"]!.HeaderText = "Số hóa đơn";
        _gridNhanVien.Columns["TongTien"]!.HeaderText = "Tổng tiền";
    }

    private void TaiTonKhoThap()
    {
        var rows = ThongKe.TonKhoThap(_store, (int)_numNguong.Value);
        _gridTonKho.DataSource = rows.Select(r => new
        {
            r.MaSP,
            r.TenSP,
            r.Hang,
            r.Size,
            r.MauSac,
            r.SoLuongTon
        }).ToList();
        _gridTonKho.Columns["MaSP"]!.HeaderText = "Mã SP";
        _gridTonKho.Columns["TenSP"]!.HeaderText = "Tên sản phẩm";
        _gridTonKho.Columns["Hang"]!.HeaderText = "Hãng";
        _gridTonKho.Columns["Size"]!.HeaderText = "Size";
        _gridTonKho.Columns["MauSac"]!.HeaderText = "Màu sắc";
        _gridTonKho.Columns["SoLuongTon"]!.HeaderText = "Tồn kho";
    }
}
