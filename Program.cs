namespace QuanLyGiay;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var login = new FormDangNhap();
        if (login.ShowDialog() != DialogResult.OK || login.NhanVienDangNhap is null)
            return;

        Application.Run(new FormMain(login.NhanVienDangNhap));
    }
}
