using System.Xml.Linq;
using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormMain : Form
{
    private readonly XmlStore _store = new();

    public FormMain(XElement nhanVienDangNhap)
    {
        string maNV = (string?)nhanVienDangNhap.Element("MaNV") ?? "";
        string hoTen = (string?)nhanVienDangNhap.Element("HoTen") ?? "";
        string quyen = (string?)nhanVienDangNhap.Element("Quyen") ?? "NhanVien";

        Text = $"Quản lý Cửa hàng Bán Giày - {hoTen} ({quyen})";
        Size = new Size(1100, 700);
        MinimumSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        UiStyle.ApplyForm(this);

        var menu = new MenuStrip
        {
            BackColor = UiStyle.PrimaryBlue,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            Padding = new Padding(8, 4, 8, 4),
            Renderer = new MainMenuRenderer()
        };

        var mnuDanhMuc = new ToolStripMenuItem("Danh mục") { ForeColor = Color.White };
        mnuDanhMuc.Click += (_, _) => new FormDanhMuc(_store).ShowDialog(this);

        var mnuSanPham = new ToolStripMenuItem("Sản phẩm") { ForeColor = Color.White };
        mnuSanPham.Click += (_, _) => new FormSanPham(_store, quyen).ShowDialog(this);

        var mnuNhanVien = new ToolStripMenuItem("Nhân viên") { ForeColor = Color.White };
        mnuNhanVien.Click += (_, _) => new FormNhanVien(_store, maNV).ShowDialog(this);

        var mnuHoaDon = new ToolStripMenuItem("Hóa đơn") { ForeColor = Color.White };
        mnuHoaDon.Click += (_, _) => new FormHoaDon(_store, maNV, quyen).ShowDialog(this);

        var mnuThongKe = new ToolStripMenuItem("Thống kê") { ForeColor = Color.White };
        mnuThongKe.Click += (_, _) => new FormThongKe(_store).ShowDialog(this);

        var mnuDongBoSql = new ToolStripMenuItem("Đồng bộ SQL Server") { ForeColor = Color.White };

        var mnuNhapSql = new ToolStripMenuItem("Nhập từ SQL Server (SQL -> XML)");
        mnuNhapSql.Click += (_, _) =>
        {
            var confirm = MessageBox.Show(
                this,
                "Dữ liệu XML hiện tại sẽ bị ghi đè bởi dữ liệu từ SQL Server (bản sao lưu sẽ được tạo trước khi ghi).\nBạn có chắc chắn muốn tiếp tục?",
                "Xác nhận nhập từ SQL Server",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            var (ok, msg) = SqlImporter.NhapTuSql(_store);
            MessageBox.Show(
                this,
                msg,
                ok ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        };

        var mnuXuatSql = new ToolStripMenuItem("Xuất sang SQL Server (XML -> SQL)");
        mnuXuatSql.Click += (_, _) =>
        {
            var confirm = MessageBox.Show(
                this,
                "Dữ liệu trong SQL Server sẽ bị thay thế bằng dữ liệu XML hiện tại. Bạn có chắc chắn muốn tiếp tục?",
                "Xác nhận xuất sang SQL Server",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            var (ok, msg) = SqlImporter.XuatSangSql(_store);
            MessageBox.Show(
                this,
                msg,
                ok ? "Thành công" : "Lỗi",
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        };

        mnuDongBoSql.DropDownItems.AddRange([mnuNhapSql, mnuXuatSql]);

        var mnuThoat = new ToolStripMenuItem("Thoát") { ForeColor = Color.White };
        mnuThoat.Click += (_, _) => Close();

        menu.Items.AddRange([mnuDanhMuc, mnuSanPham, mnuNhanVien, mnuHoaDon, mnuThongKe, mnuDongBoSql, mnuThoat]);
        if (quyen != "QuanLy")
        {
            mnuDanhMuc.Visible = false;
            mnuNhanVien.Visible = false;
            mnuThongKe.Visible = false;
            mnuDongBoSql.Visible = false;
        }
        MainMenuStrip = menu;
        Controls.Add(menu);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Padding = new Padding(24, 24, 24, 24)
        };
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var headerPanel = new FlowLayoutPanel
        {
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 20)
        };
        headerPanel.Controls.Add(new Label
        {
            Text = "QUẢN LÝ CỬA HÀNG BÁN GIÀY",
            AutoSize = true,
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = UiStyle.PrimaryBlue
        });
        headerPanel.Controls.Add(new Label
        {
            Text = $"Xin chào, {hoTen} - {quyen}",
            AutoSize = true,
            Font = new Font("Segoe UI", 11F, FontStyle.Regular),
            ForeColor = UiStyle.NeutralGray,
            Margin = new Padding(2, 4, 0, 0)
        });
        root.Controls.Add(headerPanel, 0, 0);

        var sanPhams = _store.LayTatCa("SanPham");
        var hoaDons = _store.LayTatCa("HoaDon");
        int tongSanPham = sanPhams.Count;
        int tongHoaDon = hoaDons.Count;

        var cards = new List<(string Title, string Value, Color Accent)>
        {
            ("Tổng số sản phẩm", tongSanPham.ToString("N0"), UiStyle.PrimaryBlue),
            ("Tổng số hóa đơn", tongHoaDon.ToString("N0"), UiStyle.AccentGreen)
        };

        if (quyen == "QuanLy")
        {
            string homNay = DateTime.Today.ToString("yyyy-MM-dd");
            decimal doanhThuHomNay = hoaDons
                .Where(h => ((string?)h.Element("NgayLap") ?? "").StartsWith(homNay, StringComparison.Ordinal)
                         && (string?)h.Element("TrangThai") != "DaHuy")
                .Sum(h => (decimal?)h.Element("TongTien") ?? 0m);
            int tonKhoThap = sanPhams.Count(sp => ((int?)sp.Element("SoLuong") ?? 0) <= 10);

            cards.Add(("Doanh thu hôm nay", doanhThuHomNay.ToString("N0") + " đ", Color.FromArgb(180, 120, 20)));
            cards.Add(("Tồn kho thấp (<= 10)", tonKhoThap.ToString("N0"), UiStyle.DangerRed));
        }

        var cardGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 140,
            ColumnCount = cards.Count,
            RowCount = 1
        };
        for (int i = 0; i < cards.Count; i++)
        {
            cardGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cards.Count));
            cardGrid.Controls.Add(CreateStatCard(cards[i].Title, cards[i].Value, cards[i].Accent), i, 0);
        }
        root.Controls.Add(cardGrid, 0, 1);

        Controls.Add(root);
        root.BringToFront();
    }

    private static Panel CreateStatCard(string title, string value, Color accent)
    {
        var card = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 14, 0),
            Padding = new Padding(16, 14, 16, 14)
        };
        var bar = new Panel
        {
            Dock = DockStyle.Left,
            Width = 5,
            BackColor = accent
        };
        var lblTitle = new Label
        {
            Text = title,
            Dock = DockStyle.Top,
            Height = 28,
            Font = new Font("Segoe UI", 10F, FontStyle.Regular),
            ForeColor = UiStyle.NeutralGray,
            Padding = new Padding(8, 0, 0, 0)
        };
        var lblValue = new Label
        {
            Text = value,
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 20F, FontStyle.Bold),
            ForeColor = accent,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(8, 0, 0, 0)
        };
        card.Controls.Add(lblValue);
        card.Controls.Add(lblTitle);
        card.Controls.Add(bar);
        return card;
    }

    private sealed class MainMenuRenderer : ToolStripProfessionalRenderer
    {
        public MainMenuRenderer() : base(new MainMenuColors()) { }
    }

    private sealed class MainMenuColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => UiStyle.PrimaryBlueHover;
        public override Color MenuItemSelectedGradientBegin => UiStyle.PrimaryBlueHover;
        public override Color MenuItemSelectedGradientEnd => UiStyle.PrimaryBlueHover;
        public override Color MenuItemBorder => UiStyle.PrimaryBlueHover;
    }
}
