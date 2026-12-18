using System.Data;
using System.Xml.Linq;
using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormNhanVien : Form
{
    private readonly XmlStore _store;
    private readonly string? _maNVDangNhap;
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly TextBox _txtMaNV = new() { Width = 140 };
    private readonly TextBox _txtHoTen = new() { Width = 200 };
    private readonly TextBox _txtSoDienThoai = new() { Width = 140 };
    private readonly TextBox _txtChucVu = new() { Width = 180 };
    private readonly TextBox _txtTaiKhoan = new() { Width = 140 };
    private readonly TextBox _txtMatKhau = new() { Width = 140, UseSystemPasswordChar = true };
    private readonly ComboBox _cboQuyen = new() { Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };

    public FormNhanVien(XmlStore store, string? maNVDangNhap = null)
    {
        _store = store;
        _maNVDangNhap = maNVDangNhap;
        Text = "Quản lý Nhân viên";
        Size = new Size(940, 560);
        MinimumSize = new Size(760, 460);
        StartPosition = FormStartPosition.CenterParent;
        Padding = new Padding(12);
        UiStyle.ApplyForm(this);
        UiStyle.StyleGrid(_grid);
        UiStyle.StyleTextBox(_txtMaNV);
        UiStyle.StyleTextBox(_txtHoTen);
        UiStyle.StyleTextBox(_txtSoDienThoai);
        UiStyle.StyleTextBox(_txtChucVu);
        UiStyle.StyleTextBox(_txtTaiKhoan);
        UiStyle.StyleTextBox(_txtMatKhau);
        UiStyle.StyleComboBox(_cboQuyen);

        var grpInput = new GroupBox
        {
            Text = "Thông tin nhân viên",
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

        _txtMaNV.Dock = DockStyle.Fill;
        _txtHoTen.Dock = DockStyle.Fill;
        _txtSoDienThoai.Dock = DockStyle.Fill;
        _txtChucVu.Dock = DockStyle.Fill;
        _txtTaiKhoan.Dock = DockStyle.Fill;
        _txtMatKhau.Dock = DockStyle.Fill;
        _cboQuyen.Dock = DockStyle.Fill;
        _cboQuyen.Items.AddRange(["QuanLy", "NhanVien"]);
        _cboQuyen.SelectedIndex = 1;

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Mã NV:"), 0, 0);
        panelInput.Controls.Add(_txtMaNV, 1, 0);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Họ tên:"), 2, 0);
        panelInput.Controls.Add(_txtHoTen, 3, 0);

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Số điện thoại:"), 0, 1);
        panelInput.Controls.Add(_txtSoDienThoai, 1, 1);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Chức vụ:"), 2, 1);
        panelInput.Controls.Add(_txtChucVu, 3, 1);

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Tài khoản:"), 0, 2);
        panelInput.Controls.Add(_txtTaiKhoan, 1, 2);
        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Mật khẩu:"), 2, 2);
        panelInput.Controls.Add(_txtMatKhau, 3, 2);

        panelInput.Controls.Add(UiStyle.CreateFieldLabel("Quyền:"), 0, 3);
        panelInput.Controls.Add(_cboQuyen, 1, 3);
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
        var elements = _store.LayTatCa("NhanVien");
        var dt = new DataTable();
        dt.Columns.Add("MaNV", typeof(string));
        dt.Columns.Add("HoTen", typeof(string));
        dt.Columns.Add("SoDienThoai", typeof(string));
        dt.Columns.Add("ChucVu", typeof(string));
        dt.Columns.Add("TaiKhoan", typeof(string));
        dt.Columns.Add("Quyen", typeof(string));

        foreach (var el in elements)
        {
            dt.Rows.Add(
                (string?)el.Element("MaNV"),
                (string?)el.Element("HoTen"),
                (string?)el.Element("SoDienThoai"),
                (string?)el.Element("ChucVu"),
                (string?)el.Element("TaiKhoan"),
                (string?)el.Element("Quyen"));
        }
        _grid.DataSource = dt;
        _grid.Columns["MaNV"]!.HeaderText = "Mã NV";
        _grid.Columns["HoTen"]!.HeaderText = "Họ tên";
        _grid.Columns["SoDienThoai"]!.HeaderText = "Số điện thoại";
        _grid.Columns["ChucVu"]!.HeaderText = "Chức vụ";
        _grid.Columns["TaiKhoan"]!.HeaderText = "Tài khoản";
        _grid.Columns["Quyen"]!.HeaderText = "Quyền";
    }

    private void DoDuLieuLenO()
    {
        if (_grid.CurrentRow?.DataBoundItem is DataRowView row)
        {
            _txtMaNV.Text = row["MaNV"].ToString();
            _txtHoTen.Text = row["HoTen"].ToString();
            _txtSoDienThoai.Text = row["SoDienThoai"].ToString();
            _txtChucVu.Text = row["ChucVu"].ToString();
            _txtTaiKhoan.Text = row["TaiKhoan"].ToString();
            _txtMatKhau.Clear();
            _cboQuyen.SelectedItem = row["Quyen"].ToString();
        }
    }

    private void LamMoi()
    {
        _txtMaNV.Clear();
        _txtHoTen.Clear();
        _txtSoDienThoai.Clear();
        _txtChucVu.Clear();
        _txtTaiKhoan.Clear();
        _txtMatKhau.Clear();
        _cboQuyen.SelectedIndex = 1;
        TaiDuLieu();
    }

    private XElement TaoPhanTu(string? matKhauCu = null)
    {
        string matKhau = string.IsNullOrEmpty(_txtMatKhau.Text)
            ? (matKhauCu ?? "")
            : FormDangNhap.HashMatKhau(_txtMatKhau.Text);

        return new("NhanVien",
            new XElement("MaNV", _txtMaNV.Text.Trim()),
            new XElement("HoTen", _txtHoTen.Text.Trim()),
            new XElement("SoDienThoai", _txtSoDienThoai.Text.Trim()),
            new XElement("ChucVu", _txtChucVu.Text.Trim()),
            new XElement("TaiKhoan", _txtTaiKhoan.Text.Trim()),
            new XElement("MatKhau", matKhau),
            new XElement("Quyen", _cboQuyen.SelectedItem?.ToString() ?? "NhanVien")
        );
    }

    private void Them()
    {
        var (ok, msg) = _store.Them("NhanVien", TaoPhanTu());
        MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (ok) LamMoi();
    }

    private void Sua()
    {
        string ma = _txtMaNV.Text.Trim();
        var nvCu = _store.TimTheoMa("NhanVien", "MaNV", ma);
        string? matKhauCu = (string?)nvCu?.Element("MatKhau");
        string? quyenCu = (string?)nvCu?.Element("Quyen");
        string quyenMoi = _cboQuyen.SelectedItem?.ToString() ?? "NhanVien";

        if (string.Equals(ma, _maNVDangNhap, StringComparison.Ordinal) &&
            quyenCu != null && !string.Equals(quyenCu, quyenMoi, StringComparison.Ordinal))
        {
            MessageBox.Show("Không thể tự thay đổi quyền của chính mình.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var (ok, msg) = _store.Sua("NhanVien", "MaNV", ma, TaoPhanTu(matKhauCu));
        MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        if (ok) LamMoi();
    }

    private void Xoa()
    {
        string ma = _txtMaNV.Text.Trim();
        if (string.IsNullOrWhiteSpace(ma))
        {
            MessageBox.Show("Vui lòng chọn hoặc nhập mã nhân viên cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.Equals(ma, _maNVDangNhap, StringComparison.Ordinal))
        {
            MessageBox.Show("Không thể xóa tài khoản đang đăng nhập.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show($"Bạn có chắc chắn muốn xóa nhân viên '{ma}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            var (ok, msg) = _store.Xoa("NhanVien", "MaNV", ma);
            MessageBox.Show(msg, ok ? "Thông báo" : "Lỗi", MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (ok) LamMoi();
        }
    }
}
