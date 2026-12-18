using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using QuanLyGiay.Data;

namespace QuanLyGiay;

public class FormDangNhap : Form
{
    private readonly XmlStore _store = new();
    private readonly TextBox _txtTaiKhoan = new() { Width = 220 };
    private readonly TextBox _txtMatKhau = new() { Width = 220, UseSystemPasswordChar = true };

    public XElement? NhanVienDangNhap { get; private set; }

    public FormDangNhap()
    {
        Text = "Đăng nhập";
        Size = new Size(420, 270);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        UiStyle.ApplyForm(this);
        UiStyle.StyleTextBox(_txtTaiKhoan);
        UiStyle.StyleTextBox(_txtMatKhau);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 4,
            Padding = new Padding(28, 20, 28, 20)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var lblTitle = new Label
        {
            Text = "ĐĂNG NHẬP HỆ THỐNG",
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            ForeColor = UiStyle.PrimaryBlue,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            AutoSize = false,
            Height = 40,
            Margin = new Padding(0, 0, 0, 12)
        };
        layout.Controls.Add(lblTitle, 0, 0);
        layout.SetColumnSpan(lblTitle, 2);

        _txtTaiKhoan.Dock = DockStyle.Fill;
        _txtTaiKhoan.Margin = new Padding(6, 6, 0, 6);
        _txtMatKhau.Dock = DockStyle.Fill;
        _txtMatKhau.Margin = new Padding(6, 6, 0, 12);

        layout.Controls.Add(UiStyle.CreateFieldLabel("Tài khoản:"), 0, 1);
        layout.Controls.Add(_txtTaiKhoan, 1, 1);
        layout.Controls.Add(UiStyle.CreateFieldLabel("Mật khẩu:"), 0, 2);
        layout.Controls.Add(_txtMatKhau, 1, 2);

        var btnDangNhap = new Button { Text = "Đăng nhập", Dock = DockStyle.Fill, Margin = new Padding(6, 4, 0, 0) };
        UiStyle.StyleButton(btnDangNhap, 110, UiStyle.ButtonRole.Primary);
        btnDangNhap.Click += (_, _) => DangNhap();
        AcceptButton = btnDangNhap;

        layout.Controls.Add(btnDangNhap, 1, 3);
        Controls.Add(layout);
    }

    public static string HashMatKhau(string matKhau)
        => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(matKhau)));

    private void DangNhap()
    {
        string taiKhoan = _txtTaiKhoan.Text.Trim();
        string matKhauHash = HashMatKhau(_txtMatKhau.Text);

        var nv = _store.LayTatCa("NhanVien").FirstOrDefault(e =>
            string.Equals((string?)e.Element("TaiKhoan"), taiKhoan, StringComparison.Ordinal) &&
            string.Equals((string?)e.Element("MatKhau"), matKhauHash, StringComparison.Ordinal));

        if (nv is null)
        {
            MessageBox.Show("Sai tài khoản hoặc mật khẩu.", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _txtMatKhau.SelectAll();
            _txtMatKhau.Focus();
            return;
        }

        NhanVienDangNhap = nv;
        DialogResult = DialogResult.OK;
        Close();
    }
}
