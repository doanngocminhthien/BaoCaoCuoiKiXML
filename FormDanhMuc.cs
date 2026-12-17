using System.Data;
using System.Xml.Linq;
using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormDanhMuc : Form
{
    private readonly XmlStore _store;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly TextBox _txtMa = new() { Width = 200 };
    private readonly TextBox _txtTen = new() { Width = 200 };
    private readonly TextBox _txtMoTa = new() { Width = 300 };

    public FormDanhMuc(XmlStore store)
    {
        _store = store;
        Text = "Quản lý Danh mục";
        Size = new Size(800, 520);
        MinimumSize = new Size(680, 440);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(12);
        UiStyle.ApplyForm(this);
        UiStyle.StyleGrid(_grid);
        UiStyle.StyleTextBox(_txtMa);
        UiStyle.StyleTextBox(_txtTen);
        UiStyle.StyleTextBox(_txtMoTa);

        var grpInput = new GroupBox
        {
            Text = "Thông tin danh mục",
            Dock = DockStyle.Top,
            AutoSize = true,
            Padding = new Padding(10, 8, 10, 10)
        };

        var panelInput = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 4
        };
        panelInput.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panelInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        panelInput.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        panelInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));

        _txtMa.Dock = DockStyle.Fill;
        _txtTen.Dock = DockStyle.Fill;
        _txtMoTa.Dock = DockStyle.Fill;

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Mã DM:"), 0, 0);
        panelInput.Controls.Add(_txtMa, 1, 0);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Tên DM:"), 2, 0);
        panelInput.Controls.Add(_txtTen, 3, 0);

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Mô tả:"), 0, 1);
        panelInput.Controls.Add(_txtMoTa, 1, 1);
        panelInput.SetColumnSpan(_txtMoTa, 3);
        grpInput.Controls.Add(panelInput);

        var btnThem = new Button { Text = "Thêm" };
        var btnSua = new Button { Text = "Sửa" };
        var btnXoa = new Button { Text = "Xóa" };
        var btnLamMoi = new Button { Text = "Làm mới" };
        UiStyle.StyleButton(btnThem, 96, UiStyle.ButtonRole.Success);
        UiStyle.StyleButton(btnSua, 96, UiStyle.ButtonRole.Primary);
        UiStyle.StyleButton(btnXoa, 96, UiStyle.ButtonRole.Danger);
        UiStyle.StyleButton(btnLamMoi, 96, UiStyle.ButtonRole.Secondary);

        btnThem.Click += (_, _) => Them();
        btnSua.Click += (_, _) => Sua();
        btnXoa.Click += (_, _) => Xoa();
        btnLamMoi.Click += (_, _) => LamMoi();

        var panelButtons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, WrapContents = true, Padding = new Padding(0, 8, 0, 8) };
        panelButtons.Controls.AddRange([btnThem, btnSua, btnXoa, btnLamMoi]);

        _grid.SelectionChanged += (_, _) => DoDuLieuLenO();

        Controls.Add(_grid);
        Controls.Add(panelButtons);
        Controls.Add(grpInput);

        TaiDuLieu();
    }

    private void TaiDuLieu()
    {
        var elements = _store.LayTatCa("DanhMuc");
        var dt = new DataTable();
        dt.Columns.Add("MaDM", typeof(string));
        dt.Columns.Add("TenDM", typeof(string));
        dt.Columns.Add("MoTa", typeof(string));

        foreach (var el in elements)
        {
            dt.Rows.Add((string?)el.Element("MaDM"), (string?)el.Element("TenDM"), (string?)el.Element("MoTa"));
        }
        _grid.DataSource = dt;
        _grid.Columns["MaDM"]!.HeaderText = "Mã danh mục";
        _grid.Columns["TenDM"]!.HeaderText = "Tên danh mục";
        _grid.Columns["MoTa"]!.HeaderText = "Mô tả";
    }

    private void DoDuLieuLenO()
    {
        if (_grid.CurrentRow?.DataBoundItem is DataRowView row)
        {
            _txtMa.Text = row["MaDM"].ToString();
            _txtTen.Text = row["TenDM"].ToString();
            _txtMoTa.Text = row["MoTa"].ToString();
        }
    }

    private void LamMoi()
    {
        _txtMa.Clear();
        _txtTen.Clear();
        _txtMoTa.Clear();
        TaiDuLieu();
    }

    private void Them()
    {
        var item = new XElement("DanhMuc",
            new XElement("MaDM", _txtMa.Text.Trim()),
            new XElement("TenDM", _txtTen.Text.Trim()),
            new XElement("MoTa", _txtMoTa.Text.Trim())
        );

        var (ok, msg) = _store.Them("DanhMuc", item);
        MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (ok) LamMoi();
    }

    private void Sua()
    {
        var item = new XElement("DanhMuc",
            new XElement("MaDM", _txtMa.Text.Trim()),
            new XElement("TenDM", _txtTen.Text.Trim()),
            new XElement("MoTa", _txtMoTa.Text.Trim())
        );

        var (ok, msg) = _store.Sua("DanhMuc", "MaDM", _txtMa.Text.Trim(), item);
        MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (ok) LamMoi();
    }

    private void Xoa()
    {
        string ma = _txtMa.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            MessageBox.Show("Vui lòng chọn hoặc nhập mã danh mục cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc chắn muốn xóa danh mục '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var (ok, msg) = _store.Xoa("DanhMuc", "MaDM", ma);
            MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) LamMoi();
        }
    }
}
