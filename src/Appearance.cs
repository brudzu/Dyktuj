using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
using Gdi = System.Drawing;
using Color = System.Windows.Media.Color;
using Rect = System.Windows.Rect;

namespace Dyktuj;

internal enum Mode { Ready, Recording, Working, Paused, Error }

internal static class Appearance
{
    internal static readonly string[] Colors = { "#46E4A4", "#FF5367", "#B59BFF", "#929BA9", "#FFA552" };

    internal static Icon IconFor(Mode state)
    {
        using var img = new Bitmap(32,32);
        using var g = Graphics.FromImage(img);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var bg = new SolidBrush(ColorTranslator.FromHtml(Colors[(int)state]));
        g.FillEllipse(bg, 0, 0, 32, 32);
        using var line = new Gdi.Pen(ColorTranslator.FromHtml("#10151B"), 3.3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        int[] heights = state == Mode.Paused ? [0, 6, 0, 6, 0] : [2, 6, 9, 5, 2];
        for (int i = 0; i < heights.Length; i++)
            if (heights[i] != 0) g.DrawLine(line, 6+i*5, 16-heights[i], 6+i*5, 16+heights[i]);
        var h = img.GetHicon();
        try { using var ico = Icon.FromHandle(h); return (Icon)ico.Clone(); }
        finally { DestroyIcon(h); }
    }
    [DllImport("user32")] static extern bool DestroyIcon(nint icon);

    internal sealed class DarkMenu : Forms.ToolStripProfessionalRenderer
    {
        static readonly Gdi.Color Back = ColorTranslator.FromHtml("#191D24");
        public DarkMenu() : base(new Palette()) { RoundedEdges = false; }
        protected override void OnRenderItemText(Forms.ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = e.Item.Enabled ? Gdi.Color.WhiteSmoke : Gdi.Color.FromArgb(136,144,157);
            base.OnRenderItemText(e);
        }
        protected override void OnRenderSeparator(Forms.ToolStripSeparatorRenderEventArgs e)
        {
            using var p = new Gdi.Pen(Gdi.Color.FromArgb(53,61,72));
            e.Graphics.DrawLine(p, 9, e.Item.Height/2, e.Item.Width - 9, e.Item.Height/2);
        }
        sealed class Palette : Forms.ProfessionalColorTable
        {
            public override Gdi.Color ToolStripDropDownBackground => Back;
            public override Gdi.Color ImageMarginGradientBegin => Back;
            public override Gdi.Color ImageMarginGradientMiddle => Back;
            public override Gdi.Color ImageMarginGradientEnd => Back;
            public override Gdi.Color MenuItemSelected => ColorTranslator.FromHtml("#32423E");
            public override Gdi.Color MenuItemBorder => MenuItemSelected;
            public override Gdi.Color MenuBorder => ColorTranslator.FromHtml("#343D48");
            public override Gdi.Color CheckBackground => MenuItemSelected;
        }
    }
}

internal sealed class Overlay : Window
{
    readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(65) };
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly TextBlock time = new() { Text = "00:00", FontSize = 17, FontFamily = new System.Windows.Media.FontFamily("Consolas"),
        Foreground = System.Windows.Media.Brushes.White, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12,0,15,0) };
    readonly System.Windows.Shapes.Rectangle[] bars = new System.Windows.Shapes.Rectangle[17];
    readonly double[] heights = [4,7,10,14,18,21,24,20,16,12,16,19,23,17,13,9,6];
    readonly Recorder audio;
    const int ExStyle = -20;

    public Overlay(Recorder source)
    {
        audio = source;
        ShowActivated = false; Focusable = false; ShowInTaskbar = false; Topmost = true;
        AllowsTransparency = true; WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize;
        Background = System.Windows.Media.Brushes.Transparent;
        SizeToContent = SizeToContent.WidthAndHeight;
        var panel = new StackPanel { Orientation = Orientation.Horizontal };
        panel.Children.Add(new System.Windows.Shapes.Ellipse { Width = 10, Height = 10, Fill = Paint("#FF5367") });
        panel.Children.Add(time);
        for (int i=0; i<bars.Length; i++)
        {
            bars[i] = new System.Windows.Shapes.Rectangle { Height = 3, Width = 3, RadiusX = 1.5, RadiusY = 1.5,
                Margin = new Thickness(1,0,1,0), Fill = Paint("#FF6475") };
            panel.Children.Add(bars[i]);
        }
        Content = new Border { Background = Paint("#F512161D"), CornerRadius = new CornerRadius(25),
            BorderBrush = Paint("#424955"), BorderThickness = new Thickness(1), Padding = new Thickness(18,0,18,0),
            Height = 48, Child = panel };
        SourceInitialized += (_, _) =>
        {
            nint hwnd = new WindowInteropHelper(this).Handle;
            SetWindowLong(hwnd, ExStyle, GetWindowLong(hwnd, ExStyle) | 0x08000000 | 0x80 | 0x20);
        };
        var screen = Forms.Screen.FromHandle(GetForegroundWindow()).WorkingArea;
        Left = SystemParameters.WorkArea.Left; Top = SystemParameters.WorkArea.Top;
        Loaded += (_, _) =>
        {
            var dpi = VisualTreeHelper.GetDpi(this);
            SetWindowPos(new WindowInteropHelper(this).Handle, -1,
                (int)(screen.Left + (screen.Width-ActualWidth*dpi.DpiScaleX)/2),
                (int)(screen.Bottom - (ActualHeight+24)*dpi.DpiScaleY), 0, 0, 0x11);
            timer.Start();
        };
        timer.Tick += (_, _) =>
        {
            var t = clock.Elapsed;
            time.Text = t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"mm\:ss");
            var level = Math.Clamp(audio.Level * 1.7, 0, 1);
            for (int i=0; i<bars.Length; i++)
            {
                bars[i].Height = 3 + heights[i]*level;
                bars[i].Opacity = i < level*bars.Length ? 1 : .32;
            }
        };
        Closed += (_, _) => timer.Stop();
    }
    static SolidColorBrush Paint(string hex) => new((Color)System.Windows.Media.ColorConverter.ConvertFromString(hex));
    [DllImport("user32")] static extern int GetWindowLong(nint h, int index);
    [DllImport("user32")] static extern int SetWindowLong(nint h, int index, int style);
    [DllImport("user32")] static extern nint GetForegroundWindow();
    [DllImport("user32")] static extern bool SetWindowPos(nint h, nint after, int x, int y, int w, int height, uint flags);
}