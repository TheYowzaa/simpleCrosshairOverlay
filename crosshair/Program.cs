using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class CrosshairForm : Form
{
    // Hotkey ID
    private const int HOTKEY_ID = 1;

    // WinAPI
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public CrosshairForm()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.TopMost = true;

        this.BackColor = Color.Black;
        this.TransparencyKey = Color.Black;

        this.DoubleBuffered = true;
        this.ShowInTaskbar = false;
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // Register global hotkey: Ctrl + Alt + Shift + End
        RegisterHotKey(this.Handle, HOTKEY_ID, 0x0002 | 0x0001 | 0x0004, (uint)Keys.End);
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        UnregisterHotKey(this.Handle, HOTKEY_ID);
        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_HOTKEY = 0x0312;

        if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
        {
            this.Close();
        }

        base.WndProc(ref m);
    }

    // Hide from Alt+Tab
    protected override CreateParams CreateParams
    {
        get
        {
            const int WS_EX_TOOLWINDOW = 0x00000080;
            const int WS_EX_APPWINDOW = 0x00040000;

            CreateParams cp = base.CreateParams;
            cp.ExStyle |= WS_EX_TOOLWINDOW;
            cp.ExStyle &= ~WS_EX_APPWINDOW;
            return cp;
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int cx = this.Width / 2;
        int cy = this.Height / 2;

        int length = 3;
        int gap = 2;

        using (Pen outline = new Pen(Color.Black, 2))
        using (Pen inner = new Pen(Color.White, 1))
        {
            DrawCrosshair(e.Graphics, outline, cx, cy, length, gap);
            DrawCrosshair(e.Graphics, inner, cx, cy, length, gap);
        }
    }

    private void DrawCrosshair(Graphics g, Pen pen, int cx, int cy, int length, int gap)
    {
        g.DrawLine(pen, cx - gap - length, cy, cx - gap, cy);
        g.DrawLine(pen, cx + gap, cy, cx + gap + length, cy);
        g.DrawLine(pen, cx, cy - gap - length, cx, cy - gap);
        g.DrawLine(pen, cx, cy + gap, cx, cy + gap + length);
    }

    [STAThread]
    public static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new CrosshairForm());
    }
}