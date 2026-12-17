namespace QuanLyGiay;

internal static class UiStyle
{
    public static readonly Color FormBg = Color.FromArgb(245, 247, 250);
    public static readonly Color PrimaryBlue = Color.FromArgb(31, 78, 121);
    public static readonly Color PrimaryBlueHover = Color.FromArgb(42, 99, 152);
    public static readonly Color AccentGreen = Color.FromArgb(25, 135, 84);
    public static readonly Color AccentGreenHover = Color.FromArgb(21, 115, 71);
    public static readonly Color DangerRed = Color.FromArgb(200, 50, 50);
    public static readonly Color DangerRedHover = Color.FromArgb(175, 38, 38);
    public static readonly Color NeutralGray = Color.FromArgb(100, 116, 139);
    public static readonly Color NeutralGrayHover = Color.FromArgb(71, 85, 105);
    public static readonly Color LightBlueHover = Color.FromArgb(214, 232, 250);
    public static readonly Color AltRowGray = Color.FromArgb(248, 250, 252);
    public static readonly Color GridLineColor = Color.FromArgb(226, 232, 240);

    public enum ButtonRole
    {
        Secondary,
        Primary,
        Success,
        Danger
    }

    public static void ApplyForm(Form form)
    {
        form.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        form.BackColor = FormBg;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = GridLineColor;
        grid.RowHeadersVisible = false;
        grid.AlternatingRowsDefaultCellStyle.BackColor = AltRowGray;
        grid.DefaultCellStyle.SelectionBackColor = LightBlueHover;
        grid.DefaultCellStyle.SelectionForeColor = Color.Black;
        grid.RowTemplate.Height = 30;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = PrimaryBlue;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = PrimaryBlue;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 36;
        grid.EnableHeadersVisualStyles = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.DataBindingComplete -= Grid_DataBindingComplete;
        grid.DataBindingComplete += Grid_DataBindingComplete;
        FormatMoneyColumns(grid);
    }

    private static void Grid_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (sender is DataGridView grid)
            FormatMoneyColumns(grid);
    }

    private static void FormatMoneyColumns(DataGridView grid)
    {
        foreach (DataGridViewColumn col in grid.Columns)
        {
            var key = (col.Name + " " + col.HeaderText).ToLowerInvariant();
            if (key.Contains("gia") || key.Contains("giá") ||
                key.Contains("thanhtien") || key.Contains("thành tiền") ||
                key.Contains("tongtien") || key.Contains("tổng tiền") ||
                key.Contains("doanhthu") || key.Contains("doanh thu"))
            {
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                col.DefaultCellStyle.Format = "N0";
            }
        }
    }

    public static void StyleButton(Button btn, int width = 96, ButtonRole role = ButtonRole.Secondary)
    {
        var (bg, hover) = role switch
        {
            ButtonRole.Primary => (PrimaryBlue, PrimaryBlueHover),
            ButtonRole.Success => (AccentGreen, AccentGreenHover),
            ButtonRole.Danger => (DangerRed, DangerRedHover),
            _ => (NeutralGray, NeutralGrayHover)
        };

        btn.AutoSize = true;
        btn.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        btn.Padding = new Padding(12, 4, 12, 4);
        btn.MinimumSize = new Size(width, 34);
        btn.Height = 34;
        btn.FlatStyle = FlatStyle.Flat;
        btn.BackColor = bg;
        btn.ForeColor = Color.White;
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatAppearance.MouseOverBackColor = hover;
        btn.Cursor = Cursors.Hand;
    }

    public static void StyleTextBox(TextBox tb)
    {
        tb.BorderStyle = BorderStyle.FixedSingle;
        tb.Font = new Font("Segoe UI", 10F);
        tb.Height = 28;
    }

    public static void StyleComboBox(ComboBox cb)
    {
        cb.Font = new Font("Segoe UI", 10F);
        cb.Height = 28;
    }

    public static Label CreateFieldLabel(string text) => new()
    {
        Text = text,
        AutoSize = true,
        Anchor = AnchorStyles.Right,
        TextAlign = ContentAlignment.MiddleRight,
        Margin = new Padding(6, 6, 6, 6)
    };
}
