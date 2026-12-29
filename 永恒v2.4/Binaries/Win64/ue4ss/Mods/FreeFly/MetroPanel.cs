using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace MetroTestPanel
{
    internal static class Program
    {
        private static Mutex singleInstance;
        [DllImport("user32.dll")] private static extern bool SetProcessDPIAware();

        [STAThread]
        private static void Main(string[] args)
        {
            SetProcessDPIAware();
            try
            {
                ServicePointManager.SecurityProtocol =
                    SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch (NotSupportedException) { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Any(a => a == "--overlay"))
            {
                Application.Run(new EspOverlayForm());
                return;
            }
            if (args.Any(a => a == "--snow"))
            {
                
                int parent = 0;
                foreach (string arg in args)
                {
                    int parsed;
                    if (arg != "--snow" && int.TryParse(arg, out parsed)) parent = parsed;
                }
                Application.Run(new SnowOverlayForm(parent));
                return;
            }
            bool created;
            singleInstance = new Mutex(true, @"Local\MetroScenesSinglePlayerTestPanel", out created);
            if (!created)
            {
                
                
                
                try
                {
                    File.WriteAllText(Path.Combine(Application.StartupPath, "ui_show.txt"),
                        DateTime.Now.Ticks.ToString(CultureInfo.InvariantCulture));
                }
                catch (Exception) { }
                return;
            }
            
            
            MainForm panel = new MainForm();
            ApplicationContext context = new ApplicationContext();
            panel.StartUp();
            context.MainForm = panel;
            Application.Run(context);
            singleInstance.ReleaseMutex();
        }
    }

    internal static class Theme
    {
        
        
        
        internal static Color Window = Color.FromArgb(252, 250, 250);
        internal static Color Header = Color.FromArgb(246, 249, 250);
        internal static Color Card = Color.FromArgb(253, 251, 252);
        internal static Color CardLight = Color.FromArgb(244, 247, 250);
        internal static Color Text = Color.FromArgb(74, 44, 53);
        internal static Color Muted = Color.FromArgb(150, 116, 128);
        internal static Color Accent = Color.FromArgb(232, 118, 150);
        internal static Color On = Color.FromArgb(226, 96, 134);
        internal static Color Danger = Color.FromArgb(198, 108, 126);
        
        internal static Color Field = Color.FromArgb(255, 242, 226, 234);
        internal static Color Surface = Color.FromArgb(255, 255, 247, 249);

        internal struct Palette
        {
            internal string Name;
            internal Color Window, Header, Card, CardLight, Text, Muted, Accent, On, Danger;

            internal Palette(string name, int wr, int wg, int wb, int hr, int hg, int hb,
                int cr, int cg, int cb, int lr, int lg, int lb,
                int tr, int tg, int tb, int mr, int mg, int mb,
                int ar, int ag, int ab, int or_, int og, int ob,
                int dr, int dg, int db)
            {
                Name = name;
                Window = Color.FromArgb(255, wr, wg, wb); Header = Color.FromArgb(255, hr, hg, hb);
                Card = Color.FromArgb(255, cr, cg, cb); CardLight = Color.FromArgb(255, lr, lg, lb);
                Text = Color.FromArgb(tr, tg, tb); Muted = Color.FromArgb(mr, mg, mb);
                Accent = Color.FromArgb(ar, ag, ab); On = Color.FromArgb(or_, og, ob);
                Danger = Color.FromArgb(dr, dg, db);
            }
        }

        internal static readonly Palette[] Palettes = new Palette[]
        {
            
            new Palette(" 粉白", 252, 250, 250, 246, 249, 250, 253, 251, 252, 244, 247, 250, 74, 44, 53, 150, 116, 128, 232, 118, 150, 226, 96, 134, 198, 108, 126),
            new Palette(" 青白", 250, 252, 251, 243, 250, 248, 252, 253, 252, 240, 250, 247, 36, 66, 60, 112, 150, 143, 88, 178, 162, 56, 156, 142, 190, 110, 110),
            new Palette(" 蓝白", 250, 251, 253, 243, 247, 253, 252, 253, 255, 240, 246, 255, 38, 52, 76, 116, 134, 160, 92, 148, 216, 62, 120, 196, 198, 108, 126),
            new Palette(" 紫白", 252, 251, 253, 248, 244, 253, 253, 252, 255, 245, 241, 255, 56, 44, 74, 132, 120, 152, 158, 118, 214, 130, 90, 196, 198, 108, 126),
        };

        internal static int Current = 0;

        internal static void ApplyPalette(int index)
        {
            if (index < 0 || index >= Palettes.Length) index = 0;
            Current = index;
            Palette p = Palettes[index];
            Window = p.Window; Header = p.Header; Card = p.Card; CardLight = p.CardLight;
            Text = p.Text; Muted = p.Muted; Accent = p.Accent; On = p.On; Danger = p.Danger;
            Field = Blend(p.CardLight, p.Accent, 0.16f);
            Surface = Blend(Color.White, p.Accent, 0.06f);
        }

        internal static Color Blend(Color from, Color to, float amount)
        {
            if (amount < 0f) amount = 0f;
            if (amount > 1f) amount = 1f;
            return Color.FromArgb(255,
                (int)Math.Round(from.R + (to.R - from.R) * amount),
                (int)Math.Round(from.G + (to.G - from.G) * amount),
                (int)Math.Round(from.B + (to.B - from.B) * amount));
        }

        
        internal static Color Remap(Color c)
        {
            for (int i = 0; i < Palettes.Length; i++)
            {
                Palette p = Palettes[i];
                if (c.ToArgb() == p.Window.ToArgb()) return Window;
                if (c.ToArgb() == p.Header.ToArgb()) return Header;
                if (c.ToArgb() == p.Card.ToArgb()) return Card;
                if (c.ToArgb() == p.CardLight.ToArgb()) return CardLight;
                if (c.ToArgb() == p.Text.ToArgb()) return Text;
                if (c.ToArgb() == p.Muted.ToArgb()) return Muted;
                if (c.ToArgb() == p.Accent.ToArgb()) return Accent;
                if (c.ToArgb() == p.On.ToArgb()) return On;
                if (c.ToArgb() == p.Danger.ToArgb()) return Danger;
            }
            return c;
        }

        internal static Label Label(string text, int x, int y, int width, float size = 9F, bool muted = false, int height = 25)
        {
            return new Label
            {
                Text = text, Location = new Point(x, y), Size = new Size(width, height),
                Font = new Font("Microsoft YaHei UI", size), ForeColor = muted ? Muted : Text,
                BackColor = Color.Transparent, TextAlign = ContentAlignment.TopLeft
            };
        }

        internal static NumericUpDown Number(decimal value, decimal min, decimal max, decimal increment, int decimals, int x, int y)
        {
            return new NumericUpDown
            {
                Location = new Point(x, y), Size = new Size(112, 28),
                Minimum = min, Maximum = max, Increment = increment, DecimalPlaces = decimals, Value = value,
                BackColor = CardLight, ForeColor = Text, BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Microsoft YaHei UI", 9F)
            };
        }

        internal static Button Button(string text, int x, int y, int width, Color color)
        {
            Button button = new RoundedButton
            {
                Text = text, Location = new Point(x, y), Size = new Size(width, 44),
                BackColor = color, ForeColor = color.GetBrightness() > 0.66F ? Text : Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.MouseOverBackColor = Lighten(color, 10);
            button.FlatAppearance.MouseDownBackColor = Darken(color, 12);
            return button;
        }

        internal static Color Lighten(Color color, int amount)
        {
            return Color.FromArgb(color.A,
                Math.Min(255, color.R + amount), Math.Min(255, color.G + amount), Math.Min(255, color.B + amount));
        }

        internal static Color Darken(Color color, int amount)
        {
            return Color.FromArgb(color.A,
                Math.Max(0, color.R - amount), Math.Max(0, color.G - amount), Math.Max(0, color.B - amount));
        }
    }

    internal sealed class Flake
    {
        internal float X, Y, PrevX, PrevY, Size, Speed, Drift, Phase, Spin, Angle;
        internal int Style;
    }

    internal static class Snow
    {
        internal static readonly List<Flake> Flakes = new List<Flake>();
        internal static bool Visible = true;
        private static readonly Random Rng = new Random(20261227);

        internal static void Reset(int width, int height)
        {
            Reset(width, height, 26);
        }

        internal static void Reset(int width, int height, int count)
        {
            Flakes.Clear();
            if (width <= 0 || height <= 0) return;
            if (count < 1) count = 1;
            for (int i = 0; i < count; i++) Flakes.Add(Spawn(width, height, true));
        }

        private static Flake Spawn(int width, int height, bool anywhere)
        {
            Flake f = new Flake
            {
                X = (float)Rng.NextDouble() * width,
                Y = anywhere ? (float)Rng.NextDouble() * height : -14f - (float)Rng.NextDouble() * 40f,
                Size = 4.0f + (float)Rng.NextDouble() * 5.0f,
                Speed = 0.35f + (float)Rng.NextDouble() * 0.75f,
                Drift = 0.15f + (float)Rng.NextDouble() * 0.45f,
                Phase = (float)Rng.NextDouble() * 6.28f,
                Spin = 0.2f + (float)Rng.NextDouble() * 0.6f,
                Angle = (float)Rng.NextDouble() * 360f,
                Style = Rng.Next(3)
            };
            f.PrevX = f.X;
            f.PrevY = f.Y;
            return f;
        }

        internal static void Step(int width, int height)
        {
            if (!Visible || width <= 0 || height <= 0) return;
            if (Flakes.Count == 0) Reset(width, height);
            for (int i = 0; i < Flakes.Count; i++)
            {
                Flake f = Flakes[i];
                f.PrevX = f.X;
                f.PrevY = f.Y;
                f.Y += f.Speed;
                f.Phase += 0.028f;
                f.X += (float)Math.Sin(f.Phase) * f.Drift;
                f.Angle += f.Spin;
                if (f.Y > height + 20f || f.X < -30f || f.X > width + 30f)
                {
                    Flakes[i] = Spawn(width, height, false);
                    Flakes[i].PrevX = Flakes[i].X;
                    Flakes[i].PrevY = Flakes[i].Y;
                }
            }
        }

        internal static void Draw(Graphics g, float offsetX, float offsetY, int width, int height)
        {
            if (!Visible || Flakes.Count == 0) return;
            SmoothingMode oldMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            try
            {
                using (SolidBrush soft = new SolidBrush(Color.FromArgb(148, 180, 208)))
                using (SolidBrush core = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
                using (Pen arm = new Pen(Color.FromArgb(130, 164, 194), 1F))
                {
                    for (int i = 0; i < Flakes.Count; i++)
                    {
                        Flake f = Flakes[i];
                        float x = f.X + offsetX;
                        float y = f.Y + offsetY;
                        if (x < -24f || y < -24f || x > width + 24f || y > height + 24f) continue;
                        float r = f.Size;
                        if (f.Style == 0)
                        {
                            g.FillEllipse(soft, x - r * 0.5f, y - r * 0.5f, r, r);
                        }
                        else if (f.Style == 1)
                        {
                            g.DrawEllipse(arm, x - r * 0.6f, y - r * 0.6f, r * 1.2f, r * 1.2f);
                            g.FillEllipse(core, x - r * 0.22f, y - r * 0.22f, r * 0.44f, r * 0.44f);
                        }
                        else
                        {
                            for (int k = 0; k < 3; k++)
                            {
                                double a = f.Angle * Math.PI / 180.0 + k * Math.PI / 3.0;
                                float dx = (float)Math.Cos(a) * r * 0.62f;
                                float dy = (float)Math.Sin(a) * r * 0.62f;
                                g.DrawLine(arm, x - dx, y - dy, x + dx, y + dy);
                            }
                        }
                    }
                }
            }
            finally { g.SmoothingMode = oldMode; }
        }
    }

    internal sealed class Petal
    {
        internal float X, Y, PrevX, PrevY, Size, Speed, Drift, Phase, Spin, Angle;
        internal int Alpha;
    }

    internal static class Sakura
    {
        internal static readonly List<Petal> Petals = new List<Petal>();
        private static readonly Random Rng = new Random(20261226);
        private static readonly SolidBrush[] Brushes = new SolidBrush[]
        {
            new SolidBrush(Color.FromArgb(205, 255, 252, 253)),
            new SolidBrush(Color.FromArgb(190, 250, 190, 208)),
            new SolidBrush(Color.FromArgb(210, 246, 156, 182)),
            new SolidBrush(Color.FromArgb(228, 238, 122, 156)),
            new SolidBrush(Color.FromArgb(236, 226, 98, 136)),
        };

        internal static void Reset(int width, int height)
        {
            Petals.Clear();
            if (width <= 0 || height <= 0) return;
            for (int i = 0; i < 28; i++) Petals.Add(Spawn(width, height, true));
        }

        private static Petal Spawn(int width, int height, bool anywhere)
        {
            Petal petal = new Petal
            {
                X = (float)Rng.NextDouble() * width,
                Y = anywhere ? (float)Rng.NextDouble() * height : -12f - (float)Rng.NextDouble() * 40f,
                Size = 6.5f + (float)Rng.NextDouble() * 7f,
                Speed = 0.55f + (float)Rng.NextDouble() * 1.15f,
                Drift = 0.25f + (float)Rng.NextDouble() * 0.55f,
                Phase = (float)Rng.NextDouble() * 6.28f,
                Spin = 0.6f + (float)Rng.NextDouble() * 1.8f,
                Angle = (float)Rng.NextDouble() * 360f,
                Alpha = Rng.Next(5),
            };
            petal.PrevX = petal.X;
            petal.PrevY = petal.Y;
            return petal;
        }

        internal static void Step(int width, int height)
        {
            if (width <= 0 || height <= 0) return;
            if (Petals.Count == 0) Reset(width, height);
            for (int i = 0; i < Petals.Count; i++)
            {
                Petal p = Petals[i];
                p.PrevX = p.X;
                p.PrevY = p.Y;
                p.Y += p.Speed;
                p.Phase += 0.035f;
                p.X += (float)Math.Sin(p.Phase) * p.Drift;
                p.Angle += p.Spin;
                if (p.Y > height + 24f || p.X < -40f || p.X > width + 40f)
                {
                    Petals[i] = Spawn(width, height, false);
                    Petals[i].PrevX = Petals[i].X;
                    Petals[i].PrevY = Petals[i].Y;
                }
            }
        }

        internal static void Draw(Graphics g, float offsetX, float offsetY, int width, int height)
        {
            if (Petals.Count == 0) return;
            SmoothingMode oldMode = g.SmoothingMode;
            int oldOffset = (int)g.PixelOffsetMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            try
            {
                for (int i = 0; i < Petals.Count; i++)
                {
                    Petal p = Petals[i];
                    float x = p.X + offsetX;
                    float y = p.Y + offsetY;
                    if (x < -24f || y < -24f || x > width + 24f || y > height + 24f) continue;
                    float w = p.Size;
                    float h = p.Size / 1.75f;
                    if (Math.Cos(p.Angle) < 0f) { float swap = w; w = h; h = swap; }
                    g.FillEllipse(Brushes[p.Alpha % Brushes.Length], x - w * 0.5f, y - h * 0.5f, w, h);
                }
            }
            finally
            {
                g.SmoothingMode = oldMode;
                g.PixelOffsetMode = (PixelOffsetMode)oldOffset;
            }
        }
    }

    
    internal static class Liquid
    {
        internal static Bitmap Frost;

        
        internal static void Build(Bitmap source, int width, int height)
        {
            if (source == null || width <= 0 || height <= 0) return;
            try
            {
                int smallWidth = Math.Max(1, width / 12);
                int smallHeight = Math.Max(1, height / 12);
                using (Bitmap small = new Bitmap(smallWidth, smallHeight, PixelFormat.Format24bppRgb))
                {
                    using (Graphics g = Graphics.FromImage(small))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(source, new Rectangle(0, 0, smallWidth, smallHeight));
                    }
                    Bitmap big = new Bitmap(width, height, PixelFormat.Format24bppRgb);
                    using (Graphics g = Graphics.FromImage(big))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(small, new Rectangle(0, 0, width, height));
                    }
                    Image old = Frost;
                    Frost = big;
                    if (old != null) old.Dispose();
                }
            }
            catch (ArgumentException) { }
            catch (OutOfMemoryException) { }
        }

        internal static GraphicsPath Round(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int limit = Math.Min(rect.Width, rect.Height) / 2;
            int r = Math.Max(1, Math.Min(radius, limit));
            int d = r * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d - 1, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d - 1, rect.Bottom - d - 1, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d - 1, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static Region RoundRegion(int width, int height, int radius)
        {
            using (GraphicsPath path = Round(new Rectangle(0, 0, width, height), radius))
                return new Region(path);
        }

        
        internal static void DrawFrost(Graphics g, int offsetX, int offsetY, int width, int height, float alpha)
        {
            Bitmap frost = Frost;
            if (frost == null) return;
            Rectangle src = Rectangle.Intersect(new Rectangle(offsetX, offsetY, width, height),
                new Rectangle(0, 0, frost.Width, frost.Height));
            if (src.Width <= 0 || src.Height <= 0) return;
            using (ImageAttributes attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(new ColorMatrix { Matrix33 = alpha },
                    ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(frost, new Rectangle(src.X - offsetX, src.Y - offsetY, src.Width, src.Height),
                    src.X, src.Y, src.Width, src.Height, GraphicsUnit.Pixel, attributes);
            }
        }
    }

    
    internal sealed class Pill : Button
    {
        internal bool Active;
        
        
        internal float Anim;

        internal Pill(string text)
        {
            Text = text;
            Cursor = Cursors.Hand;
            Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            BackColor = Color.Transparent;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
        }

        private bool hover;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Slice.PaintBehind(this, g, Width, Height);
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            using (GraphicsPath path = Liquid.Round(rect, Height / 2))
            {
                
                using (SolidBrush shell = new SolidBrush(Color.FromArgb((int)Math.Round(58 + 74 * Anim), 255, 251, 253)))
                    g.FillPath(shell, path);

                GraphicsState state = g.Save();
                g.SetClip(path);
                
                Liquid.DrawFrost(g, Left, Top, Width, Height, 0.95f);
                
                using (SolidBrush wash = new SolidBrush(Mix(Color.FromArgb(84, 255, 255, 255), Color.FromArgb(196, Theme.On), Anim)))
                    g.FillRectangle(wash, rect);
                
                using (LinearGradientBrush gloss = new LinearGradientBrush(rect,
                    Color.FromArgb((int)Math.Round(108 - 20 * Anim), 255, 255, 255),
                    Color.FromArgb((int)Math.Round(12 - 8 * Anim), 255, 255, 255), 90F))
                    g.FillRectangle(gloss, rect);
                if (hover && !Active)
                {
                    using (SolidBrush lift = new SolidBrush(Color.FromArgb(52, 255, 255, 255)))
                        g.FillRectangle(lift, rect);
                }
                g.Restore(state);

                using (Pen edge = new Pen(Color.FromArgb((int)Math.Round(176 + 44 * Anim), 255, 255, 255), 1.5f))
                    g.DrawPath(edge, path);
            }
            TextRenderer.DrawText(g, Text, Font, rect, Mix(Theme.Text, Color.White, Anim),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }

        private static Color Mix(Color a, Color b, float k)
        {
            if (k <= 0f) return a;
            if (k >= 1f) return b;
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * k),
                (int)Math.Round(a.R + (b.R - a.R) * k),
                (int)Math.Round(a.G + (b.G - a.G) * k),
                (int)Math.Round(a.B + (b.B - a.B) * k));
        }
    }

    
    internal sealed class RoundedButton : Button
    {
        internal int Radius = 13;

        internal RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
        }

        private bool hover;
        private bool press;

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; press = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { press = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { press = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Slice.PaintBehind(this, g, Width, Height);
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            Color fill = BackColor;
            if (press) fill = Theme.Darken(fill, 8);
            else if (hover) fill = Theme.Lighten(fill, 10);
            using (GraphicsPath path = Liquid.Round(rect, Radius))
            {
                using (SolidBrush brush = new SolidBrush(fill)) g.FillPath(brush, path);
                GraphicsState state = g.Save();
                g.SetClip(path);
                using (LinearGradientBrush gloss = new LinearGradientBrush(rect,
                    Color.FromArgb(122, 255, 255, 255), Color.FromArgb(14, 255, 255, 255), 90F))
                    g.FillRectangle(gloss, rect);
                g.Restore(state);
                using (Pen edge = new Pen(Color.FromArgb(140, 255, 255, 255), 1.2f))
                    g.DrawPath(edge, path);
            }
            TextRenderer.DrawText(g, Text, Font, rect, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }

    
    internal sealed class RoundCheck : CheckBox
    {
        internal RoundCheck()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            slide.Interval = 16;
            slide.Tick += OnSlideTick;
            knob = Checked ? 1f : 0f;
        }

        private bool hover;
        private float knob;          
        private float slideFrom;
        private float slideTo;
        private int slideFrame;
        private const int SlideFrames = 10;   
        private readonly System.Windows.Forms.Timer slide = new System.Windows.Forms.Timer();

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnCheckedChanged(EventArgs e)
        {
            base.OnCheckedChanged(e);
            AnimateTo(Checked ? 1f : 0f);
        }

        private void AnimateTo(float target)
        {
            if (Math.Abs(knob - target) < 0.001f) { knob = target; Invalidate(); return; }
            slideFrom = knob;
            slideTo = target;
            slideFrame = 0;
            slide.Stop();
            slide.Start();
        }

        private void OnSlideTick(object sender, EventArgs e)
        {
            slideFrame++;
            float t = slideFrame / (float)SlideFrames;
            if (t > 1f) t = 1f;
            float ease = 1f - (float)Math.Pow(1 - t, 3);   
            knob = slideFrom + (slideTo - slideFrom) * ease;
            Invalidate();
            if (t >= 1f)
            {
                knob = slideTo;
                slide.Stop();
            }
        }

        private static Color Blend(Color a, Color b, float k)
        {
            if (k <= 0f) return a;
            if (k >= 1f) return b;
            return Color.FromArgb(
                (int)Math.Round(a.A + (b.A - a.A) * k),
                (int)Math.Round(a.R + (b.R - a.R) * k),
                (int)Math.Round(a.G + (b.G - a.G) * k),
                (int)Math.Round(a.B + (b.B - a.B) * k));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Slice.PaintBehind(this, g, Width, Height);

            Rectangle rect = new Rectangle(0, 0, Width, Height);
            
            int radius = Math.Max(10, Math.Min(Width, Height) / 2);
            using (GraphicsPath path = Liquid.Round(rect, radius))
            {
                using (SolidBrush wash = new SolidBrush(hover ? Color.FromArgb(44, 255, 255, 255) : Color.FromArgb(26, 255, 255, 255)))
                    g.FillPath(wash, path);
                using (Pen edge = new Pen(Color.FromArgb(72, 255, 255, 255), 1f))
                    g.DrawPath(edge, path);
            }

            
            string label = Text ?? "";
            string stateText = "";
            int split = label.LastIndexOf("     ", StringComparison.Ordinal);
            if (split > 0)
            {
                stateText = label.Substring(split).Trim();
                label = label.Substring(0, split);
            }
            int sw = 50;                                  
            int sh = Math.Min(26, Height - 8);            
            
            int gap = (int)Math.Round(0.5 / 2.54 * (DeviceDpi > 0 ? DeviceDpi : 96));
            if (gap < 14) gap = (int)Math.Round(0.5 / 2.54 * 96);
            int inkW;
            using (StringFormat typo = (StringFormat)StringFormat.GenericTypographic.Clone())
            {
                typo.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap;
                inkW = (int)Math.Ceiling(g.MeasureString(label, Font, new PointF(0f, 0f), typo).Width);
            }
            if (inkW <= 0) inkW = 8 * label.Length;
            int sx = 14 + inkW + gap;
            int maxSx = Width - sw - 6;
            if (sx > maxSx) sx = maxSx;
            int sy = (Height - sh) / 2;
            Rectangle textRect = new Rectangle(14, 0, Math.Max(20, sx - 14 - gap + 8), Height);
            TextRenderer.DrawText(g, label, Font, textRect, ForeColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            if (stateText.Length > 0)
            {
                using (Font bold = new Font(Font, FontStyle.Bold))
                    TextRenderer.DrawText(g, stateText, bold, textRect,
                        Color.FromArgb(150, Theme.Text),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            
            Rectangle track = new Rectangle(sx, sy, sw, sh);
            using (GraphicsPath path = Liquid.Round(track, sh / 2))
            {
                Color offColor = hover ? Color.FromArgb(150, 158, 166, 176) : Color.FromArgb(132, 158, 166, 176);
                Color trackColor = Blend(offColor, Color.FromArgb(255, Theme.On), knob);
                using (SolidBrush brush = new SolidBrush(trackColor)) g.FillPath(brush, path);
                using (Pen edge = new Pen(Color.FromArgb(56, 255, 255, 255), 1f)) g.DrawPath(edge, path);
            }
            int knobD = sh - 6;
            int travel = sw - knobD - 6;
            int kx = sx + 3 + (int)Math.Round(travel * knob);
            int ky = sy + 3;
            Rectangle knobRect = new Rectangle(kx, ky, knobD, knobD);
            using (SolidBrush shadow = new SolidBrush(Color.FromArgb(46, 0, 0, 0)))
                g.FillEllipse(shadow, kx, ky + 1, knobD, knobD);
            using (SolidBrush white = new SolidBrush(Color.White))
                g.FillEllipse(white, knobRect);
        }
    }

    
    internal static class Slice
    {
        internal static Bitmap Wallpaper;

        
        internal static Bitmap Crop(Bitmap src, Rectangle rect)
        {
            if (src == null) return null;
            rect = Rectangle.Intersect(rect, new Rectangle(0, 0, src.Width, src.Height));
            if (rect.Width <= 0 || rect.Height <= 0) return null;
            Bitmap bmp = new Bitmap(rect.Width, rect.Height, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
                g.DrawImage(src, new Rectangle(0, 0, rect.Width, rect.Height), rect, GraphicsUnit.Pixel);
            return bmp;
        }

        internal static void PaintBehind(Control control, Graphics g, int width, int height)
        {
            
            if (!(control is GlassPanel))
            {
                Bitmap baked = control.BackgroundImage as Bitmap;
                if (baked != null && baked.Width == width && baked.Height == height)
                {
                    g.DrawImageUnscaled(baked, 0, 0);
                    return;
                }
            }
            
            
            
            GlassPanel card = null;
            Control host = control.Parent;
            while (host != null)
            {
                GlassPanel found = host as GlassPanel;
                if (found != null) { card = found; break; }
                host = host.Parent;
            }
            if (card != null)
            {
                Bitmap cardBitmap = card.BackgroundImage as Bitmap;
                if (cardBitmap != null && cardBitmap.Width > 0 && cardBitmap.Height > 0)
                {
                    Point at = Abs(control);
                    Point org = Abs(card);
                    Rectangle want = new Rectangle(at.X - org.X, at.Y - org.Y, width, height);
                    Rectangle part = Rectangle.Intersect(want, new Rectangle(0, 0, cardBitmap.Width, cardBitmap.Height));
                    if (part.Width > 0 && part.Height > 0)
                    {
                        try
                        {
                            using (SolidBrush baseBrush = new SolidBrush(cardBitmap.GetPixel(
                                Math.Max(0, Math.Min(cardBitmap.Width - 1, part.X + 1)),
                                Math.Max(0, Math.Min(cardBitmap.Height - 1, part.Y + 1)))))
                                g.FillRectangle(baseBrush, 0, 0, width, height);
                        }
                        catch (ArgumentException) { }
                        g.DrawImage(cardBitmap,
                            new Rectangle(part.X - want.X, part.Y - want.Y, part.Width, part.Height),
                            part.X, part.Y, part.Width, part.Height, GraphicsUnit.Pixel);
                        return;
                    }
                }
                using (SolidBrush brush = new SolidBrush(Theme.Surface)) g.FillRectangle(brush, 0, 0, width, height);
                return;
            }
            Bitmap wallpaper = Wallpaper;
            if (wallpaper == null || wallpaper.Width <= 0) return;
            int offsetX = control.Left;
            int offsetY = control.Top;
            Control parent = control.Parent;
            while (parent != null && !(parent is MainForm))
            {
                offsetX += parent.Left;
                offsetY += parent.Top;
                parent = parent.Parent;
            }
            Rectangle src = Rectangle.Intersect(new Rectangle(offsetX, offsetY, width, height),
                new Rectangle(0, 0, wallpaper.Width, wallpaper.Height));
            if (src.Width <= 0 || src.Height <= 0) return;
            
            try
            {
                int cx = Math.Max(0, Math.Min(wallpaper.Width - 1, offsetX + width / 2));
                int cy = Math.Max(0, Math.Min(wallpaper.Height - 1, offsetY + height / 2));
                using (SolidBrush baseBrush = new SolidBrush(wallpaper.GetPixel(cx, cy)))
                    g.FillRectangle(baseBrush, 0, 0, width, height);
            }
            catch (ArgumentException) { }
            g.DrawImage(wallpaper, new Rectangle(src.X - offsetX, src.Y - offsetY, src.Width, src.Height),
                src.X, src.Y, src.Width, src.Height, GraphicsUnit.Pixel);
        }

        
        internal static Point Abs(Control control)
        {
            int x = control.Left;
            int y = control.Top;
            Control parent = control.Parent;
            while (parent != null && !(parent is MainForm))
            {
                x += parent.Left;
                y += parent.Top;
                parent = parent.Parent;
            }
            return new Point(x, y);
        }

        
        internal static void Attach(Control control)
        {
            if (control == null || control.IsDisposed) return;
            if (control is GlassPanel) return;
            if (!(control is Pill || control is RoundedButton || control is RoundCheck || control is CoverArt || control is LyricView)) return;
            if (control.Width <= 0 || control.Height <= 0) return;
            GlassPanel card = null;
            Control host = control.Parent;
            while (host != null)
            {
                GlassPanel found = host as GlassPanel;
                if (found != null) { card = found; break; }
                host = host.Parent;
            }
            if (card != null)
            {
                
                
                
                Image stale = control.BackgroundImage;
                if (stale != null)
                {
                    control.BackgroundImage = null;
                    stale.Dispose();
                }
                return;
            }
            Bitmap src = Wallpaper;
            if (src == null || src.Width <= 0 || src.Height <= 0) return;
            Point at = Abs(control);
            Bitmap patch = Crop(src, new Rectangle(at.X, at.Y, control.Width, control.Height));
            if (patch == null) return;
            Image old = control.BackgroundImage;
            control.BackgroundImage = patch;
            control.BackgroundImageLayout = ImageLayout.None;
            if (old != null && !ReferenceEquals(old, patch)) old.Dispose();
        }

        
        internal static void RebindAll(Control root)
        {
            if (root == null) return;
            foreach (Control child in root.Controls)
            {
                if (child == null || child.IsDisposed) continue;
                Attach(child);
                if (child.Controls.Count > 0) RebindAll(child);
            }
        }
    }

    internal sealed class GlassPanel : Panel
    {
        internal Color Tint = Color.FromArgb(236, 255, 251, 252);
        internal int Radius = 30;

        internal GlassPanel()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = Theme.Window;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            
            
            
            Slice.PaintBehind(this, e.Graphics, Width, Height);
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            
            
            Slice.PaintBehind(this, e.Graphics, Width, Height);
            if (BackgroundImage != null) e.Graphics.DrawImageUnscaled(BackgroundImage, 0, 0);
            Sakura.Draw(e.Graphics, -Left, -Top, Width, Height);
            Snow.Draw(e.Graphics, -Left, -Top, Width, Height);
        }
    }

    
    
    internal sealed class RoundField : Panel
    {
        internal int Radius = 9;
        internal Color Fill = Theme.Field;

        internal RoundField()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = Theme.Field;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Slice.PaintBehind(this, g, Width, Height);
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            int radius = Math.Max(3, Math.Min(Radius, Math.Min(Width, Height) / 2));
            using (GraphicsPath path = Liquid.Round(rect, radius))
            {
                using (SolidBrush brush = new SolidBrush(Fill)) g.FillPath(brush, path);
                using (Pen edge = new Pen(Color.FromArgb(150, 255, 255, 255), 1.2f)) g.DrawPath(edge, path);
            }
        }
    }

    
    
    internal sealed class WmpAudio
    {
        private object wmp;
        private object controls;
        private object settings;

        internal bool Ready { get { return wmp != null; } }

        private static object Get(object target, string name)
        {
            return target.GetType().InvokeMember(name, BindingFlags.GetProperty, null, target, null);
        }

        private static void Set(object target, string name, object value)
        {
            target.GetType().InvokeMember(name, BindingFlags.SetProperty, null, target, new object[] { value });
        }

        private static object Call(object target, string name)
        {
            return target.GetType().InvokeMember(name, BindingFlags.InvokeMethod, null, target, null);
        }

        internal bool Create()
        {
            if (wmp != null) return true;
            try
            {
                Type type = Type.GetTypeFromProgID("WMPlayer.OCX");
                if (type == null) return false;
                wmp = Activator.CreateInstance(type);
                Set(wmp, "uiMode", "invisible");
                controls = Get(wmp, "controls");
                settings = Get(wmp, "settings");
                return wmp != null && controls != null && settings != null;
            }
            catch (Exception)
            {
                wmp = null;
                return false;
            }
        }

        internal bool Play(string url)
        {
            if (wmp == null) return false;
            try
            {
                Set(wmp, "URL", url);
                Call(controls, "play");
                return true;
            }
            catch (Exception) { return false; }
        }

        internal void Pause() { try { Call(controls, "pause"); } catch (Exception) { } }
        internal void Resume() { try { Call(controls, "play"); } catch (Exception) { } }
        internal void Stop() { try { Call(controls, "stop"); } catch (Exception) { } }

        internal int Volume
        {
            set { try { Set(settings, "volume", Math.Max(0, Math.Min(100, value))); } catch (Exception) { } }
        }

        internal double Position
        {
            get { try { return Convert.ToDouble(Get(controls, "currentPosition"), CultureInfo.InvariantCulture); } catch (Exception) { return 0; } }
        }

        internal double Duration
        {
            get
            {
                try
                {
                    object media = Get(wmp, "currentMedia");
                    if (media == null) return 0;
                    return Convert.ToDouble(Get(media, "duration"), CultureInfo.InvariantCulture);
                }
                catch (Exception) { return 0; }
            }
        }
    }

    
    internal sealed class CoverArt : Control
    {
        private Image art;

        internal Image Art
        {
            get { return art; }
            set
            {
                Image old = art;
                art = value;
                if (old != null && !ReferenceEquals(old, value)) old.Dispose();
                Invalidate();
            }
        }

        internal CoverArt()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = Theme.Card;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Slice.PaintBehind(this, g, Width, Height);
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            int radius = Math.Max(6, Math.Min(20, Math.Min(Width, Height) / 2));
            using (GraphicsPath path = Liquid.Round(rect, radius))
            {
                using (SolidBrush plate = new SolidBrush(Theme.Field))
                    g.FillPath(plate, path);
                if (art != null && art.Width > 0 && art.Height > 0)
                {
                    
                    
                    
                    float scale = Math.Min((float)Width / art.Width, (float)Height / art.Height);
                    int drawWidth = (int)Math.Ceiling(art.Width * scale);
                    int drawHeight = (int)Math.Ceiling(art.Height * scale);
                    using (Bitmap layer = new Bitmap(Width, Height, PixelFormat.Format32bppArgb))
                    {
                        using (Graphics lg = Graphics.FromImage(layer))
                        {
                            lg.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            lg.PixelOffsetMode = PixelOffsetMode.HighQuality;
                            lg.DrawImage(art, new Rectangle((Width - drawWidth) / 2, (Height - drawHeight) / 2, drawWidth, drawHeight));
                        }
                        using (TextureBrush brush = new TextureBrush(layer))
                        {
                            brush.WrapMode = WrapMode.Clamp;
                            g.FillPath(brush, path);
                        }
                    }
                }
                else
                {
                    using (Font note = new Font("Microsoft YaHei UI", Math.Max(16F, Height * 0.34F), FontStyle.Bold))
                        TextRenderer.DrawText(g, "♪", note, rect, Color.FromArgb(206, 232, 146, 174),
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }
                using (Pen edge = new Pen(Color.FromArgb(170, 255, 255, 255), 1.4f))
                    g.DrawPath(edge, path);
            }
        }
    }

    
    internal sealed class LyricView : Control
    {
        internal sealed class Line
        {
            internal double Time;
            internal string Text = "";
        }

        private readonly List<Line> lines = new List<Line>();
        private readonly System.Windows.Forms.Timer roll = new System.Windows.Forms.Timer();
        private readonly Font normalFont = new Font("Microsoft YaHei UI", 9F);
        private readonly Font currentFont = new Font("Microsoft YaHei UI", 10.5F, FontStyle.Bold);
        private readonly Font hintFont = new Font("Microsoft YaHei UI", 8.5F);
        private int index = -1;
        private float scroll;
        private double position;
        private string hint = "♪   双击一首歌开始，歌词会自动跟着滚动";

        internal LyricView()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            DoubleBuffered = true;
            BackColor = Theme.Card;
            roll.Interval = 33;
            roll.Tick += delegate { Step(); };
        }

        internal void SetLines(List<Line> value)
        {
            lines.Clear();
            if (value != null) lines.AddRange(value);
            index = -1;
            scroll = 0f;
            roll.Stop();
            if (lines.Count == 0) hint = "♪   这首歌没有歌词（纯音乐或需要会员）";
            Invalidate();
        }

        internal void Clear()
        {
            lines.Clear();
            index = -1;
            scroll = 0f;
            hint = "♪   双击一首歌开始，歌词会自动跟着滚动";
            roll.Stop();
            Invalidate();
        }

        
        internal void Seek(double seconds)
        {
            position = seconds < 0 ? 0 : seconds;
            if (lines.Count == 0) return;
            int target = -1;
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Time <= position + 0.2) target = i;
                else break;
            }
            if (target == index) return;
            index = target;
            if (!roll.Enabled) roll.Start();
        }

        private void Step()
        {
            float target = index < 0 ? 0f : index;
            float diff = target - scroll;
            if (Math.Abs(diff) <= 0.02f)
            {
                scroll = target;
                roll.Stop();
                Invalidate();
                return;
            }
            scroll += diff * 0.28f;
            Invalidate();
        }

        protected override void OnPaintBackground(PaintEventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            Slice.PaintBehind(this, g, Width, Height);
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            using (GraphicsPath path = Liquid.Round(rect, 14))
            {
                using (SolidBrush plate = new SolidBrush(Color.FromArgb(54, 255, 255, 255)))
                    g.FillPath(plate, path);
                using (Pen edge = new Pen(Color.FromArgb(120, 255, 255, 255), 1.2F))
                    g.DrawPath(edge, path);
            }
            if (lines.Count == 0)
            {
                TextRenderer.DrawText(g, hint, hintFont, rect, Theme.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                return;
            }
            const int lineHeight = 26;
            int centerY = Height / 2;
            Region oldClip = g.Clip;
            using (GraphicsPath path = Liquid.Round(rect, 14)) g.SetClip(path);
            using (StringFormat fmt = new StringFormat())
            {
                fmt.Alignment = StringAlignment.Center;
                fmt.LineAlignment = StringAlignment.Center;
                fmt.Trimming = StringTrimming.EllipsisCharacter;
                fmt.FormatFlags = StringFormatFlags.NoWrap;
                int from = Math.Max(0, (int)Math.Floor(scroll) - 3);
                int to = Math.Min(lines.Count - 1, (int)Math.Ceiling(scroll) + 3);
                for (int i = from; i <= to; i++)
                {
                    float y = centerY + (i - scroll) * lineHeight;
                    if (y < -lineHeight || y > Height + lineHeight) continue;
                    bool active = i == index;
                    int distance = Math.Abs(i - (int)Math.Round(scroll));
                    int alpha = active ? 255 : Math.Max(96, 214 - distance * 46);
                    Color color = active ? Theme.Accent : Theme.Muted;
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb(alpha, color)))
                    {
                        RectangleF box = new RectangleF(12f, y - lineHeight / 2f, Width - 24f, lineHeight);
                        g.DrawString(lines[i].Text, active ? currentFont : normalFont, brush, box, fmt);
                    }
                }
            }
            g.Clip = oldClip;
            
            using (LinearGradientBrush top = new LinearGradientBrush(new Rectangle(0, 0, Width, 24),
                Color.FromArgb(158, Theme.Card), Color.FromArgb(0, Theme.Card), LinearGradientMode.Vertical))
                g.FillRectangle(top, 0, 0, Width, 24);
            using (LinearGradientBrush bottom = new LinearGradientBrush(new Rectangle(0, Height - 24, Width, 24),
                Color.FromArgb(0, Theme.Card), Color.FromArgb(158, Theme.Card), LinearGradientMode.Vertical))
                g.FillRectangle(bottom, 0, Height - 24, Width, 24);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                roll.Stop();
                roll.Dispose();
                normalFont.Dispose();
                currentFont.Dispose();
                hintFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class Song
    {
        internal long Id;
        internal string Name = "";
        internal string Artist = "";
        internal int Duration;
        internal string Url = "";
        internal string Pic = "";

        internal string Display
        {
            get
            {
                int seconds = Math.Max(0, Duration / 1000);
                return string.Format("{0}  —  {1}   [{2:00}:{3:00}]", Name, Artist, seconds / 60, seconds % 60);
            }
        }
    }

    
    internal static class Clock
    {
        [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint ms);
        private static bool fast;
        internal static void Fast()
        {
            if (fast) return;
            fast = true;
            try { timeBeginPeriod(1); } catch (Exception) { }
        }
    }

    internal sealed class MainForm : Form
    {
        private const string Root = @"D:\Windows-patched\Windows\MetroScenes\Binaries\Win64\ue4ss\Mods\FreeFly\";
        private const string CommandFile = Root + "dev_command.txt";
        private const string ConfigFile = Root + "panel_config.ini";
        private const string LogFile = @"D:\Windows-patched\Windows\MetroScenes\Binaries\Win64\ue4ss\UE4SS.log";
        private const string PreviewFile = Root + "model_preview.png";
        
        
        private const float UiK = 0.86f;
        private static int PageWidth = 1120;
        private const int DesignW = 1120;
        private const int DesignH = 950;
        private const int PageCount = 5;

        private sealed class CardRef
        {
            internal GlassPanel Panel;
            internal int BaseX;
            internal int Page;
        }

        private readonly CheckBox fly = new RoundCheck();
        private readonly CheckBox speed = new RoundCheck();
        private readonly CheckBox bots = new RoundCheck();
        private readonly CheckBox radBots = new RoundCheck();
        private readonly CheckBox noRecoil = new RoundCheck();
        private readonly CheckBox multiJump = new RoundCheck();
        private readonly CheckBox aimbot = new RoundCheck();
        private readonly CheckBox esp = new RoundCheck();
        private readonly CheckBox fireRate = new RoundCheck();
        private NumericUpDown moveMultiplier;
        private NumericUpDown flySpeed;
        private NumericUpDown botInterval;
        private NumericUpDown jumpCount;
        private NumericUpDown aimRange;
        private NumericUpDown aimFov;
        private NumericUpDown aimSmooth;
        private ComboBox aimPart;
        private NumericUpDown espRange;
        private NumericUpDown fireMultiplier;
        private readonly CheckBox snow = new RoundCheck();
        private readonly CheckBox anim = new RoundCheck();
        private readonly CheckBox autoFx = new RoundCheck();
        private readonly CheckBox desktopSnow = new RoundCheck();
        private readonly CheckBox danceMove = new RoundCheck();
        private readonly CheckBox autoRotate = new RoundCheck();
        private readonly CheckBox peek = new RoundCheck();
        private readonly CheckBox peekFly = new RoundCheck();
        
        private readonly CheckBox espBox = new RoundCheck();
        private readonly CheckBox espHealth = new RoundCheck();
        private readonly CheckBox espDist = new RoundCheck();
        private readonly CheckBox aimWarn = new RoundCheck();
        private readonly CheckBox infiniteAmmo = new RoundCheck();
        private readonly CheckBox godMode = new RoundCheck();
        private readonly CheckBox noCooldown = new RoundCheck();
        private readonly CheckBox gunSoul = new RoundCheck();
        
        private readonly CheckBox skyTint = new RoundCheck();
        private Panel skySwatch;
        private Label skyInfo;
        private bool skyReady;
        
        private readonly CheckBox kamui = new RoundCheck();
        private ListBox kamuiList;
        private TextBox kamuiName;
        private Label kamuiCount;
        private ComboBox kamuiMaps;
        private readonly List<int> kamuiRows = new List<int>();
        private string kamuiCurrentMap = "";
        private NumericUpDown rotateSpeed;
        private TextBox modelPath = new TextBox();
        private Button flyUp;
        private Button flyDown;
        private Button flyHover;
        private readonly System.Windows.Forms.Timer fadeTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer slideTimer = new System.Windows.Forms.Timer();
        private readonly Stopwatch slideClock = new Stopwatch();
        private float slideFrom;
        private const double SlideMs = 280.0;   
        private int slideFrames;
        private readonly System.Windows.Forms.Timer navTimer = new System.Windows.Forms.Timer();
        private readonly Stopwatch navClock = new Stopwatch();
        private readonly List<float> navFrom = new List<float>();
        private const double NavMs = 190.0;     
        private readonly System.Windows.Forms.Timer musicTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer musicWatch = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer toastTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer bootTimer = new System.Windows.Forms.Timer();
        private Label toast;
        private readonly TextBox output = new TextBox();
        private readonly Label connection = new Label();
        private readonly GlassPanel dragHeader = new GlassPanel();
        private readonly System.Windows.Forms.Timer statusTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer petalTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer uiTimer = new System.Windows.Forms.Timer();
        private readonly System.Windows.Forms.Timer hotkeyTimer = new System.Windows.Forms.Timer();
        private bool nDown, lDown;
        private IslandBootForm bootIsland;
        private bool bootReady;
        private bool closeAnimating;
        private bool closeReady;
        private bool parked;   
        private bool revealLogged;
        private readonly string uiFlagFile = Root + "ui_show.txt";
        
        private readonly string uiHideFile = Root + "ui_hide.txt";
        private DateTime uiHideSeen = DateTime.MinValue;
        
        private readonly string pidFile = Root + "panel_pid.txt";
        private DateTime uiFlagSeen = DateTime.MinValue;
        private string lastModel = "";
        private string modelRequest = "";
        private readonly List<GlassPanel> glass = new List<GlassPanel>();
        private readonly List<CardRef> cards = new List<CardRef>();
        private readonly List<Button> pageTabs = new List<Button>();
        private readonly List<Button> themeSwatches = new List<Button>();
        private Bitmap source;
        private Bitmap backdrop;
        
        private string customBg = "";
        private Label bgNow;
        private PictureBox bgPreview;
        private Process overlay;
        private Process snowProc;
        private bool loadedState;
        private bool dirty;
        private bool syncing;
        private DateTime syncHold = DateTime.MinValue;
        private System.Windows.Forms.Timer applyTimer;
        private float pagePos;
        private int pageIndex;

        
        private PictureBox preview;
        private Label modelNow;
        private TextBox packReport;
        private Label previewTip;
        private ListBox meshBox;
        private TextBox meshSearch;
        private Label meshCount;
        private readonly List<string> allMeshes = new List<string>();
        private readonly List<string> shownMeshes = new List<string>();
        private TextBox statusBox;


        
        private TextBox searchBox;        private ListBox songList;
        private TextBox playlistBox;
        private Label nowPlaying;
        private Label nowArtist;
        private CoverArt coverArt;
        private Label musicStatus;
        private Label progressLabel;
        private LyricView lyricView;
        private TextBox startSongBox;
        private string startSong = "唤水剑";
        private TrackBar volumeBar;
        private List<Song> songs = new List<Song>();
        private int songIndex = -1;
        private bool musicPaused;
        private WmpAudio audio = new WmpAudio();

        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);
        [DllImport("user32.dll")] private static extern bool PrintWindow(IntPtr hWnd, IntPtr hdc, uint flags);
        [DllImport("user32.dll")] private static extern bool GetWindowRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr hWnd, int attribute, ref int value, int size);
        
        [DllImport("user32.dll")] private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint affinity);
        
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);
        [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
        [StructLayout(LayoutKind.Sequential)] private struct RECT { internal int Left, Top, Right, Bottom; }

        
        private void ApplyWindowShape()
        {
            if (WindowState == FormWindowState.Minimized) return;
            int round = 2;
            try { DwmSetWindowAttribute(Handle, 33, ref round, sizeof(int)); }
            catch (Exception) { }
            if (Environment.OSVersion.Version.Build >= 22000)
            {
                if (Region != null)
                {
                    Region oldWin = Region;
                    Region = null;
                    oldWin.Dispose();
                }
                return;
            }
            using (GraphicsPath path = Liquid.Round(new Rectangle(0, 0, Width, Height), 20))
            {
                Region oldWin = Region;
                Region = new Region(path);
                if (oldWin != null) oldWin.Dispose();
            }
            
            
            Invalidate();
        }

        internal MainForm()
        {
            Clock.Fast();
            Text = "永恒v2.4";
            ClientSize = new Size(1120, 950);
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(40, 40);
            TopMost = true;
            BackColor = Theme.Window;
            ForeColor = Theme.Text;
            Font = new Font("Microsoft YaHei UI", 9F);
            DoubleBuffered = true;
            BuildLayout();
            foreach (NumericUpDown number in new[] { moveMultiplier, flySpeed, botInterval, jumpCount, aimRange, aimFov, aimSmooth, espRange, fireMultiplier, rotateSpeed })
                WireNumeric(number);
            snow.Checked = true;
            anim.Checked = true;
            autoFx.Checked = true;
            desktopSnow.CheckedChanged += delegate
            {
                SetDesktopSnow(desktopSnow.Checked);
                dirty = true;
                Note(desktopSnow.Checked ? "满屏雪花已开启（铺满整个桌面）" : "满屏雪花已关闭");
            };
            snow.CheckedChanged += delegate
            {
                Snow.Visible = snow.Checked;
                dirty = true;
                if (snow.Checked) Snow.Reset(ClientSize.Width, ClientSize.Height);
                else Snow.Flakes.Clear();
                Invalidate();
                for (int i = 0; i < glass.Count; i++) if (glass[i] != null && !glass[i].IsDisposed) glass[i].Invalidate();
            };
            anim.CheckedChanged += delegate { dirty = true; };
            AllowDrop = true;
            DragEnter += ModelDragEnter;
            DragDrop += ModelDragDrop;
            fadeTimer.Interval = 16;
            fadeTimer.Tick += FadeTick;
            slideTimer.Interval = 3;
            slideTimer.Tick += SlideTick;
            navTimer.Interval = 10;
            navTimer.Tick += NavTick;
            musicTimer.Interval = 600;
            musicTimer.Tick += MusicTick;
            
            musicWatch.Interval = 4000;
            musicWatch.Tick += delegate
            {
                musicWatch.Stop();
                if (musicStatus == null) return;
                bool ok = false;
                try { ok = audio.Position > 0.3 || audio.Duration > 0; } catch (Exception) { }
                if (!ok) musicStatus.Text = "音源打不开 ”";
            };
            toastTimer.Interval = 4200;
            toastTimer.Tick += ToastRestore;
            
            bootTimer.Interval = 2000;
            bootTimer.Tick += BootEffects;
            statusTimer.Interval = 2500;
            statusTimer.Tick += StatusTick;
            petalTimer.Interval = 80;
            petalTimer.Tick += PetalTick;
            uiTimer.Interval = 250;
            uiTimer.Tick += UiFocusTick;
            hotkeyTimer.Interval = 40;
            hotkeyTimer.Tick += HotkeyTick;
            hotkeyTimer.Start();
            source = LoadBackground("");
            
            Shown += delegate { InitializePanel(); };
            Resize += delegate { ApplyWindowShape(); RebuildArt(); };
            FormClosing += delegate(object s, FormClosingEventArgs e)
            {
                if (closeReady) return;
                e.Cancel = true;
                RequestClose();
            };
            FormClosed += delegate
            {
                try { if (File.Exists(pidFile)) File.Delete(pidFile); } catch (Exception) { }
                petalTimer.Stop();
                StopMusic();
                StopOverlay();
                StopDesktopSnow();
                if (bootIsland != null)
                {
                    try { bootIsland.Hide(); bootIsland.Dispose(); } catch (Exception) { }
                    bootIsland = null;
                }
            };
        }

        
        private void InitializePanel()        {
            if (bootReady) return;
            bootReady = true;
            ApplyWindowShape();
            RebuildArt();
            petalTimer.Start();
            statusTimer.Start();
            uiTimer.Start();
            musicTimer.Start();
            StatusTick(null, EventArgs.Empty);
            if (File.Exists(ConfigFile))
            {
                LoadConfig();
                ApplySettings(null, EventArgs.Empty);
            }
            if (startSongBox != null) startSongBox.Text = startSong;
            if (desktopSnow.Checked) SetDesktopSnow(true);
            bootTimer.Stop();
            if (autoFx.Checked) bootTimer.Start();
            if (godMode.Checked) Send("lua local M=_G.MetroPanel; if M then M.toggleGod(true) end");
        }

        private static void BootLog(string message)
        {
            try
            {
                File.AppendAllText(Path.Combine(Application.StartupPath, "island_boot.log"),
                    DateTime.Now.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture) + " panel " + message + "\r\n", Encoding.UTF8);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        
        
        private void CloakPanel(bool hidden)
        {
            try
            {
                int value = hidden ? 1 : 0;
                DwmSetWindowAttribute(Handle, 13, ref value, sizeof(int));
            }
            catch (Exception) { }
        }

        
        internal void StartUp()
        {
            try
            {
                try { File.WriteAllText(pidFile, Process.GetCurrentProcess().Id.ToString()); }
                catch (Exception) { }
                CreateControl();
                CloakPanel(true);
                InitializePanel();
            }
            catch (Exception) { }
            if (!anim.Checked)
            {
                CloakPanel(false);
                Show();
                return;
            }
            StartIslandReveal();
        }

        
        
        private bool StartIslandReveal()
        {
            DisposeIsland();
            revealLogged = false;
            try
            {
                bootIsland = new IslandBootForm();
                bootIsland.Configure(new Rectangle(Location.X, Location.Y, ClientSize.Width, ClientSize.Height), "永恒v2.4");
                bootIsland.Reveal += delegate(double value)
                {
                    if (IsDisposed || value <= 0.0) return;
                    if (!revealLogged) { revealLogged = true; BootLog("panel revealed, cloak off"); }
                    CloakPanel(false);
                    if (!Visible) Show();
                    bootIsland.StayOnTop();
                };
                bootIsland.Show();
                return true;
            }
            catch (Exception)
            {
                DisposeIsland();
                CloakPanel(false);
                if (!Visible) Show();
                return false;
            }
        }

        private void DisposeIsland()
        {
            if (bootIsland == null) return;
            try { bootIsland.Hide(); bootIsland.Dispose(); } catch (Exception) { }
            bootIsland = null;
        }

        
        
        private void ParkPanel()
        {
            if (parked || closeAnimating || closeReady || !Visible) return;
            if (bootIsland == null || !anim.Checked)
            {
                parked = true;
                BootLog("parked (instant)");
                Hide();
                return;
            }
            closeAnimating = true;
            Bitmap shot = null;
            try
            {
                shot = new Bitmap(ClientSize.Width, ClientSize.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(shot))
                    g.CopyFromScreen(Location.X, Location.Y, 0, 0, ClientSize);
            }
            catch (Exception) { }
            Hide();
            bootIsland.PlayClose(shot, delegate
            {
                try
                {
                    BeginInvoke((MethodInvoker)delegate
                    {
                        closeAnimating = false;
                        parked = true;
                        BootLog("parked (island collapsed)");
                        DisposeIsland();
                    });
                }
                catch (Exception) { }
            });
        }

        
        private void ResumePanel()
        {
            if (closeAnimating || closeReady) return;
            parked = false;
            BootLog("resume (island expand)");
            TopMost = true;
            if (!anim.Checked)
            {
                CloakPanel(false);
                Show();
                Activate();
                BringToFront();
                return;
            }
            CloakPanel(true);
            if (!StartIslandReveal())
            {
                CloakPanel(false);
                Show();
                Activate();
                BringToFront();
            }
        }

        
        
        private void RequestClose()
        {
            if (closeReady) { Close(); return; }
            if (closeAnimating) return;
            if (bootIsland == null || !anim.Checked || !Visible)
            {
                closeReady = true;
                Close();
                return;
            }
            closeAnimating = true;
            Bitmap shot = null;
            try
            {
                
                shot = new Bitmap(ClientSize.Width, ClientSize.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(shot))
                    g.CopyFromScreen(Location.X, Location.Y, 0, 0, ClientSize);
            }
            catch (Exception) { }
            Hide();
            bootIsland.PlayClose(shot, delegate
            {
                closeReady = true;
                try { BeginInvoke((MethodInvoker)delegate { Close(); }); }
                catch (Exception) { Application.Exit(); }
            });
        }

        private void Drag(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }

        private GlassPanel Card(string title, int page, int x, int y, int width, int height)
        {
            GlassPanel card = new GlassPanel
            {
                Location = new Point(x + page * PageWidth, y),
                Size = new Size(width, height)
            };
            
            
            Label cardTitle = Theme.Label(title, 18, 10, Math.Min(width - 36, 260), 10F);
            cardTitle.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            cardTitle.ForeColor = Theme.Accent;
            card.Controls.Add(cardTitle);
            card.MouseWheel += WheelPage;
            card.AllowDrop = true;
            card.DragEnter += ModelDragEnter;
            card.DragDrop += ModelDragDrop;
            Controls.Add(card);
            glass.Add(card);
            cards.Add(new CardRef { Panel = card, BaseX = x, Page = page });
            return card;
        }

        
        private void QueueApply()
        {
            if (syncing) return;
            dirty = true;
            syncHold = DateTime.Now.AddSeconds(2.5);
            if (applyTimer == null)
            {
                applyTimer = new System.Windows.Forms.Timer();
                applyTimer.Interval = 320;
                applyTimer.Tick += delegate { applyTimer.Stop(); ApplySettings(null, EventArgs.Empty); };
            }
            applyTimer.Stop();
            applyTimer.Start();
        }

        private void StyleToggle(CheckBox box, string text, Panel parent, int x, int y, int width)
        {
            box.Tag = text;
            box.Appearance = Appearance.Button;
            box.FlatStyle = FlatStyle.Flat;
            box.FlatAppearance.BorderSize = 0;
            box.Location = new Point(x, y);
            box.Size = new Size(width, 38);
            box.TextAlign = ContentAlignment.MiddleLeft;
            box.Padding = new Padding(16, 0, 0, 0);
            box.Font = new Font("Microsoft YaHei UI", 9.5F);
            box.Cursor = Cursors.Hand;
            UpdateToggle(box);
            box.CheckedChanged += delegate { UpdateToggle(box); QueueApply(); };
            parent.Controls.Add(box);
        }

        
        private void StyleSubToggle(CheckBox box, string text, Panel parent, int x, int y, int width)
        {
            StyleToggle(box, text, parent, x, y, width);
            box.Size = new Size(width, 32);
            box.Padding = new Padding(13, 0, 0, 0);
            box.Font = new Font("Microsoft YaHei UI", 8.5F);
        }

        private static void UpdateToggle(CheckBox box)
        {
            string text = box.Tag as string ?? box.Text;
            
            box.Text = text;
            box.BackColor = Color.Transparent;
            box.ForeColor = Theme.Text;
        }

        private void WireNumeric(NumericUpDown number) { if (number != null) number.ValueChanged += delegate { dirty = true; }; }
        private static string B(bool value) { return value ? "true" : "false"; }
        private static string N(NumericUpDown number) { return number.Value.ToString(CultureInfo.InvariantCulture); }
        private string AimPartCode() { return aimPart.SelectedIndex == 1 ? "CHEST" : aimPart.SelectedIndex == 2 ? "PELVIS" : "HEAD"; }

        private static string LuaString(string text)
        {
            if (text == null) return "''";
            return "'" + text.Replace("\\", "\\\\").Replace("'", "\\'").Replace("\r", "").Replace("\n", "") + "'";
        }

        private void MarkFlyButtons(int direction)
        {
            if (flyUp == null || flyDown == null || flyHover == null) return;
            flyUp.BackColor = direction == 1 ? Theme.On : Theme.CardLight;
            flyUp.ForeColor = direction == 1 ? Color.White : Theme.Text;
            flyDown.BackColor = direction == -1 ? Theme.On : Theme.CardLight;
            flyDown.ForeColor = direction == -1 ? Color.White : Theme.Text;
            flyHover.BackColor = direction == 0 ? Theme.On : Theme.CardLight;
            flyHover.ForeColor = direction == 0 ? Color.White : Theme.Text;
        }

        private void BuildLayout()
        {
            BuildHeader();
            BuildPageOne();
            BuildPageTwo();
            BuildPageThree();
            BuildPageFour();
            BuildPageFive();
            BuildPageSix();
            BuildNav();
            BuildFooter();
            foreach (Control control in Controls) AttachHover(control);
            foreach (GlassPanel panel in glass)
                foreach (Control control in panel.Controls) AttachHover(control);
            MarkFlyButtons(0);
            ApplyPagePos();
            MarkTabs();
            RoundInputs(this);
            ApplyUiScale();
        }

        
        
        private void ApplyUiScale()
        {
            float k = UiK;
            ScaleTree(this, k);
            for (int i = 0; i < cards.Count; i++)
                cards[i].BaseX = (int)Math.Round(cards[i].BaseX * k);
            PageWidth = (int)Math.Round(DesignW * k);
            ClientSize = new Size((int)Math.Round(DesignW * k), (int)Math.Round(DesignH * k));
            ApplyPagePos();
        }

        private static int Sx(float value, float k) { return (int)Math.Round(value * k); }

        private void ScaleTree(Control parent, float k)
        {
            foreach (Control child in parent.Controls)
            {
                Rectangle box = child.Bounds;
                int w = Math.Max(8, Sx(box.Width, k));
                int h = Math.Max(8, Sx(box.Height, k));
                child.SetBounds(Sx(box.X, k), Sx(box.Y, k), w, h);
                
                if (child.Region != null)
                {
                    int radius = child is GlassPanel ? 18 : 9;
                    if (child == statusBox || child == output) radius = 8;
                    Region old = child.Region;
                    child.Region = Liquid.RoundRegion(w, h, radius);
                    if (old != null) old.Dispose();
                }
                if (child.HasChildren) ScaleTree(child, k);
                Font font = child.Font;
                if (font != null && font.SizeInPoints > 1f)
                {
                    float size = Math.Max(6.5f, font.SizeInPoints * k);
                    try { child.Font = new Font(font.FontFamily, size, font.Style, GraphicsUnit.Point); }
                    catch (Exception) { }
                }
            }
        }

        
        private void RoundInputs(Control root)
        {
            foreach (Control child in root.Controls)
            {
                if (child is RoundField) { if (child.HasChildren) RoundInputs(child); continue; }
                TextBox text = child as TextBox;
                ListBox list = child as ListBox;
                PictureBox picture = child as PictureBox;
                NumericUpDown number = child as NumericUpDown;
                ComboBox combo = child as ComboBox;
                if (text != null)
                {
                    text.BorderStyle = BorderStyle.None;
                    
                    text.BackColor = text.Multiline ? Theme.Surface : Theme.Field;
                }
                if (list != null)
                {
                    list.BorderStyle = BorderStyle.None;
                    list.BackColor = Theme.Surface;
                }
                if (picture != null)
                {
                    picture.BorderStyle = BorderStyle.None;
                    picture.BackColor = Theme.Field;
                }
                if (number != null)
                {
                    number.BorderStyle = BorderStyle.None;
                    number.BackColor = Theme.Field;
                }
                if (combo != null)
                {
                    combo.FlatStyle = FlatStyle.Flat;
                    combo.BackColor = Theme.Field;
                }
                Control boxed = text != null ? text : (list != null ? (Control)list
                    : (number != null ? (Control)number : (Control)combo));
                if (boxed != null && boxed.Width > 24 && boxed.Height > 12 && boxed.Parent != null)
                {
                    
                    
                    boxed.BringToFront();
                    int padX = 8;
                    int padY = text != null ? 5 : (list != null ? 6 : 5);
                    SlotBehind(boxed, padX, padY);
                }
                
                if (picture != null && picture.Width > 24 && picture.Height > 16)
                {
                    Region old = picture.Region;
                    picture.Region = Liquid.RoundRegion(picture.Width, picture.Height, 9);
                    if (old != null) old.Dispose();
                }
                if (child.HasChildren) RoundInputs(child);
            }
        }

        
        private RoundField SlotBehind(Control control, int padX, int padY)
        {
            Control parent = control.Parent;
            if (parent == null) return null;
            if (padX < 2) padX = 2;
            if (padY < 2) padY = 2;
            RoundField field = new RoundField();
            field.Radius = 10;
            field.Fill = control.BackColor;
            field.BackColor = control.BackColor;
            field.Font = control.Font;
            field.SetBounds(control.Left - padX, control.Top - padY,
                control.Width + padX * 2, control.Height + padY * 2);
            parent.Controls.Add(field);
            
            parent.Controls.SetChildIndex(field, parent.Controls.Count - 1);
            return field;
        }

        private void BuildHeader()
        {
            dragHeader.Location = new Point(0, 0);
            dragHeader.Size = new Size(1120, 70);
            dragHeader.BackColor = Color.Transparent;
            dragHeader.Radius = 20;
            dragHeader.Tint = Color.FromArgb(196, 255, 248, 250);
            dragHeader.MouseDown += Drag;
            Controls.Add(dragHeader);
            glass.Add(dragHeader);
            Label title = Theme.Label("永恒v2.4", 20, 9, 440, 17F);
            title.Size = new Size(440, 38);
            title.Font = new Font("Microsoft YaHei UI", 17F, FontStyle.Bold);
            title.MouseDown += Drag;
            dragHeader.Controls.Add(title);
            Label subtitle = Theme.Label("公益项目禁止倒卖   ·   L 打开菜单", 23, 43, 440, 8F, true);
            subtitle.MouseDown += Drag;
            dragHeader.Controls.Add(subtitle);
            connection.Text = "●  正在连接";
            connection.Location = new Point(915, 17);
            connection.Size = new Size(110, 28);
            connection.ForeColor = Color.FromArgb(214, 128, 84);
            connection.TextAlign = ContentAlignment.MiddleCenter;
            dragHeader.Controls.Add(connection);
            Button close = Theme.Button("×", 1070, 12, 34, Theme.CardLight);
            close.Size = new Size(34, 34);
            close.Click += delegate { Close(); };
            dragHeader.Controls.Add(close);
            Button minimize = Theme.Button("—", 1030, 12, 34, Theme.CardLight);
            minimize.Size = new Size(34, 34);
            minimize.Click += delegate { WindowState = FormWindowState.Minimized; };
            dragHeader.Controls.Add(minimize);
            dragHeader.Controls.Add(Theme.Label("官方群聊1093273040", 928, 44, 90, 8F, true));
        }

        private void BuildPageOne()
        {            Panel movement = Card("移动与飞行", 0, 16, 88, 352, 322);
            StyleToggle(fly, "自由飞行   ·   菜单开关", movement, 17, 39, 318);
            StyleToggle(speed, "人物移速   ·   P", movement, 17, 80, 318);
            movement.Controls.Add(Theme.Label("飞行速度  cm/s", 18, 124, 170, 9F, true));
            flySpeed = Theme.Number(5200m, 500m, 30000m, 500m, 0, 196, 120);
            movement.Controls.Add(flySpeed);
            movement.Controls.Add(Theme.Label("移速倍率", 18, 162, 170, 9F, true));
            moveMultiplier = Theme.Number(5.0m, 1.0m, 20.0m, 0.5m, 1, 196, 158);
            movement.Controls.Add(moveMultiplier);
            flyUp = Theme.Button("上升", 18, 198, 106, Theme.Accent);
            flyUp.Size = new Size(106, 32);
            flyUp.Click += delegate { Send("lua local M=_G.MetroPanel; if M then M.setFlyVertical(1) end"); MarkFlyButtons(1); };
            movement.Controls.Add(flyUp);
            flyDown = Theme.Button("下降", 130, 198, 106, Theme.Accent);
            flyDown.Size = new Size(106, 32);
            flyDown.Click += delegate { Send("lua local M=_G.MetroPanel; if M then M.setFlyVertical(-1) end"); MarkFlyButtons(-1); };
            movement.Controls.Add(flyDown);
            flyHover = Theme.Button("悬停", 242, 198, 94, Theme.CardLight);
            flyHover.Size = new Size(94, 32);
            flyHover.Click += delegate { Send("lua local M=_G.MetroPanel; if M then M.setFlyVertical(0) end"); MarkFlyButtons(0); };
            movement.Controls.Add(flyHover);
            movement.Controls.Add(Theme.Label("点按升降，再点悬停即停", 18, 236, 310, 8F, true, 22));
            movement.Controls.Add(Theme.Label("空格 / Ctrl 仍可临时升降，Shift 加速", 18, 258, 310, 8F, true, 22));
            movement.Controls.Add(Theme.Label("飞行开关是总闸，右侧可再套探头判断", 18, 280, 320, 8F, true, 22));

            Panel peekCard = Card("探头", 0, 384, 88, 360, 214);
            StyleToggle(peek, "允许左右探头", peekCard, 17, 46, 326);
            StyleToggle(peekFly, "只有探头时才飞行   ·   Q / E", peekCard, 17, 94, 326);
            peekCard.Controls.Add(Theme.Label("开启探头飞行后：先开飞行总闸，再按住 Q / E 探头才起飞；松开探头立刻恢复走路，适合贴墙试探位置。", 18, 144, 330, 8F, true, 60));

            Panel botGroup = Card("Bot 刷新", 0, 384, 314, 720, 158);
            StyleToggle(bots, "普通 Bot 高刷新", botGroup, 17, 32, 326);
            StyleToggle(radBots, "辐射区 Bot   ·   近身地面生成", botGroup, 17, 76, 326);
            botGroup.Controls.Add(Theme.Label("刷新间隔（秒）", 380, 122, 170, 9F, true, 22));
            botInterval = Theme.Number(3.0m, 0.5m, 30.0m, 0.5m, 1, 566, 118);
            botGroup.Controls.Add(botInterval);


            Panel hotkeyCard = Card("快捷键 / 公告", 0, 760, 88, 344, 214);            string[] lines =
            {
                "L          打开本菜单 ",
                "N          收起本菜单 ",
                "P          切换人物移速 ",
                "有什么bug请反馈"
            };
            int top = 38;
            foreach (string line in lines)
            {
                hotkeyCard.Controls.Add(Theme.Label(line, 18, top, 320, 9F));
                top += 36;
            }

            Panel statusCard = Card("实时状态", 0, 16, 486, 1088, 192);
            statusBox = new TextBox
            {
                Location = new Point(18, 34), Size = new Size(1052, 148),
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.None,
                BackColor = Theme.Surface, ForeColor = Theme.Text,
                BorderStyle = BorderStyle.None, Font = new Font("Consolas", 9F)
            };
            statusBox.Region = Liquid.RoundRegion(1052, 148, 10);
            statusCard.Controls.Add(statusBox);
        }

        private void BuildPageTwo()
        {
            Panel aimGroup = Card("自瞄", 1, 16, 88, 536, 320);
            StyleToggle(aimbot, "函数自瞄", aimGroup, 17, 46, 502);
            aimGroup.Controls.Add(Theme.Label("瞄准部位", 20, 108, 170, 9F, true));
            aimPart = new ComboBox
            {
                Location = new Point(200, 104), Size = new Size(310, 30),
                DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
                BackColor = Theme.CardLight, ForeColor = Theme.Text
            };
            aimPart.Items.AddRange(new object[] { "头部", "胸部", "骨盆" });
            aimPart.SelectedIndex = 0;
            aimPart.SelectedIndexChanged += delegate { dirty = true; };
            aimGroup.Controls.Add(aimPart);
            aimGroup.Controls.Add(Theme.Label("自瞄范围（米）", 20, 156, 170, 9F, true));
            aimRange = Theme.Number(200m, 10m, 1000m, 10m, 0, 200, 152);
            aimGroup.Controls.Add(aimRange);
            aimGroup.Controls.Add(Theme.Label("自瞄视角（度）", 20, 204, 170, 9F, true));
            aimFov = Theme.Number(45m, 1m, 180m, 5m, 0, 200, 200);
            aimGroup.Controls.Add(aimFov);
            aimGroup.Controls.Add(Theme.Label("平滑度（1–30）", 20, 252, 170, 9F, true));
            aimSmooth = Theme.Number(12m, 1m, 30m, 1m, 0, 200, 248);
            aimGroup.Controls.Add(aimSmooth);
            aimGroup.Controls.Add(Theme.Label("30 强锁，15 正常，7 软锁 · 自带掩体判断", 20, 288, 500, 8.5F, true, 24));

            
            Panel combat = Card("人物透视", 1, 568, 88, 536, 320);
            StyleToggle(esp, "人物透视  ", combat, 17, 46, 502);
            StyleSubToggle(espBox, "方框", combat, 17, 98, 240);
            StyleSubToggle(espHealth, "血量", combat, 281, 98, 240);
            StyleSubToggle(espDist, "距离", combat, 17, 140, 240);
            StyleSubToggle(aimWarn, "被瞄提醒", combat, 281, 140, 240);
            combat.Controls.Add(Theme.Label("透视距离（M）", 20, 192, 200, 9F, true));
            espRange = Theme.Number(300m, 20m, 2000m, 20m, 0, 240, 188);
            combat.Controls.Add(espRange);
            combat.Controls.Add(Theme.Label("子项各自独立，总开关关掉就全部不画", 20, 232, 500, 8.5F, true, 22));
            combat.Controls.Add(Theme.Label("被瞄提醒 ", 20, 256, 500, 8.5F, true, 22));
            combat.Controls.Add(Theme.Label("开透视没效果就把游戏切成无边框全屏", 20, 284, 500, 8.5F, true, 22));

            Panel weapon = Card("武器", 1, 16, 420, 536, 270);
            StyleToggle(fireRate, "武器射速修改", weapon, 17, 40, 300);
            fireMultiplier = Theme.Number(2.0m, 0.25m, 10.0m, 0.25m, 2, 366, 44);
            weapon.Controls.Add(fireMultiplier);
            weapon.Controls.Add(Theme.Label("倍率", 484, 48, 44, 8.5F, true, 20));
            StyleToggle(noRecoil, "子弹无后座", weapon, 17, 86, 502);
            StyleToggle(infiniteAmmo, "无限子弹{停用}", weapon, 17, 132, 502);
            StyleToggle(noCooldown, "无限冷却 {停用}", weapon, 17, 180, 502);
            StyleToggle(godMode, "无限血量", weapon, 17, 212, 502);
            
            godMode.CheckedChanged += delegate
            {
                if (syncing) return;
                syncHold = DateTime.Now.AddSeconds(2.5);
                Send("lua local M=_G.MetroPanel; if M then M.toggleGod(" + (godMode.Checked ? "true" : "false") + ") end");
            };

            
            Panel fun = Card("娱乐", 1, 568, 420, 536, 270);
            StyleToggle(multiJump, "人物连跳", fun, 17, 44, 300);
            jumpCount = Theme.Number(3m, 2m, 10m, 1m, 0, 366, 48);
            fun.Controls.Add(jumpCount);
            fun.Controls.Add(Theme.Label("次数", 484, 52, 40, 8.5F, true, 20));
            StyleToggle(danceMove, "跳舞时可移动", fun, 17, 92, 502);
            StyleToggle(autoRotate, "人物自动旋转", fun, 17, 138, 300);
            rotateSpeed = Theme.Number(90m, 10m, 720m, 10m, 0, 366, 142);
            fun.Controls.Add(rotateSpeed);
            fun.Controls.Add(Theme.Label("度/秒", 484, 146, 48, 8.5F, true, 20));
            StyleToggle(gunSoul, "枪魂 · 枪械环绕主角", fun, 17, 184, 502);
            fun.Controls.Add(Theme.Label("枪魂随机取本局已加载的枪，围着主角转", 20, 228, 500, 8.5F, true, 22));

            
            espBox.Checked = espHealth.Checked = espDist.Checked = aimWarn.Checked = true;
        }

        private void BuildPageThree()
        {
            Panel modelCard = Card("模型库", 2, 16, 88, 700, 570);
            modelCard.Controls.Add(Theme.Label("搜索", 20, 54, 40, 9F, true, 22));
            meshSearch = new TextBox
            {
                Location = new Point(64, 46), Size = new Size(314, 30),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9.5F)
            };
            meshSearch.TextChanged += delegate { RebuildMeshView(); };
            modelCard.Controls.Add(meshSearch);
            Button modelRefresh = Theme.Button("刷新列表", 372, 44, 100, Theme.CardLight);
            modelRefresh.Size = new Size(100, 34);
            modelRefresh.Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            modelRefresh.Click += delegate { RefreshModelList(); };
            modelCard.Controls.Add(modelRefresh);
            Button modelRestore = Theme.Button("还原原始外观", 480, 44, 202, Theme.CardLight);
            modelRestore.Size = new Size(202, 34);
            modelRestore.Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            modelRestore.Click += delegate
            {
                Send("lua local M=_G.MetroPanel; if M then M.restoreModel() end");
                if (modelNow != null) modelNow.Text = "当前：无改变";
                Note("已还原成原始外观");
            };
            modelCard.Controls.Add(modelRestore);

            meshBox = new ListBox
            {
                Location = new Point(18, 92), Size = new Size(664, 330),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9F),
                IntegralHeight = false
            };
            meshBox.SelectedIndexChanged += delegate
            {
                int i = meshBox.SelectedIndex;
                if (i >= 0 && i < shownMeshes.Count) modelPath.Text = shownMeshes[i];
            };
            meshBox.DoubleClick += delegate
            {
                int i = meshBox.SelectedIndex;
                if (i < 0 || i >= shownMeshes.Count) return;
                modelPath.Text = shownMeshes[i];
                ApplyModel();
            };
            modelCard.Controls.Add(meshBox);

            meshCount = Theme.Label("点“刷新列表”读取本局已载入的  bot 模型", 20, 430, 660, 8.5F, true, 22);
            modelCard.Controls.Add(meshCount);

            Button toSelf = Theme.Button("给自己换上", 18, 458, 220, Theme.On);
            toSelf.Size = new Size(220, 38);
            toSelf.Click += delegate
            {
                int i = meshBox.SelectedIndex;
                if (i >= 0 && i < shownMeshes.Count) modelPath.Text = shownMeshes[i];
                ApplyModel();
            };
            modelCard.Controls.Add(toSelf);
            Button toBots = Theme.Button("套用到全部人机", 248, 458, 240, Theme.Accent);
            toBots.Size = new Size(240, 38);
            toBots.Click += delegate { ApplyModelToBots(); };
            modelCard.Controls.Add(toBots);
            modelCard.Controls.Add(Theme.Label("双击列表也能换", 498, 470, 190, 8.5F, true, 22));

            modelPath = new TextBox
            {
                Location = new Point(18, 506), Size = new Size(664, 26),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Consolas", 8.5F)
            };
            modelPath.TextChanged += delegate { dirty = true; };
            modelCard.Controls.Add(modelPath);
            modelCard.Controls.Add(Theme.Label("当前选择 · 也可粘贴 /Game/ 路径 · 切护甲/捡枪会复原", 20, 536, 660, 8F, true, 20));
        }

        private void BuildPageFour()
        {
            Panel music = Card("音乐播放器", 3, 16, 88, 1088, 520);
            music.Controls.Add(Theme.Label("搜索歌曲 / 歌手", 18, 31, 220, 8F, true, 13));
            searchBox = new TextBox
            {
                Location = new Point(18, 50), Size = new Size(300, 27),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9F)
            };
            searchBox.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; BeginSearch(); }
            };
            music.Controls.Add(searchBox);
            Button search = Theme.Button("搜索", 326, 48, 96, Theme.On);
            search.Size = new Size(96, 32);
            search.Click += delegate { BeginSearch(); };
            music.Controls.Add(search);

            
            playlistBox = new TextBox
            {
                Location = new Point(18, 86), Size = new Size(300, 27),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9F)
            };
            playlistBox.KeyDown += delegate (object s, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; ImportPlaylist(); }
            };
            music.Controls.Add(playlistBox);
            Button importList = Theme.Button("导入歌单", 326, 84, 116, Theme.Accent);
            importList.Size = new Size(116, 32);
            importList.Click += delegate { ImportPlaylist(); };
            music.Controls.Add(importList);
            music.Controls.Add(Theme.Label("回车也能搜", 452, 92, 96, 8F, true));

            songList = new ListBox
            {
                Location = new Point(18, 124), Size = new Size(520, 352),
                BackColor = Theme.Surface, ForeColor = Theme.Text,
                BorderStyle = BorderStyle.FixedSingle, Font = new Font("Microsoft YaHei UI", 9F),
                DrawMode = DrawMode.Normal
            };
            songList.DoubleClick += delegate { PlaySelected(); };
            music.Controls.Add(songList);
            music.Controls.Add(Theme.Label("填歌单 ID（如 3778678），或粘贴歌单链接", 18, 482, 520, 8F, true));

            coverArt = new CoverArt();
            coverArt.Location = new Point(544, 26);
            coverArt.Size = new Size(84, 84);
            music.Controls.Add(coverArt);
            
            coverArt.BringToFront();

            nowPlaying = Theme.Label("播放滚木", 648, 30, 436, 11F, false, 30);
            nowPlaying.Font = new Font("Microsoft YaHei UI", 11F, FontStyle.Bold);
            music.Controls.Add(nowPlaying);
            nowArtist = Theme.Label("", 648, 62, 436, 8F, true, 22);
            music.Controls.Add(nowArtist);
            musicStatus = Theme.Label("双击播放", 648, 88, 436, 8F, true, 20);
            music.Controls.Add(musicStatus);
            music.Controls.Add(Theme.Label("进度", 648, 116, 50, 8F, true, 22));
            progressLabel = Theme.Label("00:00 / 00:00", 694, 116, 300, 8F, false, 22);
            music.Controls.Add(progressLabel);

            Button play = Theme.Button("播放 ", 560, 152, 110, Theme.On);
            play.Size = new Size(110, 34);
            play.Click += delegate { ResumeMusic(); };
            music.Controls.Add(play);
            Button pause = Theme.Button("暂停", 678, 152, 90, Theme.CardLight);
            pause.Size = new Size(90, 34);
            pause.Click += delegate { PauseMusic(); };
            music.Controls.Add(pause);
            Button stop = Theme.Button("停止", 776, 152, 90, Theme.CardLight);
            stop.Size = new Size(90, 34);
            stop.Click += delegate { StopMusic(); };
            music.Controls.Add(stop);
            Button next = Theme.Button("下一首", 874, 152, 96, Theme.Accent);
            next.Size = new Size(96, 34);
            next.Click += delegate { NextSong(); };
            music.Controls.Add(next);

            Button client = Theme.Button("跳转网易云", 560, 198, 200, Theme.CardLight);
            client.Size = new Size(200, 34);
            client.Click += delegate { OpenInClient(); };
            music.Controls.Add(client);

            music.Controls.Add(Theme.Label("音量", 560, 246, 70, 9F, true, 24));
            volumeBar = new TrackBar
            {
                Location = new Point(646, 240), Size = new Size(352, 40),
                Minimum = 0, Maximum = 100, Value = 70, TickFrequency = 10,
                BackColor = Theme.Card
            };
            volumeBar.Scroll += delegate { audio.Volume = volumeBar.Value; };
            music.Controls.Add(volumeBar);

            
            lyricView = new LyricView();
            lyricView.Location = new Point(544, 286);
            lyricView.Size = new Size(508, 186);
            music.Controls.Add(lyricView);
            lyricView.BringToFront();
            music.Controls.Add(Theme.Label("对接网易云音乐 · 会员歌没有音源，点“跳转网易云”用客户端听", 544, 478, 508, 8F, true, 16));
        }

        private void BuildPageFive()
        {
            Panel configCard = Card("参数配置", 4, 16, 88, 352, 420);
            configCard.Controls.Add(Theme.Label("保存位置：panel_config.ini", 18, 34, 300, 9F, true));
            Button cfgSave = Theme.Button("保存当前参数", 18, 56, 300, Theme.On);
            cfgSave.Size = new Size(300, 32);
            cfgSave.Click += delegate { SaveConfig(); };
            configCard.Controls.Add(cfgSave);
            Button cfgLoad = Theme.Button("读取已保存配置", 18, 94, 300, Theme.CardLight);
            cfgLoad.Size = new Size(300, 32);
            cfgLoad.Click += delegate { LoadConfig(); ApplySettings(null, EventArgs.Empty); };
            configCard.Controls.Add(cfgLoad);
            Button cfgReset = Theme.Button("恢复默认参数", 18, 132, 300, Theme.Danger);
            cfgReset.Size = new Size(300, 32);
            cfgReset.Click += delegate { DefaultConfig(); };
            configCard.Controls.Add(cfgReset);
            configCard.Controls.Add(Theme.Label("目前版本已经基本完善", 18, 176, 300, 8F, true, 22));
            configCard.Controls.Add(Theme.Label("如果你喜欢可以订阅我的项目", 18, 208, 310, 8F, true, 22));
            configCard.Controls.Add(Theme.Label("如果喜欢的人多后期可能会有交流群吧", 18, 232, 310, 8F, true, 22));
            configCard.Controls.Add(Theme.Label("但愿吧", 18, 264, 310, 8F, true, 22));
            configCard.Controls.Add(Theme.Label("配置文件就是纯文本 ini，可手动编辑", 18, 296, 310, 8F, true, 22));
            configCard.Controls.Add(Theme.Label("· 保存会覆盖同名 ini，重要配置先备份", 18, 336, 316, 8F, true, 22));
            configCard.Controls.Add(Theme.Label("· 换台电脑把 ini 一起拷过去就能用", 18, 360, 316, 8F, true, 22));

            Panel fx = Card("外观 ", 4, 384, 88, 352, 420);
            StyleToggle(snow, "菜单内雪花❄️", fx, 17, 39, 318);
            StyleToggle(anim, "界面动画{停用}", fx, 17, 80, 318);
            StyleToggle(autoFx, "糖心4109", fx, 17, 121, 318);
            fx.Controls.Add(Theme.Label("打开面板 自动落雪，并播放换水剑", 18, 166, 318, 8F, true, 32));
            StyleToggle(desktopSnow, "又是一年冬", fx, 17, 200, 318);
            fx.Controls.Add(Theme.Label("关闭全屏下雪", 18, 236, 318, 8F, true, 32));
            fx.Controls.Add(Theme.Label("启动自动播放（歌名，留空则不播）", 18, 276, 318, 8F, true, 20));
            startSongBox = new TextBox
            {
                Location = new Point(18, 298), Size = new Size(300, 26),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Field,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9F),
                Text = startSong
            };
            fx.Controls.Add(startSongBox);
            fx.Controls.Add(Theme.Label("改完点右边「保存当前参数」 ", 18, 332, 318, 8F, true, 20));

            Panel themeCard = Card("天空盒子", 4, 16, 520, 1088, 176);
            for (int i = 0; i < Theme.Palettes.Length; i++)
            {
                int index = i;
                Button swatch = Theme.Button(Theme.Palettes[i].Name, 18 + i * 258, 42, 246, Theme.Palettes[i].On);
                swatch.Size = new Size(246, 36);
                swatch.Click += delegate { ThemeSwitch(index, true); };
                themeCard.Controls.Add(swatch);
                themeSwatches.Add(swatch);
            }

            
            StyleToggle(skyTint, "局内天空", themeCard, 17, 96, 190);
            skyTint.CheckedChanged += delegate
            {
                if (!skyReady) return;
                WriteSkyKey("enabled", skyTint.Checked ? "1" : "0");
                Note(skyTint.Checked ? "局内天空已开启" : "局内天空已关闭 ");
            };
            Button skyPick = Theme.Button(" 天空颜色 ", 214, 96, 180, Theme.On);
            skyPick.Size = new Size(180, 34);
            skyPick.Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            skyPick.Click += delegate { PickSkyColor(); };
            themeCard.Controls.Add(skyPick);
            Button skyImg = Theme.Button("读取图片配色", 404, 96, 180, Theme.CardLight);
            skyImg.Size = new Size(180, 34);
            skyImg.Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            skyImg.Click += delegate { PickSkyImage(); };
            themeCard.Controls.Add(skyImg);

            skySwatch = new Panel
            {
                Location = new Point(600, 96), Size = new Size(48, 34),
                BackColor = SkyCurrentColor(), BorderStyle = BorderStyle.None
            };
            themeCard.Controls.Add(skySwatch);
            skyInfo = Theme.Label(SkySummary(), 660, 106, 400, 8F, true, 22);
            themeCard.Controls.Add(skyInfo);
            themeCard.Controls.Add(Theme.Label("因为游戏天空实际上是贴图，所以修改的其实是天际线的颜色", 17, 140, 1050, 8F, true, 20));
            skyTint.Checked = ReadSkyKey("enabled") != "0";
            skyReady = true;

            Panel bgCard = Card("UI底图", 4, 760, 88, 344, 420);
            bgNow = Theme.Label(BgSummary(), 18, 40, 308, 8F, true, 22);
            bgCard.Controls.Add(bgNow);
            Button bgPick = Theme.Button("选择图片 ", 18, 70, 308, Theme.On);
            bgPick.Size = new Size(308, 34);
            bgPick.Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            bgPick.Click += delegate { PickBackground(); };
            bgCard.Controls.Add(bgPick);
            Button bgReset = Theme.Button("恢复默认", 18, 112, 308, Theme.CardLight);
            bgReset.Size = new Size(308, 34);
            bgReset.Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold);
            bgReset.Click += delegate { ResetBackground(); };
            bgCard.Controls.Add(bgReset);
            bgPreview = new PictureBox
            {
                Location = new Point(18, 160), Size = new Size(308, 180),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Theme.CardLight, BorderStyle = BorderStyle.None
            };
            bgCard.Controls.Add(bgPreview);
            bgCard.Controls.Add(Theme.Label("支持 jpg / png / bmp，去Mods\\FreeFly里面改", 18, 350, 308, 8F, true, 22));
            bgCard.Controls.Add(Theme.Label("可以涩涩", 18, 374, 308, 8F, true, 22));
            UpdateBgPreview();
        }

        
        private string BgSummary()
        {
            if (customBg == null || customBg.Length == 0) return "当前：background.jpg（默认）";
            return "当前：" + customBg + "（自定义）";
        }

        
        private void UpdateBgPreview()
        {
            if (bgPreview == null || bgPreview.IsDisposed) return;
            Image old = bgPreview.Image;
            bgPreview.Image = null;
            if (old != null) old.Dispose();
            if (source == null) return;
            try { bgPreview.Image = new Bitmap(source); }
            catch (Exception) { }
        }

        private void PickBackground()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择加载界面图片";
                dialog.Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    string ext = Path.GetExtension(dialog.FileName).ToLowerInvariant();
                    if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".bmp")
                    {
                        Note("只支持 jpg / png / bmp");
                        return;
                    }
                    
                    Bitmap probe = TryLoadImage(dialog.FileName);
                    if (probe == null) { Note("鸟图读不出来"); return; }
                    probe.Dispose();

                    foreach (string old in Directory.GetFiles(Root, "custom_bg.*"))
                    {
                        try { File.Delete(old); }
                        catch (IOException) { }
                        catch (UnauthorizedAccessException) { }
                    }
                    string dest = Path.Combine(Root, "custom_bg" + ext);
                    File.Copy(dialog.FileName, dest, true);
                    customBg = Path.GetFileName(dest);
                    if (ApplyBackground()) Note("已更换底图：" + customBg + "（已保存）");
                }
                catch (IOException) { Note("换图失败：文件被占用或路径不可写"); }
                catch (UnauthorizedAccessException) { Note("换图失败：没有写入权限"); }
            }
        }

        private void ResetBackground()
        {
            customBg = "";
            if (ApplyBackground()) Note("已恢复默认底图（已保存）");
        }

        
        private bool ApplyBackground()
        {
            return ApplyBackground(true);
        }

        private bool ApplyBackground(bool persist)
        {
            Bitmap next = LoadBackground(customBg);
            if (next == null)
            {
                Note("找不到可用的底图，保留当前画面");
                return false;
            }
            Bitmap old = source;
            source = next;
            if (old != null && !ReferenceEquals(old, next)) old.Dispose();
            RebuildArt();
            if (bgNow != null && !bgNow.IsDisposed) bgNow.Text = BgSummary();
            UpdateBgPreview();
            if (persist) WriteIniKey("bgimage", customBg ?? "");
            return true;
        }

        
        private void WriteIniKey(string key, string value)
        {
            try
            {
                List<string> lines = new List<string>();
                if (File.Exists(ConfigFile)) lines.AddRange(File.ReadAllLines(ConfigFile));
                bool found = false;
                for (int i = 0; i < lines.Count; i++)
                {
                    string trimmed = lines[i].Trim();
                    int at = trimmed.IndexOf('=');
                    if (at <= 0) continue;
                    if (trimmed.Substring(0, at).Trim() != key) continue;
                    lines[i] = key + "=" + value;
                    found = true;
                }
                if (!found) lines.Add(key + "=" + value);
                File.WriteAllText(ConfigFile, string.Join("\r\n", lines.ToArray()) + "\r\n", new UTF8Encoding(true));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        
        
        
        private const string SkyIni = @"D:\Windows-patched\Windows\MetroScenes\Binaries\Win64\ue4ss\Mods\SkyImage\sky_config.ini";

        private string ReadSkyKey(string key)
        {
            try
            {
                if (!File.Exists(SkyIni)) return "";
                foreach (string line in File.ReadAllLines(SkyIni))
                {
                    string t = line.Trim();
                    if (t.Length == 0 || t.StartsWith("#")) continue;
                    int at = t.IndexOf('=');
                    if (at <= 0) continue;
                    if (t.Substring(0, at).Trim() == key) return t.Substring(at + 1).Trim();
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return "";
        }

        private void WriteSkyKey(string key, string value)
        {
            try
            {
                List<string> lines = new List<string>();
                if (File.Exists(SkyIni)) lines.AddRange(File.ReadAllLines(SkyIni));
                bool found = false;
                for (int i = 0; i < lines.Count; i++)
                {
                    string trimmed = lines[i].Trim();
                    if (trimmed.Length == 0 || trimmed.StartsWith("#")) continue;
                    int at = trimmed.IndexOf('=');
                    if (at <= 0) continue;
                    if (trimmed.Substring(0, at).Trim() != key) continue;
                    lines[i] = key + "=" + value;
                    found = true;
                }
                if (!found) lines.Add(key + "=" + value);
                File.WriteAllText(SkyIni, string.Join("\r\n", lines.ToArray()) + "\r\n", new UTF8Encoding(false));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static string SkyNum(double v)
        {
            return v.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private Color SkyCurrentColor()
        {
            string v = ReadSkyKey("rayleigh");
            if (v.Length > 0)
            {
                string[] parts = v.Split(',');
                double r, g, b;
                if (parts.Length >= 3 &&
                    double.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out r) &&
                    double.TryParse(parts[1].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out g) &&
                    double.TryParse(parts[2].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out b))
                {
                    return Color.FromArgb(
                        Math.Max(0, Math.Min(255, (int)Math.Round(r / 5.5 * 255))),
                        Math.Max(0, Math.Min(255, (int)Math.Round(g / 5.5 * 255))),
                        Math.Max(0, Math.Min(255, (int)Math.Round(b / 5.5 * 255))));
                }
            }
            return Color.FromArgb(150, 92, 76);
        }

        private string SkySummary()
        {
            Color c = SkyCurrentColor();
            return "当前天空色：" + c.R + "," + c.G + "," + c.B;
        }

        private void PickSkyColor()
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                dialog.FullOpen = true;
                dialog.AnyColor = true;
                dialog.Color = SkyCurrentColor();
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                WriteSkyPalette(dialog.Color, dialog.Color, dialog.Color, "自选颜色");
            }
        }

        private void PickSkyImage()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择一张图，自动算天空配色";
                dialog.Filter = "图片文件|*.jpg;*.jpeg;*.png;*.bmp";
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (Bitmap bmp = new Bitmap(dialog.FileName))
                    {
                        Color sky = SkyBandAvg(bmp, 0.0, 0.36);
                        Color hor = SkyBandAvg(bmp, 0.36, 0.64);
                        Color low = SkyBandAvg(bmp, 0.64, 1.0);
                        WriteSkyPalette(sky, hor, low, Path.GetFileName(dialog.FileName));
                    }
                }
                catch (Exception)
                {
                    Note("鸟图读不出来");
                }
            }
        }

        
        private static Color SkyBandAvg(Bitmap bmp, double y0, double y1)
        {
            int xStep = Math.Max(1, bmp.Width / 48);
            int yStep = Math.Max(1, bmp.Height / 48);
            int from = (int)(bmp.Height * y0);
            int to = (int)(bmp.Height * y1);
            if (to <= from) to = Math.Min(bmp.Height, from + 1);
            long r = 0, g = 0, b = 0, n = 0;
            for (int y = from; y < to; y += yStep)
            {
                for (int x = 0; x < bmp.Width; x += xStep)
                {
                    Color p = bmp.GetPixel(x, y);
                    r += p.R; g += p.G; b += p.B; n++;
                }
            }
            if (n == 0) return Color.Gray;
            return Color.FromArgb((int)(r / n), (int)(g / n), (int)(b / n));
        }

        
        private void WriteSkyPalette(Color sky, Color hor, Color fog, string from)
        {
            double sr = sky.R / 255.0, sg = sky.G / 255.0, sb = sky.B / 255.0;
            double mr = hor.R / 255.0, mg = hor.G / 255.0, mb = hor.B / 255.0;
            double fr = fog.R / 255.0, fg = fog.G / 255.0, fb = fog.B / 255.0;

            WriteSkyKey("enabled", "1");
            WriteSkyKey("rayleigh", SkyNum(sr * 5.5) + "," + SkyNum(sg * 5.5) + "," + SkyNum(sb * 5.5));
            WriteSkyKey("rayleigh_scale", "0.6");
            WriteSkyKey("mie", SkyNum(mr * 2.4) + "," + SkyNum(mg * 2.4) + "," + SkyNum(mb * 2.4));
            WriteSkyKey("mie_scale", "1.1");
            WriteSkyKey("absorption", "0.02,0.03,0.08");
            WriteSkyKey("absorption_scale", "0.02");
            WriteSkyKey("luminance", "1.15");
            WriteSkyKey("multiscatter", "1.0");
            WriteSkyKey("fog", SkyNum(fr) + "," + SkyNum(fg) + "," + SkyNum(fb));
            WriteSkyKey("fog_on", "1");

            if (skySwatch != null && !skySwatch.IsDisposed) skySwatch.BackColor = sky;
            if (skyInfo != null && !skyInfo.IsDisposed)
                skyInfo.Text = "当前天空色：" + sky.R + "," + sky.G + "," + sky.B + "（" + from + "）";
            if (skyTint != null && !skyTint.Checked)
            {
                skyReady = false;
                skyTint.Checked = true;
                skyReady = true;
            }
            Note("局内天空配色已更新（" + from + "），进图 1 秒内生效；F8 可开关");
        }

        
        
        
        private static string KamuiFile { get { return Root + "kamui_points.txt"; } }
        private static string KamuiMapFile { get { return Root + "kamui_map.txt"; } }

        private sealed class KamuiEntry
        {
            internal string Map;
            internal string Name;
            internal string X;
            internal string Y;
            internal string Z;
        }

        private void BuildPageSix()
        {
            Panel gate = Card("神威 ", 2, 736, 88, 368, 570);
            gate.Controls.Add(Theme.Label("地图 ", 18, 34, 60, 8.5F, true, 20));
            kamuiMaps = new ComboBox
            {
                Location = new Point(18, 56), Size = new Size(332, 26),
                DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Field, ForeColor = Theme.Text,
                Font = new Font("Microsoft YaHei UI", 9F)
            };
            kamuiMaps.SelectedIndexChanged += delegate { RefreshKamuiList(); };
            gate.Controls.Add(kamuiMaps);

            kamuiList = new ListBox
            {
                Location = new Point(18, 92), Size = new Size(332, 230),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9F),
                IntegralHeight = false
            };
            kamuiList.DoubleClick += delegate { KamuiTeleportSelected(); };
            gate.Controls.Add(kamuiList);
            kamuiCount = Theme.Label("这张图还没记录坐标", 20, 328, 330, 8.5F, true, 18);
            gate.Controls.Add(kamuiCount);

            kamuiName = new TextBox
            {
                Location = new Point(18, 356), Size = new Size(332, 28),
                BorderStyle = BorderStyle.FixedSingle, BackColor = Theme.Surface,
                ForeColor = Theme.Text, Font = new Font("Microsoft YaHei UI", 9F)
            };
            gate.Controls.Add(kamuiName);
            Button rec = Theme.Button("记录当前位置", 18, 392, 332, Theme.On);
            rec.Size = new Size(332, 34);
            rec.Click += delegate { KamuiRecord(); };
            gate.Controls.Add(rec);
            Button tp = Theme.Button("传送到选中", 18, 432, 332, Theme.CardLight);
            tp.Size = new Size(332, 34);
            tp.Click += delegate { KamuiTeleportSelected(); };
            gate.Controls.Add(tp);
            Button del = Theme.Button("删除选中", 18, 472, 332, Theme.CardLight);
            del.Size = new Size(332, 34);
            del.Click += delegate { KamuiDeleteSelected(); };
            gate.Controls.Add(del);
            StyleToggle(kamui, "神威 · 旋转后传送{停用}", gate, 18, 520, 332);
            
            kamui.CheckedChanged += delegate
            {
                if (syncing) return;
                syncHold = DateTime.Now.AddSeconds(3.0);
                if (!kamui.Checked)
                {
                    Send("lua local M=_G.MetroPanel; if M then M.toggleKamui(false) end");
                    return;
                }
                string reason;
                int abs = SelectedKamuiIndex(out reason);
                if (abs < 1)
                {
                    syncing = true;
                    kamui.Checked = false;
                    syncing = false;
                    Note(reason);
                    return;
                }
                Send("lua local M=_G.MetroPanel; if M then M.toggleKamui(true, " + abs + ") end");
                Note("镜头开转，转完落到：" + kamuiList.Items[kamuiList.SelectedIndex].ToString());
            };
        }

        
        private string KamuiCurrentMap()
        {
            if (kamuiCurrentMap != null && kamuiCurrentMap.Length > 0) return kamuiCurrentMap;
            try
            {
                if (File.Exists(KamuiMapFile)) kamuiCurrentMap = File.ReadAllText(KamuiMapFile).Trim();
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return kamuiCurrentMap ?? "";
        }

        private List<KamuiEntry> KamuiEntries()
        {
            List<KamuiEntry> list = new List<KamuiEntry>();
            try
            {
                if (!File.Exists(KamuiFile)) return list;
                foreach (string line in File.ReadAllLines(KamuiFile))
                {
                    string raw = line.Trim();
                    if (raw.Length == 0) continue;
                    string[] p = raw.Split('|');
                    KamuiEntry e = new KamuiEntry();
                    if (p.Length >= 5) { e.Map = p[0].Trim(); e.Name = p[1]; e.X = p[2]; e.Y = p[3]; e.Z = p[4]; }
                    else if (p.Length == 4) { e.Map = "未标注"; e.Name = p[0]; e.X = p[1]; e.Y = p[2]; e.Z = p[3]; }
                    else continue;
                    if (e.Map.Length == 0) e.Map = "未标注";
                    list.Add(e);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return list;
        }

        
        private void RefreshKamui()
        {
            if (kamuiMaps == null || kamuiMaps.IsDisposed) return;
            string current = KamuiCurrentMap();
            string keep = kamuiMaps.SelectedItem as string;
            List<string> maps = new List<string>();
            if (current.Length > 0) maps.Add(current);
            foreach (KamuiEntry e in KamuiEntries())
                if (!maps.Contains(e.Map)) maps.Add(e.Map);
            kamuiMaps.BeginUpdate();
            kamuiMaps.Items.Clear();
            foreach (string map in maps) kamuiMaps.Items.Add(map);
            kamuiMaps.EndUpdate();
            int want = 0;
            if (keep != null && keep.Length > 0)
            {
                int at = maps.IndexOf(keep);
                if (at >= 0) want = at;
            }
            if (kamuiMaps.Items.Count > 0) kamuiMaps.SelectedIndex = want;
            RefreshKamuiList();
        }

        private void RefreshKamuiList()
        {
            if (kamuiList == null || kamuiList.IsDisposed) return;
            string map = kamuiMaps == null ? "" : (kamuiMaps.SelectedItem as string ?? "");
            kamuiList.BeginUpdate();
            kamuiList.Items.Clear();
            kamuiRows.Clear();
            int n = 0;
            List<KamuiEntry> all = KamuiEntries();
            for (int i = 0; i < all.Count; i++)
            {
                KamuiEntry e = all[i];
                if (map.Length > 0 && e.Map != map) continue;
                n++;
                kamuiRows.Add(i + 1);
                kamuiList.Items.Add(n + "    " + e.Name + "    " + e.X + ", " + e.Y + ", " + e.Z);
            }
            kamuiList.EndUpdate();
            if (kamuiCount != null && !kamuiCount.IsDisposed)
            {
                string current = KamuiCurrentMap();
                bool here = map.Length > 0 && current.Length > 0 && map == current;
                if (n == 0)
                    kamuiCount.Text = map.Length > 0 ? ("这张图还没记录坐标（" + map + "）") : "还没记录任何坐标";
                else
                    kamuiCount.Text = "共 " + n + " 个坐标" + (here ? " · 当前地图" : " · 别的图，传送会拦下");
            }
        }

        
        private int SelectedKamuiIndex(out string reason)
        {
            reason = "";
            if (kamuiList == null || kamuiList.SelectedIndex < 0) { reason = "先选一个坐标"; return 0; }
            int row = kamuiList.SelectedIndex;
            if (row >= kamuiRows.Count) { reason = "列表过期了，重新点一下地图"; return 0; }
            string map = kamuiMaps == null ? "" : (kamuiMaps.SelectedItem as string ?? "");
            string current = KamuiCurrentMap();
            if (map.Length > 0 && current.Length > 0 && map != current)
            {
                reason = "这个书签属于 " + map + "，当前在 " + current;
                return 0;
            }
            return kamuiRows[row];
        }

        private void KamuiRecord()
        {
            string name = kamuiName == null ? "" : kamuiName.Text.Trim();
            Send("lua local M=_G.MetroPanel; if M then M.kamuiRecord(" + LuaString(name) + ") end");
            if (kamuiName != null) kamuiName.Text = "";
            Task.Delay(320).ContinueWith(delegate
            {
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        kamuiCurrentMap = "";
                        RefreshKamui();
                        if (kamuiList.Items.Count > 0) kamuiList.SelectedIndex = kamuiList.Items.Count - 1;
                    }));
                }
                catch (InvalidOperationException) { }
            });
            Note(name.Length > 0 ? "已记录当前坐标：" + name : "已记录当前坐标");
        }

        private void KamuiTeleportSelected()
        {
            string reason;
            int abs = SelectedKamuiIndex(out reason);
            if (abs < 1) { Note(reason); return; }
            Send("lua local M=_G.MetroPanel; if M then M.kamuiGoTo(" + abs + ") end");
            Note("已传送：" + kamuiList.Items[kamuiList.SelectedIndex].ToString());
        }

        private void KamuiDeleteSelected()
        {
            if (kamuiList == null || kamuiList.SelectedIndex < 0) { Note("先选一个坐标"); return; }
            int row = kamuiList.SelectedIndex;
            if (row >= kamuiRows.Count) { Note("列表过期了，重新点一下地图"); return; }
            Send("kamui del " + kamuiRows[row]);
            Task.Delay(300).ContinueWith(delegate
            {
                try { BeginInvoke(new Action(RefreshKamui)); }
                catch (InvalidOperationException) { }
            });
            Note("已删除选中的坐标");
        }

        private void BuildNav()
        {
            string[] names = { "动作", "战斗", "模型", "音乐", "设置" };
            int tabWidth = 196;
            int tabStep = 204;
            for (int i = 0; i < names.Length; i++)
            {
                Pill tab = new Pill(names[i]);
                tab.Location = new Point(16 + i * tabStep, 696);
                tab.Size = new Size(tabWidth, 48);
                int index = i;
                tab.Click += delegate { GoPage(index); };
                Controls.Add(tab);
                pageTabs.Add(tab);
            }
            MouseWheel += WheelPage;
        }

        private void BuildFooter()
        {
            Button apply = Theme.Button("应用全部设置", 16, 776, 360, Theme.Accent);
            apply.Click += ApplySettings;
            Controls.Add(apply);
            Button spawn = Theme.Button("立即刷bot", 392, 776, 280, Theme.On);
            spawn.Click += delegate { Send("spawn"); };
            Controls.Add(spawn);
            Button reset = Theme.Button("关闭全部功能", 768, 776, 336, Theme.Danger);
            reset.Click += ResetAll;
            Controls.Add(reset);

            output.Location = new Point(12, 10);
            output.Size = new Size(1064, 78);
            output.Multiline = true;
            output.ReadOnly = true;
            output.ScrollBars = ScrollBars.Vertical;
            output.BackColor = Theme.Surface;
            output.ForeColor = Color.FromArgb(108, 66, 80);
            output.BorderStyle = BorderStyle.None;
            output.Font = new Font("Consolas", 8.5F);
            output.Region = Liquid.RoundRegion(1064, 78, 10);
            GlassPanel logCard = new GlassPanel();
            logCard.Location = new Point(16, 824);
            logCard.Size = new Size(1088, 98);
            logCard.Radius = 20;
            Controls.Add(logCard);
            glass.Add(logCard);
            logCard.Controls.Add(output);
            toast = Theme.Label("官方下载github搜《永恒》", 18, 924, 1070, 8F, true);
            Controls.Add(toast);
        }

        private void WheelPage(object sender, MouseEventArgs e)
        {
            if (e.Delta == 0) return;
            GoPage(pageIndex + (e.Delta > 0 ? -1 : 1));
        }

        private void GoPage(int target)
        {
            if (target < 0) target = 0;
            if (target > PageCount - 1) target = PageCount - 1;
            
            if (target == pageIndex && (int)Math.Round(pagePos) == pageIndex && !sliding) return;
            pageIndex = target;
            MarkTabs();
            if (target == 2) RefreshKamui();
            
            if (target == 2 && allMeshes.Count == 0)
            {
                Task.Delay(300).ContinueWith(delegate
                {
                    try { BeginInvoke(new Action(RefreshModelList)); }
                    catch (InvalidOperationException) { }
                });
            }
            if (anim.Checked && Visible)
            {
                StartCardSlide();
            }
            else
            {
                pagePos = target;
                ApplyPagePos();
                RebakeVisibleCards();
                Invalidate(true);
                Update();
            }
        }

        private void ThemeSwitch(int index, bool announce)
        {
            Theme.ApplyPalette(index);
            RecolorTree(this);
            
            
            RefreshToggles(this);
            
            for (int i = 0; i < themeSwatches.Count && i < Theme.Palettes.Length; i++)
            {
                Button swatch = themeSwatches[i];
                if (swatch == null || swatch.IsDisposed) continue;
                swatch.BackColor = Theme.Palettes[i].On;
                swatch.ForeColor = Color.White;
                swatch.FlatAppearance.MouseOverBackColor = Theme.Lighten(Theme.Palettes[i].On, 10);
                swatch.FlatAppearance.MouseDownBackColor = Theme.Darken(Theme.Palettes[i].On, 10);
            }
            MarkTabs();
            ApplyPagePos();
            RebuildArt();
            Invalidate(true);
            if (announce)
            {
                Note("配色已切换：" + Theme.Palettes[Theme.Current].Name);
                try { SaveConfig(); } catch (Exception) { }
            }
        }

        
        private static void RecolorTree(Control root)
        {
            foreach (Control child in root.Controls)
            {
                if (child.BackColor != Color.Transparent) child.BackColor = Theme.Remap(child.BackColor);
                child.ForeColor = Theme.Remap(child.ForeColor);
                RoundField field = child as RoundField;
                if (field != null) field.Fill = Theme.Remap(field.Fill);
                Button button = child as Button;
                if (button != null)
                {
                    button.FlatAppearance.MouseOverBackColor = Theme.Lighten(button.BackColor, 10);
                    button.FlatAppearance.MouseDownBackColor = Theme.Darken(button.BackColor, 10);
                }
                if (child.HasChildren) RecolorTree(child);
            }
        }

        private void RefreshToggles(Control root)
        {
            foreach (Control child in root.Controls)
            {
                CheckBox box = child as CheckBox;
                if (box != null && box is RoundCheck) UpdateToggle(box);
                if (child.Controls.Count > 0) RefreshToggles(child);
            }
        }

        private void MarkTabs()
        {
            if (navFrom.Count != pageTabs.Count)
            {
                navFrom.Clear();
                for (int i = 0; i < pageTabs.Count; i++) navFrom.Add(0f);
            }
            for (int i = 0; i < pageTabs.Count; i++)
            {
                bool active = i == pageIndex;
                Pill pill = pageTabs[i] as Pill;
                if (pill != null)
                {
                    navFrom[i] = pill.Anim;
                    pill.Active = active;
                    continue;
                }
                Color baseColor = active ? Theme.On : Theme.CardLight;
                pageTabs[i].BackColor = baseColor;
                pageTabs[i].ForeColor = active ? Color.White : Theme.Text;
                
                pageTabs[i].FlatAppearance.MouseOverBackColor = Theme.Lighten(baseColor, 10);
                pageTabs[i].FlatAppearance.MouseDownBackColor = Theme.Darken(baseColor, 10);
            }
            navClock.Restart();
            navTimer.Start();
        }

        
        
        private void NavTick(object sender, EventArgs e)
        {
            double k = navClock.Elapsed.TotalMilliseconds / NavMs;
            double eased = k >= 1.0 ? 1.0 : 1.0 - Math.Pow(1.0 - k, 3.0);
            for (int i = 0; i < pageTabs.Count; i++)
            {
                Pill pill = pageTabs[i] as Pill;
                if (pill == null || pill.IsDisposed) continue;
                float target = pill.Active ? 1f : 0f;
                float from = i < navFrom.Count ? navFrom[i] : 0f;
                pill.Anim = (float)(from + (target - from) * eased);
                pill.Invalidate();
            }
            if (k >= 1.0) navTimer.Stop();
        }

        private void SlideTick(object sender, EventArgs e)
        {
            double k = slideClock.Elapsed.TotalMilliseconds / slideMs;
            if (k >= 1.0)
            {
                slideTimer.Stop();
                FinishCardSlide();
                return;
            }
            
            slideK = (float)(1.0 - Math.Pow(1.0 - k, 4.0));
            slideFrames++;
            
            
            if (!slideStrip.IsEmpty) { Invalidate(slideStrip); Update(); }
        }

        
        
        
        
        private Bitmap slideA, slideB;
        private Rectangle slideStrip;
        private bool sliding;
        private float slideK;
        private int slideDir = 1;
        private double slideMs = SlideMs;   
        private double slidePaintMs;
        private int slidePaintCount;
        private int slideMidMs;

        private void StartCardSlide()
        {
            if (sliding) return;
            Rectangle strip = CardStrip();
            if (strip.Width <= 0 || strip.Height <= 0)
            {
                pagePos = pageIndex;
                ApplyPagePos();
                Invalidate(true);
                Update();
                return;
            }
            slideStrip = strip;
            
            
            slideDir = pageIndex >= (int)Math.Round(pagePos) ? 1 : -1;
            int span = Math.Abs(pageIndex - (int)Math.Round(pagePos));
            if (span < 1) span = 1;
            slideMs = Math.Min(440.0, 215.0 + 65.0 * span);
            if (slideA != null) { slideA.Dispose(); slideA = null; }
            if (slideB != null) { slideB.Dispose(); slideB = null; }
            slideA = CaptureRect(strip);

            
            pagePos = pageIndex;
            ApplyPagePos();
            RebakeVisibleCards();
            Invalidate(true);
            Update();
            slideB = CaptureRect(strip);
            if (slideB == null || slideA == null)
            {
                Invalidate(true);
                return;
            }

            SetCardsVisible(false);
            sliding = true;
            slideK = 0f;
            slideFrames = 0;
            slidePaintMs = 0; slidePaintCount = 0; slideMidMs = 0;
            Invalidate(strip);
            Update();
            slideFrom = 0f;
            slideClock.Restart();
            slideTimer.Start();
        }

        private void FinishCardSlide()
        {
            sliding = false;
            slideK = 1f;
            slideMidMs = (int)slideClock.Elapsed.TotalMilliseconds;
            pagePos = pageIndex;
            ApplyPagePos();
            SetCardsVisible(true);
            RebakeVisibleCards();
            Invalidate(true);
            Update();
            if (slideA != null) { slideA.Dispose(); slideA = null; }
            if (slideB != null) { slideB.Dispose(); slideB = null; }
            LogSlide();
        }

        private void SetCardsVisible(bool visible)
        {
            for (int i = 0; i < cards.Count; i++)
            {
                GlassPanel panel = cards[i].Panel;
                if (panel == null || panel.IsDisposed) continue;
                panel.Visible = visible;
            }
        }

        
        private Rectangle CardStrip()
        {
            int top = int.MaxValue, bottom = -1;
            for (int i = 0; i < cards.Count; i++)
            {
                GlassPanel panel = cards[i].Panel;
                if (panel == null || panel.IsDisposed) continue;
                if (panel.Top < top) top = panel.Top;
                if (panel.Bottom > bottom) bottom = panel.Bottom;
            }
            if (bottom <= top) return Rectangle.Empty;
            top = Math.Max(0, top - 12);
            bottom = Math.Min(ClientSize.Height, bottom + 12);
            return new Rectangle(0, top, ClientSize.Width, bottom - top);
        }

        private Bitmap CaptureRect(Rectangle rect)
        {
            try
            {
                Bitmap shot = new Bitmap(rect.Width, rect.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(shot))
                    g.CopyFromScreen(PointToScreen(new Point(rect.X, rect.Y)), Point.Empty, rect.Size);
                return shot;
            }
            catch (Exception) { return null; }
        }

        
        private void PaintCardSlide(Graphics g)
        {
            if (!sliding || slideA == null || slideB == null || slideStrip.IsEmpty) return;
            int w = slideStrip.Width;
            int h = slideStrip.Height;
            int offset = (int)Math.Round(slideK * w);
            if (offset < 0) offset = 0;
            if (offset > w) offset = w;
            int rest = w - offset;
            Region old = g.Clip;
            g.SetClip(slideStrip);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
            if (slideDir >= 0)
            {
                
                if (rest > 0)
                    g.DrawImage(slideA, new Rectangle(slideStrip.X, slideStrip.Y, rest, h),
                        new Rectangle(offset, 0, rest, h), GraphicsUnit.Pixel);
                if (offset > 0)
                    g.DrawImage(slideB, new Rectangle(slideStrip.X + rest, slideStrip.Y, offset, h),
                        new Rectangle(0, 0, offset, h), GraphicsUnit.Pixel);
            }
            else
            {
                
                if (offset > 0)
                    g.DrawImage(slideB, new Rectangle(slideStrip.X, slideStrip.Y, offset, h),
                        new Rectangle(rest, 0, offset, h), GraphicsUnit.Pixel);
                if (rest > 0)
                    g.DrawImage(slideA, new Rectangle(slideStrip.X + offset, slideStrip.Y, rest, h),
                        new Rectangle(0, 0, rest, h), GraphicsUnit.Pixel);
            }
            
            int seam = slideDir >= 0 ? rest : offset;
            if (seam > 6 && seam < w - 6) DrawSeam(g, slideStrip.X + seam, slideStrip.Y, h);
            g.Clip = old;
        }

        private static void DrawSeam(Graphics g, int x, int y, int h)
        {
            const int band = 22;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                new Rectangle(x - band, y, band * 2, 1),
                Color.FromArgb(38, 24, 8, 18), Color.FromArgb(0, 24, 8, 18),
                LinearGradientMode.Horizontal))
            {
                ColorBlend blend = new ColorBlend(3);
                blend.Colors = new Color[] { Color.FromArgb(0, 24, 8, 18), Color.FromArgb(38, 24, 8, 18), Color.FromArgb(0, 24, 8, 18) };
                blend.Positions = new float[] { 0f, 0.5f, 1f };
                brush.InterpolationColors = blend;
                g.FillRectangle(brush, x - band, y, band * 2, h);
            }
        }

        
        private void LogSlide()
        {
            try
            {
                double ms = Math.Max(1.0, slideClock.Elapsed.TotalMilliseconds);
                string line = string.Format(CultureInfo.InvariantCulture,
                    "[{0:yyyy-MM-dd HH:mm:ss}] panel slide frames={1} ms={2:0} fps={3:0.0} paint={4:0.0}ms mid={5:0}ms\r\n",
                    DateTime.Now, slideFrames, ms, slideFrames * 1000.0 / Math.Max(1.0, slideMidMs),
                    slidePaintCount > 0 ? slidePaintMs / slidePaintCount : 0.0, slideMidMs);
                File.AppendAllText(Path.Combine(Application.StartupPath, "island_boot.log"), line, Encoding.UTF8);
            }
            catch (Exception) { }
        }

        private void ApplyPagePos()
        {
            for (int i = 0; i < cards.Count; i++)
            {
                CardRef card = cards[i];
                if (card.Panel == null || card.Panel.IsDisposed) continue;
                card.Panel.Left = card.BaseX + (int)Math.Round((card.Page - pagePos) * PageWidth);
            }
        }

        
        
        private void RebakeVisibleCards()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            for (int i = 0; i < cards.Count; i++)
            {
                CardRef card = cards[i];
                GlassPanel panel = card.Panel;
                if (panel == null || panel.IsDisposed) continue;
                if (panel.Left >= ClientSize.Width || panel.Left + panel.Width <= 0) continue;
                ApplyGlass(panel);
            }
        }

        private static Bitmap LoadBackground(string prefer)
        {
            if (!string.IsNullOrEmpty(prefer))
            {
                Bitmap custom = TryLoadImage(Path.Combine(Root, prefer));
                if (custom != null) return custom;
            }
            foreach (string name in new[] { "background.jpg", "background.jpeg", "background.png" })
            {
                Bitmap fallback = TryLoadImage(Path.Combine(Root, name));
                if (fallback != null) return fallback;
            }
            return null;
        }

        private static Bitmap TryLoadImage(string path)
        {
            if (!File.Exists(path)) return null;
            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read))
                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
            catch (ArgumentException) { }
            catch (IOException) { }
            catch (OutOfMemoryException) { }
            return null;
        }

        private void MarkParticle(float x, float y, float prevX, float prevY, float size)
        {
            int left = (int)Math.Floor(Math.Min(x, prevX) - size);
            int top = (int)Math.Floor(Math.Min(y, prevY) - size);
            int right = (int)Math.Ceiling(Math.Max(x, prevX) + size);
            int bottom = (int)Math.Ceiling(Math.Max(y, prevY) + size);
            Rectangle dirtyRect = new Rectangle(left, top, right - left, bottom - top);
            bool covered = false;
            for (int j = 0; j < glass.Count; j++)
            {
                GlassPanel panel = glass[j];
                if (panel == null || panel.IsDisposed) continue;
                Rectangle bounds = new Rectangle(panel.Left, panel.Top, panel.Width, panel.Height);
                if (bounds.Contains(dirtyRect)) covered = true;
                Rectangle hit = Rectangle.Intersect(bounds, dirtyRect);
                if (hit.Width <= 0 || hit.Height <= 0) continue;
                hit.Offset(-panel.Left, -panel.Top);
                panel.Invalidate(hit);
            }
            if (!covered) Invalidate(dirtyRect);
        }

        
        private bool ForegroundIsOurs()
        {
            try
            {
                IntPtr fg = GetForegroundWindow();
                if (fg == IntPtr.Zero) return false;
                uint pid;
                GetWindowThreadProcessId(fg, out pid);
                if (pid == 0) return false;
                if (pid == (uint)Process.GetCurrentProcess().Id) return true;
                using (Process p = Process.GetProcessById((int)pid))
                    return p.ProcessName.IndexOf("MetroScenes", StringComparison.OrdinalIgnoreCase) >= 0;
            }
            catch (Exception) { return false; }
        }

        
        
        private void HotkeyTick(object sender, EventArgs e)
        {
            bool nHeld = (GetAsyncKeyState(0x4E) & 0x8000) != 0;   
            bool lHeld = (GetAsyncKeyState(0x4C) & 0x8000) != 0;   
            bool nEdge = nHeld && !nDown;
            bool lEdge = lHeld && !lDown;
            nDown = nHeld;
            lDown = lHeld;
            if (closeReady || closeAnimating) return;
            if (!nEdge && !lEdge) return;
            if (!ForegroundIsOurs()) return;
            if (nEdge)
            {
                if (Visible && !parked)
                {
                    BootLog("Hotkey N -> park");
                    Note("N 键：收起面板（进程不退，按 L 直接回来）");
                    ParkPanel();
                }
            }
            else if (lEdge)
            {
                if (parked || !Visible)
                {
                    BootLog("Hotkey L -> resume");
                    ResumePanel();
                }
            }
        }

        private void UiFocusTick(object sender, EventArgs e)
        {
            
            
            try
            {
                if (File.Exists(uiHideFile))
                {
                    DateTime hideStamp = File.GetLastWriteTimeUtc(uiHideFile);
                    if (uiHideSeen == DateTime.MinValue) uiHideSeen = hideStamp;
                    else if (hideStamp > uiHideSeen)
                    {
                        uiHideSeen = hideStamp;
                        if (Visible && !closeAnimating && !closeReady)
                        {
                            BootLog("UiFocusTick Park by N");
                            Note("N 键：收起面板（进程不退，按 L 直接回来）");
                            ParkPanel();
                            return;
                        }
                    }
                }
                if (!File.Exists(uiFlagFile)) return;
                DateTime stamp = File.GetLastWriteTimeUtc(uiFlagFile);
                if (uiFlagSeen == DateTime.MinValue) { uiFlagSeen = stamp; return; }
                if (stamp <= uiFlagSeen) return;
                uiFlagSeen = stamp;
                if (closeAnimating || closeReady) return;
                if (parked || !Visible)
                {
                    BootLog("UiFocusTick Resume by L");
                    ResumePanel();
                    return;
                }
                if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
                BootLog("UiFocusTick Show");
                Show();
                Activate();
                TopMost = false;
                TopMost = true;
                BringToFront();
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private void PetalTick(object sender, EventArgs e)
        {
            
            
            if (sliding) return;
            Sakura.Step(ClientSize.Width, ClientSize.Height);
            Snow.Step(ClientSize.Width, ClientSize.Height);
            for (int i = 0; i < Sakura.Petals.Count; i++)
            {
                Petal petal = Sakura.Petals[i];
                MarkParticle(petal.X, petal.Y, petal.PrevX, petal.PrevY, petal.Size);
            }
            for (int i = 0; i < Snow.Flakes.Count; i++)
            {
                Flake flake = Snow.Flakes[i];
                MarkParticle(flake.X, flake.Y, flake.PrevX, flake.PrevY, flake.Size + 2.5f);
            }
        }

        private void RebuildArt()
        {
            if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;
            Bitmap previous = backdrop;
            backdrop = RenderBackdrop(ClientSize.Width, ClientSize.Height);
            if (previous != null) previous.Dispose();
            if (Sakura.Petals.Count == 0) Sakura.Reset(ClientSize.Width, ClientSize.Height);
            if (Snow.Flakes.Count == 0) Snow.Reset(ClientSize.Width, ClientSize.Height);
            Slice.Wallpaper = backdrop;
            Liquid.Build(backdrop, ClientSize.Width, ClientSize.Height);
            for (int i = 0; i < glass.Count; i++) ApplyGlass(glass[i]);
            for (int i = 0; i < pageTabs.Count; i++) if (pageTabs[i] != null && !pageTabs[i].IsDisposed) pageTabs[i].Invalidate();
            
            foreach (Control child in Controls)
            {
                Label label = child as Label;
                if (label == null || label.BackColor != Color.Transparent) continue;
                Bitmap patch = Slice.Crop(backdrop, label.Bounds);
                if (patch == null) continue;
                Image oldPatch = label.BackgroundImage;
                label.BackColor = Theme.Window;
                label.BackgroundImage = patch;
                label.BackgroundImageLayout = ImageLayout.None;
                if (oldPatch != null) oldPatch.Dispose();
            }
            Slice.RebindAll(this);
            
            
            RebakeLabelPatches(this);
            RecolorInputs(this);
            Invalidate(true);
        }

        
        private void RecolorInputs(Control root)
        {
            foreach (Control child in root.Controls)
            {
                RoundField field = child as RoundField;
                if (field != null)
                {
                    field.Fill = Theme.Field;
                    field.BackColor = Theme.Field;
                }
                NumericUpDown number = child as NumericUpDown;
                if (number != null)
                {
                    number.BackColor = Theme.Field;
                    number.ForeColor = Theme.Text;
                }
                ComboBox combo = child as ComboBox;
                if (combo != null)
                {
                    combo.BackColor = Theme.Field;
                    combo.ForeColor = Theme.Text;
                }
                PictureBox picture = child as PictureBox;
                if (picture != null) picture.BackColor = Theme.Field;
                TextBox text = child as TextBox;
                if (text != null)
                {
                    text.BackColor = text.Multiline ? Theme.Surface : Theme.Field;
                    text.ForeColor = Theme.Text;
                }
                ListBox list = child as ListBox;
                if (list != null)
                {
                    list.BackColor = Theme.Surface;
                    list.ForeColor = Theme.Text;
                }
                if (child.Controls.Count > 0) RecolorInputs(child);
            }
        }

        
        
        
        private static void DressLabel(Label label, Bitmap glass, Point origin)
        {
            Image old = label.BackgroundImage;
            label.BackgroundImage = null;
            label.BackgroundImageLayout = ImageLayout.None;
            if (glass != null && label.Width > 0 && label.Height > 0)
            {
                Point at = Slice.Abs(label);
                Rectangle rect = new Rectangle(at.X - origin.X, at.Y - origin.Y, label.Width, label.Height);
                if (rect.X >= 0 && rect.Y >= 0 && rect.Right <= glass.Width && rect.Bottom <= glass.Height)
                {
                    Bitmap patch = Slice.Crop(glass, rect);
                    if (patch != null)
                    {
                        label.BackColor = Theme.Card;
                        label.BackgroundImage = patch;
                        if (old != null && !ReferenceEquals(old, patch)) old.Dispose();
                        return;
                    }
                }
            }
            label.BackColor = Color.Transparent;
            if (old != null) old.Dispose();
        }

        private void RebakeLabelPatches(Control root)
        {
            foreach (Control child in root.Controls)
            {
                Label label = child as Label;
                if (label != null && label.Width > 0 && label.Height > 0)
                {
                    
                    bool dressed = false;
                    Control host = label.Parent;
                    while (host != null)
                    {
                        GlassPanel gp = host as GlassPanel;
                        if (gp != null)
                        {
                            Bitmap glass = gp.BackgroundImage as Bitmap;
                            if (glass != null) { DressLabel(label, glass, Slice.Abs(gp)); dressed = true; }
                            break;
                        }
                        host = host.Parent;
                    }
                    if (!dressed && backdrop != null)
                    {
                        Point at = Slice.Abs(label);
                        Rectangle rect = new Rectangle(at.X, at.Y, label.Width, label.Height);
                        Bitmap patch = Slice.Crop(backdrop, rect);
                        Image old = label.BackgroundImage;
                        label.BackgroundImage = null;
                        if (patch != null)
                        {
                            label.BackColor = Theme.Window;
                            label.BackgroundImage = patch;
                            label.BackgroundImageLayout = ImageLayout.None;
                        }
                        else
                        {
                            label.BackColor = Color.Transparent;
                        }
                        if (old != null && !ReferenceEquals(old, patch)) old.Dispose();
                    }
                }
                if (child.Controls.Count > 0) RebakeLabelPatches(child);
            }
        }

        private Bitmap RenderBackdrop(int width, int height)
        {
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Theme.Window);
                if (source == null) return bitmap;
                float scale = Math.Max((float)width / source.Width, (float)height / source.Height);
                int drawWidth = (int)Math.Ceiling(source.Width * scale);
                int drawHeight = (int)Math.Ceiling(source.Height * scale);
                ColorMatrix matrix = new ColorMatrix { Matrix33 = 0.8f };
                using (ImageAttributes attributes = new ImageAttributes())
                {
                    attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.DrawImage(source,
                        new Rectangle((width - drawWidth) / 2, (height - drawHeight) / 2, drawWidth, drawHeight),
                        0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
                }
                using (LinearGradientBrush wash = new LinearGradientBrush(
                    new Rectangle(0, 0, Math.Max(width, 1), Math.Max(height, 1)),
                    Color.FromArgb(34, 255, 250, 252),
                    Color.FromArgb(48, 255, 226, 238), 25F))
                {
                    g.FillRectangle(wash, 0, 0, width, height);
                }
            }
            return bitmap;
        }

        private void ApplyGlass(GlassPanel panel)
        {
            if (panel == null || panel.IsDisposed || backdrop == null) return;
            if (panel.Width <= 0 || panel.Height <= 0) return;
            Bitmap buffer = new Bitmap(panel.Width, panel.Height, PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(buffer))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                Rectangle rect = new Rectangle(0, 0, panel.Width, panel.Height);
                int radius = Math.Max(6, Math.Min(panel.Radius, Math.Min(panel.Width, panel.Height) / 2));
                using (GraphicsPath path = Liquid.Round(rect, radius))
                {
                    
                    using (SolidBrush baseBrush = new SolidBrush(Color.FromArgb(238, Theme.Card)))
                        g.FillPath(baseBrush, path);

                    GraphicsState state = g.Save();
                    g.SetClip(path);
                    
                    Liquid.DrawFrost(g, panel.Left, panel.Top, panel.Width, panel.Height, 1.0f);
                    
                    using (SolidBrush wash = new SolidBrush(Color.FromArgb(150, Theme.Card)))
                        g.FillRectangle(wash, rect);
                    
                    using (LinearGradientBrush gloss = new LinearGradientBrush(rect,
                        Color.FromArgb(104, 255, 255, 255),
                        Color.FromArgb(10, 255, 236, 244), 90F))
                        g.FillRectangle(gloss, rect);
                    g.Restore(state);

                    
                    using (Pen edge = new Pen(Color.FromArgb(190, 255, 255, 255), 1.6f))
                        g.DrawPath(edge, path);
                    using (GraphicsPath inner = Liquid.Round(
                        new Rectangle(1, 1, panel.Width - 2, panel.Height - 2), radius - 1))
                    using (Pen line = new Pen(Color.FromArgb(58, 246, 178, 198), 1F))
                        g.DrawPath(line, inner);
                }
            }
            Image old = panel.BackgroundImage;
            panel.BackgroundImage = null;
            if (old != null) old.Dispose();
            panel.BackgroundImage = buffer;
            panel.BackgroundImageLayout = ImageLayout.None;
            if (panel.Region != null)
            {
                Region oldRegion = panel.Region;
                panel.Region = null;
                oldRegion.Dispose();
            }
            panel.Invalidate();
            
            
            foreach (Control child in panel.Controls)
            {
                Label label = child as Label;
                if (label == null) continue;
                DressLabel(label, buffer, Slice.Abs(panel));
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (backdrop != null && backdrop.Width > 0 && backdrop.Height > 0)
            {
                e.Graphics.DrawImageUnscaled(backdrop, 0, 0);
                Slice.Wallpaper = backdrop;
                return;
            }
            base.OnPaintBackground(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (sliding)
            {
                long t0 = Stopwatch.GetTimestamp();
                PaintCardSlide(e.Graphics);
                slidePaintMs += (Stopwatch.GetTimestamp() - t0) * 1000.0 / Stopwatch.Frequency;
                slidePaintCount++;
            }
            else PaintCardSlide(e.Graphics);
            Sakura.Draw(e.Graphics, 0f, 0f, ClientSize.Width, ClientSize.Height);
            Snow.Draw(e.Graphics, 0f, 0f, ClientSize.Width, ClientSize.Height);
            DrawFrame(e.Graphics);
        }

        
        
        private void DrawFrame(Graphics g)
        {
            if (ClientSize.Width < 40 || ClientSize.Height < 40) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            Rectangle rect = new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            using (GraphicsPath path = Liquid.Round(rect, 20))
            {
                using (Pen soft = new Pen(Color.FromArgb(120, 255, 255, 255), 3f))
                    g.DrawPath(soft, path);
                using (Pen line = new Pen(Color.FromArgb(26, 210, 140, 170), 1f))
                {
                    Rectangle inner = new Rectangle(1, 1, ClientSize.Width - 3, ClientSize.Height - 3);
                    using (GraphicsPath inside = Liquid.Round(inner, 19))
                        g.DrawPath(line, inside);
                }
            }
        }

        
        
        

        private void ApplySettings(object sender, EventArgs e)
        {
            dirty = false;
            string command = string.Format(CultureInfo.InvariantCulture,
                "lua local M=_G.MetroPanel; if M then M.config.FLY_SPEED={0}; M.config.MOVE_SPEED_MULT={1}; M.config.BOT_INTERVAL={2}; M.config.FIRE_RATE_MULT={3}; M.config.ESP_MAX_DISTANCE={4}*100; M.config.AIM_RANGE={5}*100; M.config.AIM_FOV_DEG={6}; M.config.AIM_SMOOTH={7}; M.config.AIM_PART='{8}'; M.config.JUMP_MAX_COUNT={9}; M.config.ROTATE_SPEED={19}; M.config.ESP_BOX={24}; M.config.ESP_HP={25}; M.config.ESP_DIST={26}; M.config.ESP_WARN={27}; M.state.botsOn={10}; M.state.radBotsOn={11}; if M.state.on~={12} then M.toggleFly({12}) end; if M.state.speedOn~={13} then M.toggleGroundSpeed({13}) end; if M.state.fireRateOn~={14} then M.toggleFireRate({14}) end; if M.state.noRecoilOn~={15} then M.toggleNoRecoil({15}) end; if M.state.multiJumpOn~={16} then M.toggleMultiJump({16}) end; if M.state.espOn~={17} then M.toggleEsp({17}) end; if M.state.aimOn~={18} then M.toggleAim({18}) end; if M.state.autoRotateOn~={20} then M.toggleAutoRotate({20}) end; if M.state.peekOn~={21} then M.togglePeek({21}) end; if M.state.flyPeekOnly~={22} then M.toggleFlyPeekOnly({22}) end; if M.state.danceMoveOn~={23} then M.toggleDanceMove({23}) end; if M.state.ammoOn~={28} then M.toggleInfiniteAmmo({28}) end; if M.state.cooldownOn~={29} then M.toggleNoCooldown({29}) end; if M.state.gunSoulOn~={30} then M.toggleGunSoul({30}) end; print('[MetroPanel] UI settings applied\\n') end",
                N(flySpeed), N(moveMultiplier), N(botInterval), N(fireMultiplier), N(espRange),
                N(aimRange), N(aimFov), N(aimSmooth), AimPartCode(), N(jumpCount),
                B(bots.Checked), B(radBots.Checked), B(fly.Checked), B(speed.Checked), B(fireRate.Checked),
                B(noRecoil.Checked), B(multiJump.Checked), B(esp.Checked), B(aimbot.Checked),
                N(rotateSpeed), B(autoRotate.Checked), B(peek.Checked), B(peekFly.Checked), B(danceMove.Checked),
                espBox.Checked ? "1" : "0", espHealth.Checked ? "1" : "0", espDist.Checked ? "1" : "0", aimWarn.Checked ? "1" : "0",
                B(infiniteAmmo.Checked), B(noCooldown.Checked), B(gunSoul.Checked), B(godMode.Checked));
            SetOverlay(esp.Checked);
            Send(command);
        }

        private void ResetAll(object sender, EventArgs e)
        {
            fly.Checked = speed.Checked = bots.Checked = radBots.Checked = false;
            noRecoil.Checked = multiJump.Checked = aimbot.Checked = esp.Checked = fireRate.Checked = false;
            autoRotate.Checked = peek.Checked = peekFly.Checked = false;
            danceMove.Checked = false;
            infiniteAmmo.Checked = noCooldown.Checked = gunSoul.Checked = godMode.Checked = false;
            dirty = false;
            SetOverlay(false);
            Send("lua local M=_G.MetroPanel; if M then M.toggleFly(false); M.setFlyVertical(0); M.toggleGroundSpeed(false); M.state.botsOn=false; M.state.radBotsOn=false; M.toggleFireRate(false); M.toggleNoRecoil(false); M.toggleMultiJump(false); M.toggleAim(false); M.toggleEsp(false); M.toggleAutoRotate(false); M.togglePeek(false); M.toggleFlyPeekOnly(false); M.toggleDanceMove(false); M.toggleInfiniteAmmo(false); M.toggleNoCooldown(false); M.toggleGunSoul(false); M.toggleGod(false); M.toggleKamui(false) end");
            MarkFlyButtons(0);
        }

        private void SetOverlay(bool enabled)
        {
            if (overlay != null && overlay.HasExited) { overlay.Dispose(); overlay = null; }
            if (enabled && overlay == null)
            {
                ProcessStartInfo info = new ProcessStartInfo(Application.ExecutablePath, "--overlay")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = Path.GetDirectoryName(Application.ExecutablePath)
                };
                overlay = Process.Start(info);
            }
            else if (!enabled)
            {
                StopOverlay();
            }
        }

        
        
        private void SetDesktopSnow(bool enabled)
        {
            if (snowProc != null && snowProc.HasExited)
            {
                snowProc.Dispose();
                snowProc = null;
            }
            if (enabled && snowProc == null)
            {
                ProcessStartInfo info = new ProcessStartInfo(
                    Application.ExecutablePath,
                    "--snow " + Process.GetCurrentProcess().Id.ToString(CultureInfo.InvariantCulture))
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WorkingDirectory = Path.GetDirectoryName(Application.ExecutablePath)
                };
                try { snowProc = Process.Start(info); }
                catch (Exception) { snowProc = null; }
            }
            else if (!enabled)
            {
                StopDesktopSnow();
            }
        }

        private void StopDesktopSnow()
        {
            Process old = snowProc;
            snowProc = null;
            if (old == null) return;
            try
            {
                if (!old.HasExited)
                {
                    old.CloseMainWindow();
                    if (!old.WaitForExit(400)) old.Kill();
                }
            }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
            old.Dispose();
        }

        private void StopOverlay()
        {
            Process old = overlay;
            overlay = null;
            if (old == null) return;
            try
            {
                if (!old.HasExited)
                {
                    old.CloseMainWindow();
                    if (!old.WaitForExit(300)) old.Kill();
                }
            }
            catch (InvalidOperationException) { }
            catch (System.ComponentModel.Win32Exception) { }
            old.Dispose();
        }

        private static void Send(string command)
        {
            for (int attempt = 0; attempt < 12; attempt++)
            {
                try
                {
                    using (FileStream stream = new FileStream(CommandFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                    using (StreamWriter writer = new StreamWriter(stream, new UTF8Encoding(false))) writer.Write(command);
                    return;
                }
                catch (IOException) { Thread.Sleep(60); }
                catch (UnauthorizedAccessException) { Thread.Sleep(60); }
            }
        }

        private async void StatusTick(object sender, EventArgs e)
        {
            statusTimer.Stop();
            try
            {
                bool ready = File.Exists(CommandFile);
                connection.Text = ready ? "●  已连接" : "●  等待加载";
                connection.ForeColor = ready ? Color.FromArgb(216, 72, 122) : Color.FromArgb(214, 128, 84);
                Send("status");
                await Task.Delay(450);
                RefreshOutput();
            }
            finally { statusTimer.Start(); }
        }

        private void RefreshOutput()
        {
            try
            {
                string text;
                using (FileStream stream = new FileStream(LogFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    int count = (int)Math.Min(65536, stream.Length);
                    stream.Seek(-count, SeekOrigin.End);
                    byte[] bytes = new byte[count];
                    int read = stream.Read(bytes, 0, count);
                    text = Encoding.UTF8.GetString(bytes, 0, read);
                }
                string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                    .Where(line => line.Contains("[MetroPanel]")).ToArray();
                output.Lines = lines.Skip(Math.Max(0, lines.Length - 6)).ToArray();
                string status = lines.LastOrDefault(line => line.Contains("status fly="));
                if ((!loadedState || (!dirty && DateTime.Now > syncHold)) && status != null)
                {
                    loadedState = true;
                    syncing = true;
                    fly.Checked = ReadBool(status, "fly");
                    speed.Checked = ReadBool(status, "speed");
                    bots.Checked = ReadBool(status, "bots");
                    radBots.Checked = ReadBool(status, "rad");
                    fireRate.Checked = ReadBool(status, "fire");
                    noRecoil.Checked = ReadBool(status, "norecoil");
                    multiJump.Checked = ReadBool(status, "jump");
                    aimbot.Checked = ReadBool(status, "aim");
                    esp.Checked = ReadBool(status, "esp");
                    autoRotate.Checked = ReadBool(status, "rot");
                    peek.Checked = ReadBool(status, "peek");
                    peekFly.Checked = ReadBool(status, "fpeek");
                    danceMove.Checked = ReadBool(status, "dmove");
                    infiniteAmmo.Checked = ReadBool(status, "ammo");
                    noCooldown.Checked = ReadBool(status, "cd");
                    godMode.Checked = ReadBool(status, "god");
                    gunSoul.Checked = ReadBool(status, "gs");
                    kamui.Checked = ReadBool(status, "kam");
                    var cmap = System.Text.RegularExpressions.Regex.Match(status, @"map=(\S+)").Groups[1].Value;
                    if (cmap.Length > 0 && cmap != "-") kamuiCurrentMap = cmap;
                    decimal rs = ReadDecimal(status, @"rspeed=([0-9.]+)");
                    if (rs > 0) rotateSpeed.Value = Clamp(rotateSpeed, rs);
                    decimal move = ReadDecimal(status, @"speed=(?:true|false) x([0-9.]+)");
                    if (move > 0) moveMultiplier.Value = Clamp(moveMultiplier, move);
                    decimal fire = ReadDecimal(status, @"fire=(?:true|false) x([0-9.]+)");
                    if (fire > 0) fireMultiplier.Value = Clamp(fireMultiplier, fire);
                    decimal jumps = ReadDecimal(status, @"jump=(?:true|false) jcount=([0-9.]+)");
                    if (jumps > 0) jumpCount.Value = Clamp(jumpCount, jumps);
                    decimal ar = ReadDecimal(status, @"arange=([0-9.]+)");
                    decimal af = ReadDecimal(status, @"afov=([0-9.]+)");
                    decimal asm = ReadDecimal(status, @"asmooth=([0-9.]+)");
                    if (ar > 0) aimRange.Value = Clamp(aimRange, ar);
                    if (af > 0) aimFov.Value = Clamp(aimFov, af);
                    if (asm > 0) aimSmooth.Value = Clamp(aimSmooth, asm);
                    var part = System.Text.RegularExpressions.Regex.Match(status, @"apart=(HEAD|CHEST|PELVIS)").Groups[1].Value;
                    if (part.Length > 0) aimPart.SelectedIndex = part == "CHEST" ? 1 : part == "PELVIS" ? 2 : 0;
                    var model = System.Text.RegularExpressions.Regex.Match(status, @"mname=(.+)$").Groups[1].Value.Trim();
                    int assetAt = model.IndexOf("/Game/", StringComparison.Ordinal);
                    if (assetAt > 0) model = model.Substring(assetAt);
                    if (modelNow != null && model.Length > 0 && model != "-")
                    {
                        lastModel = model;
                        modelNow.Text = "当前：" + ShortModel(model);
                        if (modelPath != null && modelPath.Text.Trim().Length == 0) modelPath.Text = model;
                    }
                    FillStatusBox(status);
                    SetOverlay(esp.Checked);
                    dirty = false;
                    syncing = false;
                }
            }
            catch (IOException) { syncing = false; }
            catch (UnauthorizedAccessException) { syncing = false; }
        }

        private void FillStatusBox(string status)
        {
            if (statusBox == null) return;
            var mode = System.Text.RegularExpressions.Regex.Match(status, @"mode=(\S+)").Groups[1].Value;
            var gravity = System.Text.RegularExpressions.Regex.Match(status, @"gravity=(\S+)").Groups[1].Value;
            var loc = System.Text.RegularExpressions.Regex.Match(status, @"loc=([^ ]+)").Groups[1].Value;
            var fact = System.Text.RegularExpressions.Regex.Match(status, @"fact=(\S+)").Groups[1].Value;
            var fpeek = System.Text.RegularExpressions.Regex.Match(status, @"fpeek=(\S+)").Groups[1].Value;
            var rotyaw = System.Text.RegularExpressions.Regex.Match(status, @"rotyaw=([0-9.]+)").Groups[1].Value;
            var boxes = System.Text.RegularExpressions.Regex.Match(status, @"boxes=(\d+)").Groups[1].Value;
            var aims = System.Text.RegularExpressions.Regex.Match(status, @"aims=(\d+)").Groups[1].Value;
            var ablocked = System.Text.RegularExpressions.Regex.Match(status, @"ablocked=(\d+)").Groups[1].Value;
            var lean = System.Text.RegularExpressions.Regex.Match(status, @"lean=(\d+)").Groups[1].Value;
            string walk = System.Text.RegularExpressions.Regex.Match(status, @"walk=(\S+)").Groups[1].Value;

            StringBuilder text = new StringBuilder();
            text.AppendLine("位置      " + loc + "      移动模式 " + mode + "      重力 " + gravity);
            text.AppendLine("行走速度  " + walk + " cm/s      自瞄写入 " + aims + " 次      掩体跳过 " + ablocked + " 次");
            text.AppendLine("透视目标  " + boxes + " 个      探头压制 " + lean + " 次" +
                            "      被瞄提醒 " + (ReadBool(status, "warn") ? "有人瞄着你" : "安全"));
            text.AppendLine("无限子弹  " + (ReadBool(status, "ammo") ? "开" : "关") +
                            "      无限冷却 " + (ReadBool(status, "cd") ? "开" : "关") +
                            "      无限血量 " + (ReadBool(status, "god") ? "开" : "关") +
                            "      枪魂 " + (ReadBool(status, "gs") ? "开" : "关"));
            text.AppendLine("飞行总闸  " + (ReadBool(status, "fly") ? "开" : "关") +
                            "      探头飞行 " + (fpeek == "true" ? "开" : "关") +
                            "      当前在飞 " + (fact == "true" ? "是" : "否"));
            text.AppendLine("模型旋转  " + (ReadBool(status, "rot") ? "开" : "关") + "      Yaw " + rotyaw + "°");
            statusBox.Text = text.ToString();
        }

        private static string ShortModel(string path)
        {
            if (string.IsNullOrEmpty(path)) return "-";
            string[] parts = path.Replace('\\', '/').Split('/');
            string last = parts[parts.Length - 1];
            int dot = last.IndexOf('.');
            return dot > 0 ? last.Substring(0, dot) : last;
        }

        private static decimal Clamp(NumericUpDown control, decimal value)
        {
            return Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        private static bool ReadBool(string text, string name)
        {
            var match = System.Text.RegularExpressions.Regex.Match(text, name + "=(true|false)");
            return match.Success && match.Groups[1].Value == "true";
        }

        private static decimal ReadDecimal(string text, string pattern)
        {
            var match = System.Text.RegularExpressions.Regex.Match(text, pattern);
            decimal value;
            return match.Success && decimal.TryParse(match.Groups[1].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out value) ? value : 0;
        }

        
        
        

        private void ApplyModel()
        {
            string model = (modelPath.Text ?? "").Trim();
            if (model.Length == 0 && meshBox != null && meshBox.SelectedIndex >= 0 && meshBox.SelectedIndex < shownMeshes.Count)
                model = shownMeshes[meshBox.SelectedIndex];
            if (model.Length == 0) model = lastModel;
            if (model.Length == 0) { Note("先填模型名或从列表里选一个"); return; }
            if (modelPath.Text.Trim().Length == 0) modelPath.Text = model;
            modelRequest = model;
            Send("lua local M=_G.MetroPanel; if M then M.applyModel(" + LuaString(model) + ") end");
            Note("已发送应用模型：" + ShortModel(model));
            if (modelNow != null) modelNow.Text = "当前：" + ShortModel(model);
            Task.Delay(900).ContinueWith(delegate
            {
                try { BeginInvoke(new Action(ReportModelResult)); }
                catch (InvalidOperationException) { }
            });
        }

        
        private string LastModelLog()
        {
            try
            {
                using (FileStream stream = new FileStream(LogFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    int count = (int)Math.Min(65536, stream.Length);
                    stream.Seek(-count, SeekOrigin.End);
                    byte[] bytes = new byte[count];
                    int read = stream.Read(bytes, 0, count);
                    string text = Encoding.UTF8.GetString(bytes, 0, read);
                    string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = lines.Length - 1; i >= 0; i--)
                    {
                        int at = lines[i].IndexOf("MODEL", StringComparison.Ordinal);
                        if (at >= 0) return lines[i].Substring(at).Trim();
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return null;
        }

        private void ReportModelResult()
        {
            string line = LastModelLog();
            if (line == null) { Note("没读到模型结果，确认 UE4SS 控制台还在跑"); return; }
            if (line.IndexOf("applied", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Note("成功：" + ShortModel(modelRequest) + " 已套到角色身上");
                if (modelNow != null) modelNow.Text = "当前：" + ShortModel(modelRequest);
                return;
            }
            if (line.IndexOf("not loaded", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Note("失败：这个模型名不在本局已载入的网格里，点“刷新列表”挑一个");
                if (previewTip != null) previewTip.Text = "失败：资产没被游戏加载过";
                return;
            }
            if (line.IndexOf("set failed", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Note("失败：引擎拒绝替换（" + line + "）");
                return;
            }
            if (line.IndexOf("mesh component not found", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Note("失败 ");
                return;
            }
            Note(line);
        }

        private void RefreshModelList()
        {
            Note("正在扫描已载入的骨骼 ");
            Send("lua local M=_G.MetroPanel; local t=M.listMeshes(); print('[MESH] count='..#t); for i=1,#t do print('[MESH] '..t[i]) end");
            ScheduleFill(0);
        }

        
        private void ScheduleFill(int attempt)
        {
            Task.Delay(attempt == 0 ? 1100 : 900).ContinueWith(delegate
            {
                try { BeginInvoke(new Action(delegate { FillModelList(attempt); })); }
                catch (InvalidOperationException) { }
            });
        }

        private void FillModelList(int attempt = 0)
        {
            string text;
            try
            {
                using (FileStream stream = new FileStream(LogFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    int count = (int)Math.Min(262144, stream.Length);
                    stream.Seek(-count, SeekOrigin.End);
                    byte[] bytes = new byte[count];
                    int read = stream.Read(bytes, 0, count);
                    text = Encoding.UTF8.GetString(bytes, 0, read);
                }
            }
            catch (IOException) { Note("读取日志失败"); return; }
            
            text = System.Text.RegularExpressions.Regex.Replace(text, @"(?<!^)(?=\[20\d\d-\d\d-\d\d )", "\n");
            string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> found = new List<string>();
            for (int i = lines.Length - 1; i >= 0 && found.Count < 300; i--)
            {
                string line = lines[i];
                int at = line.IndexOf("[MESH] ", StringComparison.Ordinal);
                while (at >= 0)
                {
                    
                    int next = line.IndexOf("[MESH] ", at + 7, StringComparison.Ordinal);
                    string value = (next < 0 ? line.Substring(at + 7) : line.Substring(at + 7, next - at - 7)).Trim();
                    at = next;
                    if (value.Length == 0) continue;
                    if (value.StartsWith("count=", StringComparison.Ordinal)) { goto filled; }
                    if (!found.Contains(value)) found.Add(value);
                }
            }
            filled:
            found.Reverse();
            found = found.Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            allMeshes.Clear();
            allMeshes.AddRange(found);
            if (allMeshes.Count > 0)
            {
                RebuildMeshView();
                Note("已解析 " + allMeshes.Count + " 个可切换模型");
            }
            else
            {
                if (attempt < 2) { ScheduleFill(attempt + 1); return; }
                Note("没扫到网格 ");
            }
        }

        
        private static string MeshGroup(string path)
        {
            string p = path.ToLowerInvariant();
            if (p.Contains("/cosmetics/") || p.Contains("sponsorskins")) return "皮肤";
            if (p.Contains("/enemies/")) return "敌人/bot";
            if (p.Contains("/equipment/") || p.Contains("charactergear")) return "装备";
            if (p.Contains("/vehicles/")) return "载具";
            if (p.Contains("/characters/")) return "角色";
            return "其它";
        }

        private static string MeshShortName(string path)
        {
            string p = path.Replace('\\', '/');
            int slash = p.LastIndexOf('/');
            string tail = slash >= 0 ? p.Substring(slash + 1) : p;
            int dot = tail.IndexOf('.');
            if (dot > 0) tail = tail.Substring(0, dot);
            if (tail.StartsWith("SK_", StringComparison.OrdinalIgnoreCase)) tail = tail.Substring(3);
            return tail.Replace('_', ' ');
        }

        private void RebuildMeshView()
        {
            if (meshBox == null) return;
            string key = meshSearch == null ? "" : meshSearch.Text.Trim().ToLowerInvariant();
            List<string> hits = new List<string>();
            foreach (string path in allMeshes)
            {
                if (key.Length > 0 && path.ToLowerInvariant().IndexOf(key, StringComparison.Ordinal) < 0) continue;
                hits.Add(path);
            }
            
            string[] order = { "皮肤", "角色", "敌人/bot", "装备", "载具", "其它" };
            hits.Sort(delegate (string a, string b)
            {
                int ga = Array.IndexOf(order, MeshGroup(a));
                int gb = Array.IndexOf(order, MeshGroup(b));
                if (ga != gb) return ga.CompareTo(gb);
                return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
            });
            shownMeshes.Clear();
            shownMeshes.AddRange(hits);
            meshBox.BeginUpdate();
            meshBox.Items.Clear();
            foreach (string path in hits)
            {
                
                string full = path;
                int sp = full.IndexOf(' ');
                if (sp > 0 && full.IndexOf('/') > sp) full = full.Substring(sp + 1);
                meshBox.Items.Add("[" + MeshGroup(path) + "]  " + MeshShortName(path) + "    ·  " + full);
            }
            meshBox.EndUpdate();
            if (meshCount != null)
            {
                meshCount.Text = allMeshes.Count == 0
                    ? "点“刷新网格”读取本局已载入的人物 / bot / 装备模型"
                    : "共 " + allMeshes.Count + " 个可切换模型，当前显示 " + hits.Count + " 个（双击 = 套到自己）";
            }
        }

        private void ApplyModelToBots()
        {
            int i = meshBox == null ? -1 : meshBox.SelectedIndex;
            string model = "";
            if (i >= 0 && i < shownMeshes.Count) model = shownMeshes[i];
            if (model.Length == 0) model = (modelPath.Text ?? "").Trim();
            if (model.Length == 0) { Note("先在列表里选一个模型"); return; }
            modelRequest = model;
            Send("lua local M=_G.MetroPanel; if M then M.applyModelBots(" + LuaString(model) + ") end");
            Note("已发送：把 " + ShortModel(model) + "应用给所有人机");
            Task.Delay(900).ContinueWith(delegate
            {
                try { BeginInvoke(new Action(ReportBotsResult)); }
                catch (InvalidOperationException) { }
            });
        }

        private void ReportBotsResult()
        {
            try
            {
                using (FileStream stream = new FileStream(LogFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    int count = (int)Math.Min(65536, stream.Length);
                    stream.Seek(-count, SeekOrigin.End);
                    byte[] bytes = new byte[count];
                    int read = stream.Read(bytes, 0, count);
                    string text = Encoding.UTF8.GetString(bytes, 0, read);
                    string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    for (int i = lines.Length - 1; i >= 0; i--)
                    {
                        int at = lines[i].IndexOf("MODEL bots", StringComparison.Ordinal);
                        if (at < 0) continue;
                        string line = lines[i].Substring(at).Trim();
                        if (line.IndexOf("not loaded", StringComparison.OrdinalIgnoreCase) >= 0)
                            Note("bot 换模失败：这个模型没被加载过");
                        else if (line.IndexOf("count=0/", StringComparison.OrdinalIgnoreCase) >= 0)
                            Note("bot 换模没生效：场上没找到可换的 AI（换个 flow 再点一次）");
                        else
                            Note(line.Replace("MODEL bots applied:", "已换 bot：").Replace("count=", "数量 "));
                        return;
                    }
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            Note("没读到 bot 换模结果");
        }

        private async void BeginPreview(string path)
        {
            
            if (preview == null || previewTip == null)
            {
                string only = (path ?? "").Trim();
                if (only.Length == 0 && meshBox != null && meshBox.SelectedIndex >= 0 && meshBox.SelectedIndex < shownMeshes.Count)
                    only = shownMeshes[meshBox.SelectedIndex];
                if (only.Length == 0) only = lastModel;
                if (only.Length == 0) { Note("先填模型名或从列表里选一个"); return; }
                if (modelPath != null) modelPath.Text = only;
                modelRequest = only;
                Send("lua local M=_G.MetroPanel; if M then M.applyModel(" + LuaString(only) + ") end");
                Note("已套用：" + ShortModel(only));
                return;
            }
            string model = (path ?? "").Trim();
            if (model.Length == 0 && meshBox != null && meshBox.SelectedIndex >= 0 && meshBox.SelectedIndex < shownMeshes.Count)
                model = shownMeshes[meshBox.SelectedIndex];
            if (model.Length == 0) model = lastModel;
            if (model.Length == 0) { Note("先填模型名或从列表里选一个"); return; }
            if (modelPath != null && modelPath.Text.Trim().Length == 0) modelPath.Text = model;
            previewTip.Text = "正在套用并截图…";
            modelRequest = model;
            Send("lua local M=_G.MetroPanel; if M then M.applyModel(" + LuaString(model) + ") end");
            await Task.Delay(1100);
            string modelLog = LastModelLog();
            if (modelLog != null && modelLog.IndexOf("not loaded", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                previewTip.Text = "失败：这个模型没被游戏加载过";
                Note("套用失败：该资产没在本局加载过，换“刷新列表”里的名字");
                return;
            }
            Bitmap shot = CaptureGame();
            if (shot == null)
            {
                previewTip.Text = "没找到游戏窗口";
                Note("没找到游戏窗口，先让游戏在前台再预览");
                return;
            }
            try
            {
                int side = (int)(shot.Height * 0.62);
                if (side < 32) side = Math.Min(shot.Width, shot.Height);
                int x = (shot.Width - side) / 2;
                int y = (int)(shot.Height * 0.32);
                if (y + side > shot.Height) y = Math.Max(0, shot.Height - side);
                using (Bitmap crop = shot.Clone(new Rectangle(x, y, side, side), shot.PixelFormat))
                {
                    Image old = preview.Image;
                    preview.Image = new Bitmap(crop, 176, 176);
                    if (old != null) old.Dispose();                }
                try { shot.Save(PreviewFile, ImageFormat.Png); } catch (IOException) { }
                previewTip.Text = "预览（游戏内截取）";
                if (modelNow != null) modelNow.Text = "当前：" + ShortModel(model);
            }
            catch (ArgumentException) { Note("截图裁剪失败"); }
            catch (OutOfMemoryException) { Note("截图过大"); }
            finally { shot.Dispose(); }
        }

        private Bitmap CaptureGame()
        {            IntPtr handle = GetGameWindow();
            if (handle == IntPtr.Zero) return null;
            RECT rect;
            if (!GetWindowRect(handle, out rect)) return null;
            int width = rect.Right - rect.Left;
            int height = rect.Bottom - rect.Top;
            if (width <= 0 || height <= 0) return null;

            
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                IntPtr hdc = g.GetHdc();
                bool ok = PrintWindow(handle, hdc, 2);
                g.ReleaseHdc(hdc);
                if (ok && !LooksBlank(bitmap))
                {
                    return bitmap;
                }
            }
            bitmap.Dispose();

            
            bool wasVisible = Visible;
            Bitmap screen = null;
            try
            {
                if (wasVisible) Hide();
                Application.DoEvents();
                Thread.Sleep(450);
                screen = new Bitmap(width, height, PixelFormat.Format24bppRgb);
                using (Graphics g = Graphics.FromImage(screen))
                    g.CopyFromScreen(rect.Left, rect.Top, 0, 0, new Size(width, height));
            }
            catch (Exception)
            {
                if (screen != null) { screen.Dispose(); screen = null; }
            }
            finally
            {
                if (wasVisible)
                {
                    Show();
                    Activate();
                }
            }
            return screen;
        }

        
        private static IntPtr GetGameWindow()
        {
            IntPtr best = IntPtr.Zero;
            int bestArea = 0;
            foreach (Process process in Process.GetProcessesByName("MetroScenes-Win64-Shipping"))
            {
                EnumWindows(delegate (IntPtr handle, IntPtr lParam)
                {
                    uint pid;
                    GetWindowThreadProcessId(handle, out pid);
                    if (pid != (uint)process.Id) return true;
                    if (!IsWindowVisible(handle)) return true;
                    RECT rect;
                    if (!GetWindowRect(handle, out rect)) return true;
                    int area = (rect.Right - rect.Left) * (rect.Bottom - rect.Top);
                    if (area > bestArea && rect.Right > rect.Left)
                    {
                        bestArea = area;
                        best = handle;
                    }
                    return true;
                }, IntPtr.Zero);
            }
            return best;
        }

        private static bool LooksBlank(Bitmap bitmap)
        {
            int step = Math.Max(4, Math.Min(bitmap.Width, bitmap.Height) / 16);
            long sum = 0;
            int count = 0;
            for (int y = step / 2; y < bitmap.Height; y += step)
                for (int x = step / 2; x < bitmap.Width; x += step)
                {
                    Color c = bitmap.GetPixel(x, y);
                    sum += c.R + c.G + c.B;
                    count++;
                }
            return count == 0 || sum / count < 15;
        }

        private void ModelDragEnter(object sender, DragEventArgs e)
        {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy;
        }

        private void ModelDragDrop(object sender, DragEventArgs e)
        {
            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files == null || files.Length == 0) return;
            string file = files[0];
            string ext = Path.GetExtension(file).ToLowerInvariant();
            GoPage(2);
            if (ext == ".zip" || ext == ".pak" || ext == ".rar" || ext == ".7z")
            {
                AnalyzePack(file);
                return;
            }
            if (ext == ".txt" || ext == ".ini" || ext == ".cfg" || ext == ".log")
            {
                try
                {
                    string first = File.ReadAllLines(file).FirstOrDefault(line =>
                        line.Trim().Length > 0 && !line.TrimStart().StartsWith("#", StringComparison.Ordinal)
                        && !line.TrimStart().StartsWith(";", StringComparison.Ordinal));
                    if (first != null)
                    {
                        modelPath.Text = first.Trim();
                        Note("已读取路径：" + Path.GetFileName(file));
                        BeginPreview(modelPath.Text);
                        return;
                    }
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
            if (IsUnsupportedModelFile(ext))
            {
                ExplainUnsupported(file, ext);
                return;
            }
            string name = Path.GetFileNameWithoutExtension(file);
            string match = FindLoadedName(name);
            if (match != null)
            {
                modelPath.Text = match;
                Note("已匹配到已载入网格：" + ShortModel(match));
                BeginPreview(match);
                return;
            }
            modelPath.Text = name;
            Note("这个名字不在已载入网格里，直接套会失败；点“刷新列表”挑一个");
            if (previewTip != null) previewTip.Text = "未匹配：" + name;
            if (packReport != null)
            {
                packReport.Text = "拖进来的文件：" + Path.GetFileName(file) + "\r\n\r\n"
                    + "它不是游戏能直接读的模型资产，文件名也没匹配到本局已载入的骨骼网格。\r\n"
                    + "能立刻生效的做法：点“刷新列表”，从下拉框里挑一个游戏自带的网格再“应用模型”。\r\n"
                    + "外部模型（fbx / glb / Source 2 的 vmdl_c / 别处的 uasset）在 Shipping 版里没法运行时加载，"
                    + "只能走“编辑器导入 + cook 成 pak 替换”那条路。";
            }
        }

        
        private string FindLoadedName(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return null;
            string want = raw.Trim().ToLowerInvariant();
            string shortWant = want;
            int slash = shortWant.LastIndexOfAny(new[] { '/', '\\' });
            if (slash >= 0) shortWant = shortWant.Substring(slash + 1);
            int dot = shortWant.LastIndexOf('.');
            if (dot > 0) shortWant = shortWant.Substring(0, dot);
            if (shortWant.Length < 3) return null;
            foreach (string value in allMeshes)
            {
                string lower = value.ToLowerInvariant();
                if (lower == want || lower.EndsWith("/" + shortWant, StringComparison.Ordinal)
                    || lower.IndexOf(shortWant, StringComparison.Ordinal) >= 0)
                {
                    int at = value.IndexOf("/Game/", StringComparison.Ordinal);
                    return at >= 0 ? value.Substring(at) : value;
                }
            }
            return null;
        }

        private static bool IsUnsupportedModelFile(string ext)
        {
            switch (ext)
            {
                case ".fbx": case ".glb": case ".gltf": case ".obj": case ".blend":
                case ".dae": case ".3ds": case ".smd": case ".pmx": case ".mdl":
                case ".vmdl": case ".vmdl_c": case ".vtex_c": case ".vmat_c":
                case ".uasset": case ".umap": case ".psk":
                    return true;
                default:
                    return false;
            }
        }

        
        private void ExplainUnsupported(string file, string ext)
        {
            string name = Path.GetFileName(file);
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("文件：" + name);
            sb.AppendLine();
            if (ext == ".uasset" || ext == ".umap")
            {
                sb.AppendLine("这是 UE 资产文件，但本作是 Shipping 版：");
                sb.AppendLine("· 运行中调 LoadAsset / LoadObject 会卡死游戏线程（已实测，只能强杀重启）；");
                sb.AppendLine("· 只有被打进游戏 pak 并在启动时挂载的资产，才能被 FindAllOf 列出来。");
                sb.AppendLine();
                sb.AppendLine("所以 uasset 不能“拖进来就用”，必须：");
                sb.AppendLine("1) 用同版本 UE5.7 编辑器把模型导入、改名成游戏原本的骨骼网格资产名；");
                sb.AppendLine("2) cook 打包成 mod pak（含 .utoc/.ucas，且要能通过游戏的挂载校验）；");
                sb.AppendLine("3) 放进游戏 pak 目录后重启游戏。");
                sb.AppendLine();
                sb.AppendLine("不想走这条路：回到“刷新列表”，从游戏自带皮肤里挑。");
            }
            else if (ext == ".vmdl_c" || ext == ".vtex_c" || ext == ".vmat_c" || ext == ".vmdl")
            {
                sb.AppendLine("这是 Source 2 引擎的编译资产（CS2 / Deadlock 那套），");
                sb.AppendLine("UE5 完全认不出这种格式，改后缀也没用。");
                sb.AppendLine();
                sb.AppendLine("要转只能：Source2Viewer 导出模型和贴图 → Blender 修骨骼/材质 →");
                sb.AppendLine("用 UE5.7 编辑器导入成 uasset → 再按 pak 方式替换。");
                sb.AppendLine("本作没有编辑器，游戏里也没有任何接口能加载它。");
            }
            else
            {
                sb.AppendLine("这是源模型文件（" + ext + "），不是游戏能直接读的资产。");
                sb.AppendLine("UE 运行时只认已经 cook 好的骨骼网格，源模型必须先经过编辑器导入。");
                sb.AppendLine();
                sb.AppendLine("可行路线：UE5.7 编辑器导入 → 设成游戏原本的骨骼 → cook 成 pak → 替换同名资产。");
            }
            sb.AppendLine();
            sb.AppendLine("结论：这条路在本作里走不通，能立刻生效的只有“刷新列表”里的已有网格。");
            if (packReport != null) packReport.Text = sb.ToString();
            Note("这个格式导不进来，右边写了原因和唯一可行路线");
        }

        private void AnalyzePackDialog()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "选择模型包";
                dialog.Filter = "模型包|*.zip;*.pak;*.rar;*.7z;*.uasset;*.fbx;*.glb|所有文件|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK) AnalyzePack(dialog.FileName);
            }
        }

        private void AnalyzePack(string path)
        {
            StringBuilder report = new StringBuilder();
            try
            {
                FileInfo info = new FileInfo(path);
                report.AppendLine("文件：" + info.Name);
                report.AppendLine("大小：" + (info.Length / 1048576.0).ToString("0.0", CultureInfo.InvariantCulture) + " MB");
                string ext = Path.GetExtension(path).ToLowerInvariant();
                Dictionary<string, int> counts = new Dictionary<string, int>();
                int total = 0;
                string source2Sample = null;
                bool source2 = false, unreal = false, sourceModel = false, unrealPak = false;

                if (ext == ".zip")
                {
                    List<string> names = ReadZipNames(path);
                    total = names.Count;
                    foreach (string name in names)
                    {
                        string e = Path.GetExtension(name).ToLowerInvariant();
                        if (e.Length == 0) continue;
                        counts[e] = counts.ContainsKey(e) ? counts[e] + 1 : 1;
                        if (e == ".vmdl_c" || e == ".vtex_c" || e == ".vpcf_c" || e == ".vsnap_c" || e == ".vanmgrph_c" || e == ".vmdl")
                        {
                            source2 = true;
                            if (source2Sample == null && e == ".vmdl_c") source2Sample = name;
                        }
                        if (e == ".uasset" || e == ".uexp" || e == ".umap") unreal = true;
                        if (e == ".fbx" || e == ".glb" || e == ".gltf" || e == ".obj" || e == ".blend") sourceModel = true;
                    }
                    report.AppendLine("压缩包内文件：" + total + " 个");
                }
                else if (ext == ".pak")
                {
                    byte[] head = new byte[4];
                    using (FileStream stream = File.OpenRead(path)) stream.Read(head, 0, 4);
                    unrealPak = head[0] == 0xE1 && head[1] == 0x12 && head[2] == 0x6F && head[3] == 0x5A;
                    report.AppendLine(unrealPak ? "识别为：UE Pak（0x5A6F12E1）" : "识别为：未知 Pak");
                }
                else if (ext == ".rar" || ext == ".7z")
                {
                    report.AppendLine("RAR / 7z 无法直接解析，请先解压成 zip 或文件夹再分析。");
                }
                else if (ext == ".uasset" || ext == ".uexp" || ext == ".umap") unreal = true;
                else if (ext == ".fbx" || ext == ".glb" || ext == ".gltf" || ext == ".obj") sourceModel = true;

                if (counts.Count > 0)
                {
                    report.AppendLine("内容分布：");
                    foreach (var pair in counts.OrderByDescending(p => p.Value).Take(8))
                        report.AppendLine("  " + pair.Key + "   × " + pair.Value);
                }

                report.AppendLine("");
                if (source2)
                {
                    report.AppendLine("判定：Source 2 编译资源");
                    if (source2Sample != null) report.AppendLine("样本：" + ShortModel(source2Sample));
                    report.AppendLine("这是 CS2 / Deadlock / S&box 一类 Source 引擎的模型（.vmdl_c + .vtex_c），");
                    report.AppendLine("UE5 完全认不出这种格式，游戏里也加载不了，不能直接当皮肤用。");
                    report.AppendLine("要用只能：Source2Viewer 导出 → Blender 修 → 在 UE 编辑器里导入成 uasset。");
                    report.AppendLine("本作是 Shipping 包、没有编辑器，所以这条路走不通。");
                }
                else if (unrealPak)
                {
                    report.AppendLine("判定：UE Pak");
                    report.AppendLine("需要和 UE5.7 完全一致的挂载器与签名，本工具没做 Pak 挂载。");
                    report.AppendLine("可以解包出 uasset，但运行时 LoadAsset 会卡死游戏线程。");
                }
                else if (unreal)
                {
                    report.AppendLine("判定：UE 资源（uasset / uexp / umap）");
                    report.AppendLine("引擎版本必须与 UE5.7 一致；运行时 LoadAsset 会卡死线程，");
                    report.AppendLine("所以只能加载“游戏已经载入内存”的网格。");
                }
                else if (sourceModel)
                {
                    report.AppendLine("判定：源模型（FBX / GLB / OBJ）");
                    report.AppendLine("必须先在 UE 编辑器里导入并烘焙成 uasset，游戏内无法直接读取。");
                }
                else
                {
                    report.AppendLine("判定：未识别");
                    report.AppendLine("没看到 UE / Source 2 / 常见源模型的特征文件。");
                }
                report.AppendLine("");
                report.AppendLine("可行的用法：刷新列表 → 从游戏已加载的网格里挑一个替换。");
            }
            catch (IOException error) { report.AppendLine("读取失败：" + error.Message); }
            catch (UnauthorizedAccessException) { report.AppendLine("没有权限读取该文件"); }
            packReport.Text = report.ToString();
            Note("模型包分析完成，结果在模型页");
        }

        private static List<string> ReadZipNames(string path)
        {
            List<string> names = new List<string>();
            try
            {
                using (FileStream stream = File.OpenRead(path))
                using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read, false, Encoding.UTF8))
                    foreach (ZipArchiveEntry entry in archive.Entries) names.Add(entry.FullName);
            }
            catch (InvalidDataException)
            {
                names.Clear();
                try
                {
                    using (FileStream stream = File.OpenRead(path))
                    using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read, false, Encoding.GetEncoding(936)))
                        foreach (ZipArchiveEntry entry in archive.Entries) names.Add(entry.FullName);
                }
                catch (InvalidDataException) { }
            }
            return names;
        }

        
        
        

        private void SaveConfig()
        {
            StringBuilder text = new StringBuilder();
            text.AppendLine("# Metro 单机测试面板 · 参数配置");
            text.AppendLine("fly=" + (fly.Checked ? "1" : "0"));
            text.AppendLine("speed=" + (speed.Checked ? "1" : "0"));
            text.AppendLine("flyspeed=" + N(flySpeed));
            text.AppendLine("movespeed=" + N(moveMultiplier));
            text.AppendLine("flypeek=" + (peekFly.Checked ? "1" : "0"));
            text.AppendLine("bots=" + (bots.Checked ? "1" : "0"));
            text.AppendLine("radbots=" + (radBots.Checked ? "1" : "0"));
            text.AppendLine("botinterval=" + N(botInterval));
            text.AppendLine("norecoil=" + (noRecoil.Checked ? "1" : "0"));
            text.AppendLine("esp=" + (esp.Checked ? "1" : "0"));
            text.AppendLine("esprange=" + N(espRange));
            text.AppendLine("firerate=" + (fireRate.Checked ? "1" : "0"));
            text.AppendLine("firemult=" + N(fireMultiplier));
            text.AppendLine("multijump=" + (multiJump.Checked ? "1" : "0"));
            text.AppendLine("jumpcount=" + N(jumpCount));
            text.AppendLine("aim=" + (aimbot.Checked ? "1" : "0"));
            text.AppendLine("aimpart=" + AimPartCode());
            text.AppendLine("aimrange=" + N(aimRange));
            text.AppendLine("aimfov=" + N(aimFov));
            text.AppendLine("aimsmooth=" + N(aimSmooth));
            text.AppendLine("autorotate=" + (autoRotate.Checked ? "1" : "0"));
            text.AppendLine("rotatespeed=" + N(rotateSpeed));
            text.AppendLine("peek=" + (peek.Checked ? "1" : "0"));
            text.AppendLine("dancemove=" + (danceMove.Checked ? "1" : "0"));
            text.AppendLine("espbox=" + (espBox.Checked ? "1" : "0"));
            text.AppendLine("esphp=" + (espHealth.Checked ? "1" : "0"));
            text.AppendLine("espdist=" + (espDist.Checked ? "1" : "0"));
            text.AppendLine("aimwarn=" + (aimWarn.Checked ? "1" : "0"));
            text.AppendLine("ammo=" + (infiniteAmmo.Checked ? "1" : "0"));
            text.AppendLine("god=" + (godMode.Checked ? "1" : "0"));
            text.AppendLine("cooldown=" + (noCooldown.Checked ? "1" : "0"));
            text.AppendLine("gunsoul=" + (gunSoul.Checked ? "1" : "0"));
            text.AppendLine("snow=" + (snow.Checked ? "1" : "0"));
            text.AppendLine("anim=" + (anim.Checked ? "1" : "0"));
            text.AppendLine("autofx=" + (autoFx.Checked ? "1" : "0"));
            text.AppendLine("desktopsnow=" + (desktopSnow.Checked ? "1" : "0"));
            if (startSongBox != null) startSong = (startSongBox.Text ?? "").Trim();
            text.AppendLine("startsong=" + (startSong ?? ""));
            text.AppendLine("volume=" + (volumeBar != null ? volumeBar.Value.ToString(CultureInfo.InvariantCulture) : "70"));
            text.AppendLine("theme=" + Theme.Current.ToString(CultureInfo.InvariantCulture));
            text.AppendLine("bgimage=" + (customBg ?? ""));
            text.AppendLine("model=" + (modelPath.Text ?? "").Trim());
            try
            {
                File.WriteAllText(ConfigFile, text.ToString(), new UTF8Encoding(true));
                Note("已保存到 panel_config.ini");
            }
            catch (IOException) { Note("保存失败：文件被占用"); }
            catch (UnauthorizedAccessException) { Note("保存失败：没有权限"); }
        }

        private void LoadConfig()
        {
            if (!File.Exists(ConfigFile)) { Note("还没有保存过配置"); return; }
            Dictionary<string, string> map = new Dictionary<string, string>();
            try
            {
                foreach (string line in File.ReadAllLines(ConfigFile))
                {
                    string trimmed = line.Trim();
                    if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal)) continue;
                    int at = trimmed.IndexOf('=');
                    if (at <= 0) continue;
                    map[trimmed.Substring(0, at).Trim()] = trimmed.Substring(at + 1).Trim();
                }
            }
            catch (IOException) { Note("读取配置失败"); return; }

            SetFlag(map, "fly", fly);
            SetFlag(map, "speed", speed);
            SetFlag(map, "flypeek", peekFly);
            SetFlag(map, "bots", bots);
            SetFlag(map, "radbots", radBots);
            SetFlag(map, "norecoil", noRecoil);
            SetFlag(map, "esp", esp);
            SetFlag(map, "firerate", fireRate);
            SetFlag(map, "multijump", multiJump);
            SetFlag(map, "aim", aimbot);
            SetFlag(map, "autorotate", autoRotate);
            SetFlag(map, "peek", peek);
            SetFlag(map, "dancemove", danceMove);
            SetFlag(map, "espbox", espBox);
            SetFlag(map, "esphp", espHealth);
            SetFlag(map, "espdist", espDist);
            SetFlag(map, "aimwarn", aimWarn);
            SetFlag(map, "ammo", infiniteAmmo);
            SetFlag(map, "god", godMode);
            SetFlag(map, "cooldown", noCooldown);
            SetFlag(map, "gunsoul", gunSoul);
            SetFlag(map, "snow", snow);
            SetFlag(map, "anim", anim);
            SetFlag(map, "autofx", autoFx);
            SetFlag(map, "desktopsnow", desktopSnow);
            SetValue(map, "flyspeed", flySpeed);
            SetValue(map, "movespeed", moveMultiplier);
            SetValue(map, "botinterval", botInterval);
            SetValue(map, "esprange", espRange);
            SetValue(map, "firemult", fireMultiplier);
            SetValue(map, "jumpcount", jumpCount);
            SetValue(map, "aimrange", aimRange);
            SetValue(map, "aimfov", aimFov);
            SetValue(map, "aimsmooth", aimSmooth);
            SetValue(map, "rotatespeed", rotateSpeed);
            string part;
            if (map.TryGetValue("aimpart", out part)) aimPart.SelectedIndex = part == "CHEST" ? 1 : part == "PELVIS" ? 2 : 0;
            string volume;
            if (map.TryGetValue("volume", out volume))
            {
                int v;
                if (int.TryParse(volume, out v) && volumeBar != null) volumeBar.Value = Math.Max(0, Math.Min(100, v));
            }
            string model;
            if (map.TryGetValue("model", out model)) modelPath.Text = model;
            string song;
            if (map.TryGetValue("startsong", out song))
            {
                startSong = song.Trim();
                if (startSongBox != null) startSongBox.Text = startSong;
            }
            string theme;
            if (map.TryGetValue("theme", out theme))
            {
                int t;
                if (int.TryParse(theme, out t) && t >= 0 && t < Theme.Palettes.Length) ThemeSwitch(t, false);
            }
            string bg;
            if (map.TryGetValue("bgimage", out bg))
            {
                string value = bg.Trim();
                if (value != (customBg ?? ""))
                {
                    customBg = value;
                    ApplyBackground(false);
                }
            }
            Note("已读取配置");
        }

        private void DefaultConfig()
        {
            fly.Checked = true;
            speed.Checked = false;
            peekFly.Checked = false;
            bots.Checked = radBots.Checked = false;
            noRecoil.Checked = esp.Checked = fireRate.Checked = multiJump.Checked = false;
            aimbot.Checked = autoRotate.Checked = peek.Checked = false;
            snow.Checked = anim.Checked = true;
            autoFx.Checked = true;
            desktopSnow.Checked = false;
            danceMove.Checked = false;
            infiniteAmmo.Checked = noCooldown.Checked = gunSoul.Checked = godMode.Checked = false;
            espBox.Checked = espHealth.Checked = espDist.Checked = aimWarn.Checked = true;
            startSong = "唤水剑";
            if (startSongBox != null) startSongBox.Text = startSong;
            flySpeed.Value = 5200m;
            moveMultiplier.Value = 5.0m;
            botInterval.Value = 3.0m;
            espRange.Value = 300m;
            fireMultiplier.Value = 2.0m;
            jumpCount.Value = 3m;
            aimRange.Value = 200m;
            aimFov.Value = 45m;
            aimSmooth.Value = 12m;
            rotateSpeed.Value = 90m;
            aimPart.SelectedIndex = 0;
            modelPath.Text = "";
            dirty = false;
            ApplySettings(null, EventArgs.Empty);
            Note("已恢复默认参数");
        }

        private static void SetFlag(Dictionary<string, string> map, string key, CheckBox box)
        {
            string value;
            if (map.TryGetValue(key, out value)) box.Checked = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
        }

        private static void SetValue(Dictionary<string, string> map, string key, NumericUpDown box)
        {
            if (box == null) return;
            string value;
            decimal number;
            if (map.TryGetValue(key, out value) && decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number))
                box.Value = Math.Max(box.Minimum, Math.Min(box.Maximum, number));
        }

        
        
        

        private void BeginSearch()
        {
            string key = (searchBox.Text ?? "").Trim();
            if (key.Length == 0) { musicStatus.Text = "先输入歌名或歌手"; return; }
            musicStatus.Text = "正在搜索…";
            Task.Run(delegate
            {
                string error = null;
                List<Song> result = null;
                try { result = SearchNetease(key); }
                catch (Exception ex) { error = ex.Message; }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (error != null) { musicStatus.Text = "搜索失败：" + error; return; }
                        if (result == null || result.Count == 0) { musicStatus.Text = "没有结果"; return; }
                        songs = result;
                        songList.Items.Clear();
                        foreach (Song song in songs) songList.Items.Add(song.Display);
                        musicStatus.Text = "找到 " + songs.Count + " 首，双击播放";
                    }));
                }
                catch (InvalidOperationException) { }
            });
        }

        private static List<Song> SearchNetease(string keyword)
        {
            string url = "https://music.163.com/api/search/get/web?s=" + Uri.EscapeDataString(keyword) + "&type=1&limit=30";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
            request.Referer = "https://music.163.com";
            request.Timeout = 12000;
            request.ReadWriteTimeout = 12000;
            string json;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                json = reader.ReadToEnd();

            List<Song> list = new List<Song>();
            JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);
            object rawResult;
            if (!root.TryGetValue("result", out rawResult) || rawResult == null) return list;
            Dictionary<string, object> result = rawResult as Dictionary<string, object>;
            if (result == null) return list;
            object rawSongs;
            if (!result.TryGetValue("songs", out rawSongs) || rawSongs == null) return list;
            
            System.Collections.IList array = rawSongs as System.Collections.IList;
            if (array == null) return list;
            foreach (object item in array)
            {
                Dictionary<string, object> song = item as Dictionary<string, object>;
                if (song == null) continue;
                Song entry = new Song();
                object value;
                if (song.TryGetValue("id", out value) && value != null) entry.Id = Convert.ToInt64(value, CultureInfo.InvariantCulture);
                if (song.TryGetValue("name", out value) && value != null) entry.Name = Convert.ToString(value);
                if (song.TryGetValue("duration", out value) && value != null) entry.Duration = Convert.ToInt32(value, CultureInfo.InvariantCulture);
            else if (song.TryGetValue("dt", out value) && value != null) entry.Duration = Convert.ToInt32(value, CultureInfo.InvariantCulture);
                object artists;
                System.Collections.IList artistList = song.TryGetValue("artists", out artists) ? artists as System.Collections.IList : null;
                if (artistList != null && artistList.Count > 0 && artistList[0] is Dictionary<string, object>)
                {
                    Dictionary<string, object> first = (Dictionary<string, object>)artistList[0];
                    if (first.TryGetValue("name", out value) && value != null) entry.Artist = Convert.ToString(value);
                }
                object albumRaw;
                Dictionary<string, object> albumDict = song.TryGetValue("album", out albumRaw) ? albumRaw as Dictionary<string, object> : null;
                if (albumDict == null && song.TryGetValue("al", out albumRaw)) albumDict = albumRaw as Dictionary<string, object>;
                if (albumDict != null && albumDict.TryGetValue("picUrl", out value) && value != null) entry.Pic = Convert.ToString(value);
                if (entry.Id > 0) list.Add(entry);
            }
            return list;
        }

        private static Song BuildSong(Dictionary<string, object> song)
        {
            if (song == null) return null;
            Song entry = new Song();
            object value;
            if (song.TryGetValue("id", out value) && value != null) entry.Id = Convert.ToInt64(value, CultureInfo.InvariantCulture);
            if (song.TryGetValue("name", out value) && value != null) entry.Name = Convert.ToString(value);
            if (song.TryGetValue("duration", out value) && value != null) entry.Duration = Convert.ToInt32(value, CultureInfo.InvariantCulture);
            else if (song.TryGetValue("dt", out value) && value != null) entry.Duration = Convert.ToInt32(value, CultureInfo.InvariantCulture);
            object artists;
            System.Collections.IList artistList = song.TryGetValue("artists", out artists) ? artists as System.Collections.IList : null;
            if (artistList == null) artistList = song.TryGetValue("ar", out artists) ? artists as System.Collections.IList : null;
            if (artistList != null && artistList.Count > 0 && artistList[0] is Dictionary<string, object>)
            {
                Dictionary<string, object> first = (Dictionary<string, object>)artistList[0];
                if (first.TryGetValue("name", out value) && value != null) entry.Artist = Convert.ToString(value);
            }
            object albumRaw;
            Dictionary<string, object> albumDict = song.TryGetValue("album", out albumRaw) ? albumRaw as Dictionary<string, object> : null;
            if (albumDict == null && song.TryGetValue("al", out albumRaw)) albumDict = albumRaw as Dictionary<string, object>;
            if (albumDict != null && albumDict.TryGetValue("picUrl", out value) && value != null) entry.Pic = Convert.ToString(value);
            return entry.Id > 0 ? entry : null;
        }

        private void ImportPlaylist()
        {
            string raw = (playlistBox == null ? "" : playlistBox.Text ?? "").Trim();
            if (raw.Length == 0) { musicStatus.Text = "先填歌单 ID 或链接"; return; }
            System.Text.RegularExpressions.Match hit = System.Text.RegularExpressions.Regex.Match(raw, @"(\d{4,})");
            if (!hit.Success) { musicStatus.Text = "没识别出歌单 ID"; return; }
            int listId = int.Parse(hit.Groups[1].Value, CultureInfo.InvariantCulture);
            musicStatus.Text = "正在读取歌单…";
            Task.Run(delegate
            {
                string error = null;
                string title = "";
                List<Song> list = null;
                try { list = FetchPlaylist(listId, out title); }
                catch (Exception ex) { error = ex.Message; }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (error != null) { musicStatus.Text = "歌单读取失败：" + error; return; }
                        if (list == null || list.Count == 0) { musicStatus.Text = "歌单为空或需要登录"; return; }
                        songs = list;
                        songList.Items.Clear();
                        foreach (Song song in songs) songList.Items.Add(song.Display);
                        musicStatus.Text = "歌单《" + title + "》共 " + songs.Count + " 首，双击播放";
                    }));
                }
                catch (InvalidOperationException) { }
            });
        }

        private static List<Song> FetchPlaylist(int id, out string title)
        {
            title = "";
            List<Song> list = new List<Song>();
            string url = "https://music.163.com/api/v6/playlist/detail?id=" + id.ToString(CultureInfo.InvariantCulture) + "&n=1000&s=8";
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
            request.Referer = "https://music.163.com";
            request.Timeout = 12000;
            request.ReadWriteTimeout = 12000;
            string json;
            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            using (Stream stream = response.GetResponseStream())
            using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                json = reader.ReadToEnd();

            JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
            Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);
            object rawPlaylist;
            if (!root.TryGetValue("playlist", out rawPlaylist) || rawPlaylist == null) return list;
            Dictionary<string, object> playlist = rawPlaylist as Dictionary<string, object>;
            if (playlist == null) return list;
            object name;
            if (playlist.TryGetValue("name", out name) && name != null) title = Convert.ToString(name);
            object rawTracks;
            if (!playlist.TryGetValue("tracks", out rawTracks) || rawTracks == null) return list;
            System.Collections.IList tracks = rawTracks as System.Collections.IList;
            if (tracks == null) return list;
            foreach (object item in tracks)
            {
                Song song = BuildSong(item as Dictionary<string, object>);
                if (song != null) list.Add(song);
            }
            return list;
        }

        

        private void LoadCover(Song song)
        {
            if (coverArt == null || coverArt.IsDisposed) return;
            coverArt.Art = null;
            if (song == null) return;
            string pic = song.Pic ?? "";
            long id = song.Id;
            Task.Run(delegate
            {
                string url = pic;
                if (url.Length == 0 && id > 0) url = FetchCoverUrl(id);
                if (url.Length == 0) return;
                Image image = FetchImage(url);
                if (image == null) return;
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (coverArt == null || coverArt.IsDisposed) { image.Dispose(); return; }
                        coverArt.Art = image;
                    }));
                }
                catch (InvalidOperationException) { image.Dispose(); }
            });
        }

        
        private static string FetchCoverUrl(long id)
        {
            try
            {
                string url = "https://music.163.com/api/song/detail/?id=" + id.ToString(CultureInfo.InvariantCulture)
                    + "&ids=%5B" + id.ToString(CultureInfo.InvariantCulture) + "%5D";
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                request.Referer = "https://music.163.com";
                request.Timeout = 8000;
                request.ReadWriteTimeout = 8000;
                string json;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    json = reader.ReadToEnd();
                JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);
                object rawSongs;
                if (root == null || !root.TryGetValue("songs", out rawSongs) || rawSongs == null) return "";
                System.Collections.IList list = rawSongs as System.Collections.IList;
                if (list == null || list.Count == 0) return "";
                Dictionary<string, object> first = list[0] as Dictionary<string, object>;
                if (first == null) return "";
                object rawAlbum;
                Dictionary<string, object> album = first.TryGetValue("album", out rawAlbum) ? rawAlbum as Dictionary<string, object> : null;
                if (album == null && first.TryGetValue("al", out rawAlbum)) album = rawAlbum as Dictionary<string, object>;
                object pic;
                if (album != null && album.TryGetValue("picUrl", out pic) && pic != null) return Convert.ToString(pic);
                return "";
            }
            catch (Exception) { return ""; }
        }

        private static Image FetchImage(string url)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                request.Referer = "https://music.163.com";
                request.Timeout = 10000;
                request.ReadWriteTimeout = 10000;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (MemoryStream buffer = new MemoryStream())
                {
                    stream.CopyTo(buffer);
                    buffer.Position = 0;
                    using (Image raw = Image.FromStream(buffer)) return new Bitmap(raw);
                }
            }
            catch (Exception) { return null; }
        }

        private void PlaySelected()
        {
            int index = songList.SelectedIndex;
            if (index < 0) { musicStatus.Text = "先在列表里选一首"; return; }
            PlayAt(index);
        }

        private async void PlayAt(int index)
        {
            if (index < 0 || index >= songs.Count) { musicStatus.Text = "没有下一首了"; return; }
            songIndex = index;
            Song song = songs[index];
            nowPlaying.Text = song.Name;
            if (nowArtist != null) nowArtist.Text = song.Artist;
            LoadCover(song);
            LoadLyric(song);
            musicStatus.Text = "正在解析音源…";
            long id = song.Id;
            string url = await Task.Run(delegate { return ResolveUrl(id); });
            if (url == null)
            {
                musicStatus.Text = "要vip";
                return;
            }
            if (!EnsureAudio())
            {
                
                try
                {
                    Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
                    musicStatus.Text = "内置播放器不可用，已用系统播放器打开";
                }
                catch (Exception) { musicStatus.Text = "内置播放器不可用，也调不动系统播放器"; }
                return;
            }
            if (!audio.Play(url))
            {
                musicStatus.Text = "播放失败，试试“在网易云客户端打开”";
                return;
            }
            musicPaused = false;
            musicStatus.Text = "正在播放 ";
            musicWatch.Stop();
            musicWatch.Start();
        }

        private static string ResolveUrl(long id)
        {
            string url = "https://music.163.com/song/media/outer/url?id=" + id.ToString(CultureInfo.InvariantCulture) + ".mp3";
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                request.Referer = "https://music.163.com";
                request.AllowAutoRedirect = true;
                request.Timeout = 10000;
                request.ReadWriteTimeout = 10000;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    string type = response.ContentType ?? "";
                    return type.IndexOf("audio", StringComparison.OrdinalIgnoreCase) >= 0 ? url : null;
                }
            }
            catch (WebException) { return null; }
            catch (NotSupportedException) { return null; }
        }

        private bool EnsureAudio()
        {
            if (audio.Ready) return true;
            bool ok = audio.Create();
            if (ok) audio.Volume = volumeBar != null ? volumeBar.Value : 70;
            return ok;
        }

        private void PauseMusic()
        {
            if (!audio.Ready) { musicStatus.Text = "还没在播放"; return; }
            audio.Pause();
            musicPaused = true;
            musicStatus.Text = "已暂停";
        }

        private void ResumeMusic()
        {
            if (!audio.Ready || songIndex < 0) { if (songIndex >= 0) PlayAt(songIndex); else musicStatus.Text = "先搜索并双击一首"; return; }
            if (musicPaused) { audio.Resume(); musicPaused = false; musicStatus.Text = "继续播放"; }
            else PlayAt(songIndex);
        }

        private void StopMusic()
        {
            if (audio.Ready) audio.Stop();
            musicPaused = false;
            if (nowPlaying != null) nowPlaying.Text = "未在播放";
            if (nowArtist != null) nowArtist.Text = "";
            if (coverArt != null && !coverArt.IsDisposed) coverArt.Art = null;
            if (lyricView != null && !lyricView.IsDisposed) lyricView.Clear();
            if (progressLabel != null) progressLabel.Text = "00:00 / 00:00";
            if (musicStatus != null) musicStatus.Text = "已停止";
        }

        private void NextSong()
        {
            if (songs.Count == 0) { musicStatus.Text = "先搜索歌曲"; return; }
            int next = songIndex + 1;
            if (next >= songs.Count) next = 0;
            songList.SelectedIndex = next;
            PlayAt(next);
        }

        private void MusicTick(object sender, EventArgs e)
        {
            if (progressLabel == null || !audio.Ready) return;
            double position = audio.Position;
            double duration = audio.Duration;
            int ps = (int)Math.Floor(position);
            int ds = (int)Math.Floor(duration);
            progressLabel.Text = string.Format("{0:00}:{1:00} / {2:00}:{3:00}", ps / 60, ps % 60, ds / 60, ds % 60);
            if (lyricView != null && !lyricView.IsDisposed) lyricView.Seek(position);
        }

        

        private void LoadLyric(Song song)
        {
            if (lyricView == null || lyricView.IsDisposed) return;
            lyricView.Clear();
            if (song == null || song.Id <= 0) return;
            long id = song.Id;
            Task.Run(delegate
            {
                List<LyricView.Line> lines = FetchLyric(id);
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (lyricView == null || lyricView.IsDisposed) return;
                        lyricView.SetLines(lines);
                    }));
                }
                catch (InvalidOperationException) { }
            });
        }

        private static List<LyricView.Line> FetchLyric(long id)
        {
            List<LyricView.Line> lines = new List<LyricView.Line>();
            try
            {
                string url = "https://music.163.com/api/song/lyric?id="
                    + id.ToString(CultureInfo.InvariantCulture) + "&lv=1&kv=1&tv=-1";
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64)";
                request.Referer = "https://music.163.com";
                request.Timeout = 10000;
                request.ReadWriteTimeout = 10000;
                string json;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8))
                    json = reader.ReadToEnd();
                JavaScriptSerializer serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                Dictionary<string, object> root = serializer.Deserialize<Dictionary<string, object>>(json);
                object rawLrc;
                if (root == null || !root.TryGetValue("lrc", out rawLrc) || rawLrc == null) return lines;
                Dictionary<string, object> lrc = rawLrc as Dictionary<string, object>;
                if (lrc == null) return lines;
                object rawLyric;
                if (!lrc.TryGetValue("lyric", out rawLyric) || rawLyric == null) return lines;
                lines = ParseLrc(Convert.ToString(rawLyric));
            }
            catch (Exception) { }
            return lines;
        }

        private static List<LyricView.Line> ParseLrc(string text)
        {
            List<LyricView.Line> parsed = new List<LyricView.Line>();
            if (string.IsNullOrEmpty(text)) return parsed;
            foreach (string raw in text.Replace("\r", "").Split('\n'))
            {
                string line = raw.Trim();
                if (line.Length < 6 || line[0] != '[') continue;
                int close = line.IndexOf(']');
                if (close < 5) continue;
                string stamp = line.Substring(1, close - 1);
                string[] parts = stamp.Split(':');
                if (parts.Length != 2) continue;
                double minutes, seconds;
                if (!double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out minutes)) continue;
                if (!double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out seconds)) continue;
                LyricView.Line entry = new LyricView.Line();
                entry.Time = minutes * 60.0 + seconds;
                entry.Text = line.Substring(close + 1).Trim();
                parsed.Add(entry);
            }
            parsed.Sort(delegate (LyricView.Line a, LyricView.Line b) { return a.Time.CompareTo(b.Time); });
            
            List<LyricView.Line> result = new List<LyricView.Line>();
            bool seenText = false;
            foreach (LyricView.Line entry in parsed)
            {
                if (!seenText && entry.Text.Length == 0) continue;
                if (entry.Text.Length > 0) seenText = true;
                result.Add(entry);
            }
            return result;
        }

        

        private void BootEffects(object sender, EventArgs e)
        {
            bootTimer.Stop();
            if (!autoFx.Checked) return;
            if (!snow.Checked) snow.Checked = true;
            else if (Snow.Flakes.Count == 0) Snow.Reset(ClientSize.Width, ClientSize.Height);
            if (startSongBox != null) startSong = (startSongBox.Text ?? "").Trim();
            StartSongByName(startSong);
        }

        private void StartSongByName(string keyword)
        {
            keyword = (keyword ?? "").Trim();
            if (keyword.Length == 0) return;
            if (musicStatus != null) musicStatus.Text = "正在准备《" + keyword + "》…";
            Task.Run(delegate
            {
                List<Song> list = null;
                string error = null;
                try { list = SearchNetease(keyword); }
                catch (Exception ex) { error = ex.Message; }
                try
                {
                    BeginInvoke(new Action(delegate
                    {
                        if (error != null)
                        {
                            if (musicStatus != null) musicStatus.Text = "自动播放失败：" + error;
                            return;
                        }
                        if (list == null || list.Count == 0)
                        {
                            if (musicStatus != null) musicStatus.Text = "没搜到《" + keyword + "》";
                            return;
                        }
                        songs = list;
                        songList.Items.Clear();
                        foreach (Song item in songs) songList.Items.Add(item.Display);
                        int pick = 0;
                        for (int i = 0; i < songs.Count; i++)
                        {
                            if (songs[i].Name != null && songs[i].Name.Contains(keyword)) { pick = i; break; }
                        }
                        songList.SelectedIndex = pick;
                        PlayAt(pick);
                    }));
                }
                catch (InvalidOperationException) { }
            });
        }

        private void OpenInClient()
        {
            if (songIndex < 0 || songIndex >= songs.Count) { musicStatus.Text = "先选一首"; return; }
            long id = songs[songIndex].Id;
            try
            {
                Process.Start(new ProcessStartInfo("orpheus://song/" + id.ToString(CultureInfo.InvariantCulture)) { UseShellExecute = true });
                musicStatus.Text = "已交给网易云客户端";
            }
            catch (Exception)
            {
                try
                {
                    Process.Start(new ProcessStartInfo("https://music.163.com/song?id=" + id.ToString(CultureInfo.InvariantCulture)) { UseShellExecute = true });
                    musicStatus.Text = "已在浏览器打开";
                }
                catch (Exception ex) { musicStatus.Text = "打开失败：" + ex.Message; }
            }
        }

        
        
        

        private void AttachHover(Control control)
        {
            Button button = control as Button;
            if (button == null) return;
            button.FlatAppearance.MouseOverBackColor = Theme.Lighten(button.BackColor, 16);
        }

        private void FadeTick(object sender, EventArgs e)
        {
            if (Opacity >= 1.0)
            {
                Opacity = 1.0;
                fadeTimer.Stop();
                return;
            }
            Opacity = Math.Min(1.0, Opacity + 0.09);
        }

        private void Note(string message)
        {
            if (previewTip != null && pageIndex == 2) previewTip.Text = message;
            toast.Text = message;
            toastTimer.Stop();
            toastTimer.Start();
        }

        private void ToastRestore(object sender, EventArgs e)
        {
            toastTimer.Stop();
 
            toast.Text = " github搜索《永恒》";
        }
    }

    
    
    
    
    internal sealed class SlideOverlayForm : Form
    {
        [StructLayout(LayoutKind.Sequential)] private struct POINT { internal int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct SIZE { internal int CX, CY; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BLENDFUNCTION { internal byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            internal int Size, Width, Height;
            internal short Planes, BitCount;
            internal int Compression, SizeImage, XPelsPerMeter, YPelsPerMeter, ClrUsed, ClrImportant;
        }

        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDc);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr after, int x, int y, int cx, int cy, uint flags);
        [DllImport("user32.dll")]
        private static extern bool UpdateLayeredWindow(IntPtr hWnd, IntPtr dstDc, ref POINT dst, ref SIZE size,
            IntPtr srcDc, ref POINT src, int colorKey, ref BLENDFUNCTION blend, int flags);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDc);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hDc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDc, IntPtr hObject);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateDIBSection(IntPtr hDc, ref BITMAPINFOHEADER header, int usage, out IntPtr bits, IntPtr section, int offset);
        [DllImport("kernel32.dll", EntryPoint = "RtlZeroMemory")] private static extern void RtlZeroMemory(IntPtr dest, IntPtr length);
        [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint ms);
        [DllImport("winmm.dll")] private static extern uint timeEndPeriod(uint ms);

        private const double FrameMs = 1000.0 / 120.0;
        private const double FrameLead = 0.30;

        private Bitmap from, to;
        private double durationMs;
        private Action done;
        private Thread pump;
        private volatile bool running;
        private readonly Stopwatch clock = new Stopwatch();
        private IntPtr hwnd, dib, bits, oldDib, memoryDc;
        private int w, h;
        private int frameCount;

        internal SlideOverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = Color.Black;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020 | 0x00080000 | 0x00000080 | 0x08000000;
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        internal void Play(Bitmap oldPage, Bitmap newPage, double ms, Action finished, Rectangle bounds)
        {
            from = oldPage;
            to = newPage;
            durationMs = ms;
            done = finished;
            Bounds = bounds;
            w = bounds.Width;
            h = bounds.Height;
            frameCount = 0;
            clock.Restart();
            if (!Visible) Show();
            hwnd = Handle;
            Render(0.0);
            running = true;
            pump = new Thread(Loop);
            pump.IsBackground = true;
            pump.Priority = ThreadPriority.AboveNormal;
            pump.Start();
        }

        private void Loop()
        {
            timeBeginPeriod(1);
            try
            {
                double next = 0.0, lastT = -1;
                while (running)
                {
                    double t = clock.Elapsed.TotalMilliseconds;
                    if (t >= next)
                    {
                        Render(t);
                        next += FrameMs - FrameLead;
                        if (lastT >= 0)
                        {
                            double err = (t - lastT) - (FrameMs - FrameLead);
                            if (err > 0) next -= Math.Min(err * 0.9, 3.0);
                        }
                        lastT = t;
                        if (next < t) next = t + FrameMs * 0.5;
                    }
                    else
                    {
                        double remain = next - t;
                        if (remain > 5.0) Thread.Sleep((int)(remain - 4.0));
                        else Thread.SpinWait(600);
                    }
                }
            }
            finally { timeEndPeriod(1); }
        }

        private void Render(double t)
        {
            if (w <= 0 || h <= 0) return;
            EnsureSurface();
            if (dib == IntPtr.Zero) return;
            double k = durationMs <= 1 ? 1.0 : Math.Min(1.0, t / durationMs);
            double eased = 1.0 - Math.Pow(1.0 - k, 3.0);
            int offset = (int)Math.Round(eased * w);

            RtlZeroMemory(bits, new IntPtr((long)w * h * 4));
            using (Graphics g = Graphics.FromHdc(memoryDc))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.HighSpeed;
                
                
                int leftW = w - offset;
                if (leftW < 0) leftW = 0;
                if (from != null && leftW > 0)
                    g.DrawImage(from, new Rectangle(0, 0, leftW, h), new Rectangle(offset, 0, leftW, h), GraphicsUnit.Pixel);
                if (to != null && offset > 0)
                    g.DrawImage(to, new Rectangle(leftW, 0, offset, h), new Rectangle(0, 0, offset, h), GraphicsUnit.Pixel);
            }
            Push();

            if (k >= 1.0)
            {
                running = false;
                try
                {
                    string line = string.Format(CultureInfo.InvariantCulture,
                        "[{0:yyyy-MM-dd HH:mm:ss}] slide frames={1} ms={2:0} fps={3:0.0}\r\n",
                        DateTime.Now, frameCount, clock.Elapsed.TotalMilliseconds, frameCount * 1000.0 / Math.Max(1.0, clock.Elapsed.TotalMilliseconds));
                    File.AppendAllText(Path.Combine(Application.StartupPath, "island_boot.log"), line, Encoding.UTF8);
                }
                catch (Exception) { }
                Action finished = done;
                done = null;
                if (finished != null)
                {
                    try { finished(); }
                    catch (Exception) { }
                }
            }
        }

        private void EnsureSurface()
        {
            if (dib != IntPtr.Zero) return;
            IntPtr screenDc = GetDC(IntPtr.Zero);
            memoryDc = CreateCompatibleDC(screenDc);
            ReleaseDC(IntPtr.Zero, screenDc);
            BITMAPINFOHEADER info = new BITMAPINFOHEADER();
            info.Size = Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            info.Width = w;
            info.Height = -h;
            info.Planes = 1;
            info.BitCount = 32;
            dib = CreateDIBSection(memoryDc, ref info, 0, out bits, IntPtr.Zero, 0);
            if (dib != IntPtr.Zero) oldDib = SelectObject(memoryDc, dib);
        }

        private void Push()
        {
            if (hwnd == IntPtr.Zero) return;
            POINT dst = new POINT();
            dst.X = Left;
            dst.Y = Top;
            SIZE size = new SIZE();
            size.CX = w;
            size.CY = h;
            POINT src = new POINT();
            BLENDFUNCTION blend = new BLENDFUNCTION();
            blend.SourceConstantAlpha = 255;
            blend.AlphaFormat = 1;
            UpdateLayeredWindow(hwnd, IntPtr.Zero, ref dst, ref size, memoryDc, ref src, 0, ref blend, 2);
            
            
            if (frameCount == 0)
                SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
            frameCount++;
        }

        internal void StopNow()
        {
            running = false;
            if (dib != IntPtr.Zero)
            {
                if (oldDib != IntPtr.Zero) SelectObject(memoryDc, oldDib);
                DeleteObject(dib);
                dib = IntPtr.Zero;
                bits = IntPtr.Zero;
            }
            if (memoryDc != IntPtr.Zero) { DeleteDC(memoryDc); memoryDc = IntPtr.Zero; }
        }
    }

    
    
    
    
    
    
    
    internal sealed class IslandBootForm : Form
    {
        [StructLayout(LayoutKind.Sequential)] private struct POINT { internal int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct SIZE { internal int CX, CY; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BLENDFUNCTION { internal byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat; }
        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            internal int Size, Width, Height;
            internal short Planes, BitCount;
            internal int Compression, SizeImage, XPelsPerMeter, YPelsPerMeter, ClrUsed, ClrImportant;
        }

        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDc);
        [DllImport("user32.dll")]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst,
            ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDc);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hDc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDc, IntPtr hObject);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateDIBSection(IntPtr hDc, ref BITMAPINFOHEADER info, uint usage,
            out IntPtr bits, IntPtr section, uint offset);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        private static extern void CopyMemory(IntPtr destination, IntPtr source, uint length);
        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);

        
        private const double TAppear = 200.0;      
        private const double TGrow = 460.0;        
        private const double TExpand = 940.0;      
        private const double TExpandEnd = 1640.0;  
        private const double TFadeEnd = 1900.0;    
        private const double TIdle = 2280.0;       
        private const double TCloseHold = 150.0;   
        private const double TCloseShrink = 780.0; 
        private const double TCloseEnd = 1120.0;   
        private const float PillH = 40f;
        private const float PillMaxW = 292f;
        private const float IdleW = 240f;

        
        
        
        
        private const double FrameMs = 1000.0 / 120.0;
        private const double FrameLead = 0.30;
        private const double IdleFrameMs = 45.0;   

        private readonly Stopwatch clock = new Stopwatch();
        private Rectangle canvasRect = new Rectangle(0, 0, 1120, 990);
        private Rectangle pillRect = new Rectangle(400, 8, 292, 40);
        private Rectangle panelRect = new Rectangle(0, 32, 1120, 950);
        private string title = "永恒";
        private Bitmap canvas;
        private Bitmap cardArt, wordArt;
        private Bitmap closeShot;
        private IntPtr memoryDc, dib, oldDib, bits;
        private IntPtr hwnd;
        private Thread pump;
        private volatile bool pumpOn;
        private int frames;
        private int originX, originY;
        private bool revealed, readyLogged;
        private bool closing;
        private Action closeDone;

        internal event Action<double> Reveal;

        internal IslandBootForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.Black;
            DoubleBuffered = true;
        }

        
        internal void Configure(Rectangle panelBounds, string name)
        {
            title = name;
            Rectangle screen = Screen.PrimaryScreen.Bounds;
            float pillW = PillMaxW;
            int pillX = (int)Math.Round(screen.Left + screen.Width / 2f - pillW / 2f);
            int pillY = screen.Top + 8;
            pillRect = new Rectangle(pillX, pillY, (int)pillW, (int)PillH);
            canvasRect = Rectangle.Union(panelBounds, pillRect);
            panelRect = new Rectangle(panelBounds.X - canvasRect.X, panelBounds.Y - canvasRect.Y,
                panelBounds.Width, panelBounds.Height);
            pillRect = new Rectangle(pillRect.X - canvasRect.X, pillRect.Y - canvasRect.Y,
                pillRect.Width, pillRect.Height);
            
            EnsureArt();
        }

        internal void StayOnTop()
        {
            if (IsDisposed || !IsHandleCreated) return;
            SetWindowPos(Handle, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020    
                    | 0x00080000            
                    | 0x00000080            
                    | 0x08000000;           
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Bounds = canvasRect;
            originX = canvasRect.X;
            originY = canvasRect.Y;
            hwnd = Handle;
            clock.Start();
            Render(0.0);
            StartPump();
        }

        
        
        
        
        
        private Graphics BeginFrame(Rectangle card)
        {
            EnsurePushSurface(canvasRect.Width, canvasRect.Height);
            if (dib == IntPtr.Zero || bits == IntPtr.Zero || memoryDc == IntPtr.Zero) return null;
            int rowBytes = card.Width * 4;
            int pitch = canvasRect.Width * 4;
            long baseAddr = bits.ToInt64();
            for (int y = 0; y < card.Height; y++)
                RtlZeroMemory(new IntPtr(baseAddr + (long)y * pitch), new IntPtr(rowBytes));
            Graphics g = Graphics.FromHdc(memoryDc);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            return g;
        }

        
        
        private int pushW, pushH;
        private void EnsurePushSurface(int w, int h)
        {
            if (w == pushW && h == pushH && dib != IntPtr.Zero) return;
            if (memoryDc == IntPtr.Zero)
            {
                IntPtr screenDc = GetDC(IntPtr.Zero);
                memoryDc = CreateCompatibleDC(screenDc);
                ReleaseDC(IntPtr.Zero, screenDc);
            }
            if (dib != IntPtr.Zero)
            {
                if (oldDib != IntPtr.Zero) { SelectObject(memoryDc, oldDib); oldDib = IntPtr.Zero; }
                DeleteObject(dib);
                dib = IntPtr.Zero;
                bits = IntPtr.Zero;
            }
            BITMAPINFOHEADER info = new BITMAPINFOHEADER();
            info.Size = Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            info.Width = w;
            info.Height = -h;   
            info.Planes = 1;
            info.BitCount = 32;
            info.Compression = 0;
            dib = CreateDIBSection(memoryDc, ref info, 0, out bits, IntPtr.Zero, 0);
            if (dib != IntPtr.Zero) oldDib = SelectObject(memoryDc, dib);
            pushW = w;
            pushH = h;
        }

        [DllImport("kernel32.dll", EntryPoint = "RtlZeroMemory")]
        private static extern void RtlZeroMemory(IntPtr dest, IntPtr length);

        [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint ms);
        [DllImport("winmm.dll")] private static extern uint timeEndPeriod(uint ms);

        
        
        private void StartPump()
        {
            if (pumpOn || hwnd == IntPtr.Zero) return;
            pumpOn = true;
            pump = new Thread(PumpLoop);
            pump.IsBackground = true;
            pump.Priority = ThreadPriority.AboveNormal;
            pump.Name = "island-pump";
            pump.Start();
        }

        private void PumpLoop()
        {
            timeBeginPeriod(1);
            try
            {
                double next = clock.Elapsed.TotalMilliseconds;
                while (pumpOn && !IsDisposed)
                {
                    if (rewind)
                    {
                        rewind = false;
                        next = clock.Elapsed.TotalMilliseconds;
                        lastFrameT = -1;
                    }
                    double t = clock.Elapsed.TotalMilliseconds;
                    if (t >= next)
                    {
                        long t0 = Stopwatch.GetTimestamp();
                        if (prevRenderT > 0) { gapTicks += t0 - prevRenderT; gapN++; }
                        prevRenderT = t0;
                        try { Render(t); }
                        catch (Exception) { }
                        long t1 = Stopwatch.GetTimestamp();
                        costTicks += t1 - t0;
                        costN++;
                        pushTicks += lastPushTicks;
                        pushN++;
                        lastPushTicks = 0;
                        double step = t >= TIdle && !closing ? IdleFrameMs : FrameMs - FrameLead;
                        next += step;
                        
                        
                        
                        if (lastFrameT >= 0)
                        {
                            double gapMs = t - lastFrameT;
                            double err = gapMs - step;
                            if (err > 0) next -= Math.Min(err * 0.9, 3.0);
                        }
                        lastFrameT = t;
                        if (next < t) next = t + step * 0.5;   
                    }
                    else
                    {
                        
                        
                        
                        
                        
                        double remain = next - t;
                        if (remain > 5.0) Thread.Sleep((int)(remain - 4.0));
                        else Thread.SpinWait(600);
                    }
                }
            }
            finally
            {
                timeEndPeriod(1);
            }
        }

        private static double Clamp01(double value)
        {
            return value < 0 ? 0 : (value > 1 ? 1 : value);
        }

        private static double EaseOut(double k)
        {
            k = Clamp01(k);
            return 1.0 - Math.Pow(1.0 - k, 3.0);
        }

        private static double EaseInOut(double k)
        {
            k = Clamp01(k);
            return k < 0.5 ? 4 * k * k * k : 1 - Math.Pow(-2 * k + 2, 3) / 2;
        }

        private static double Mix(double from, double to, double k)
        {
            return from + (to - from) * k;
        }

        private static Rectangle Lerp(Rectangle from, Rectangle to, double k)
        {
            return new Rectangle(
                (int)Math.Round(Mix(from.X, to.X, k)),
                (int)Math.Round(Mix(from.Y, to.Y, k)),
                (int)Math.Round(Mix(from.Width, to.Width, k)),
                (int)Math.Round(Mix(from.Height, to.Height, k)));
        }

        private void Render(double t)
        {
            if (closing) { RenderClose(t); return; }
            RenderBoot(t);
        }

        private void RenderBoot(double t)
        {
            Rectangle card;
            float radius;
            float body;
            double content;
            double progress;
            string status;
            bool bigArt = false;
            fadeAlpha = 255;

            if (t < TExpand)
            {
                
                double pop = t < TAppear ? 0.78 + 0.22 * EaseOut(t / TAppear) : 1.0;
                double grow = t < TAppear ? 0.0 : EaseOut((t - TAppear) / (TGrow - TAppear));
                float w = (float)((IdleW + (PillMaxW - IdleW) * grow) * pop);
                float h = (float)(PillH * pop);
                card = new Rectangle(
                    (int)Math.Round(pillRect.X + pillRect.Width / 2f - w / 2f),
                    (int)Math.Round(pillRect.Y + (PillH - h) / 2f),
                    (int)Math.Round(w), (int)Math.Round(h));
                radius = card.Height / 2f;
                body = (float)Math.Min(1.0, t / 170.0);
                content = Clamp01((t - 130.0) / 200.0);
                progress = Clamp01((t - 300.0) / (TExpand - 400.0));
                status = "正在启动";
            }
            else if (t < TExpandEnd)
            {
                
                double k = EaseInOut((t - TExpand) / (TExpandEnd - TExpand));
                card = Lerp(pillRect, panelRect, k);
                radius = (float)Mix(pillRect.Height / 2.0, 28.0, k);
                body = 1f;
                content = 1.0 - Clamp01((t - TExpand) / 170.0);
                progress = 1.0 - Clamp01((t - TExpand) / 120.0);
                status = "正在展开";
                bigArt = true;
            }
            else if (t < TFadeEnd)
            {
                
                
                
                double k = EaseInOut((t - TExpandEnd) / (TFadeEnd - TExpandEnd));
                card = panelRect;
                radius = 28f;
                body = (float)(1.0 - k);
                fadeAlpha = (int)Math.Round(255 * body);
                body = 1f;
                content = 0;
                progress = 0;
                status = "";
                bigArt = true;
            }
            else
            {
                
                double k = EaseInOut((t - TFadeEnd) / (TIdle - TFadeEnd));
                float w = (float)Mix(PillMaxW, IdleW, k);
                card = new Rectangle(
                    (int)Math.Round(pillRect.X + pillRect.Width / 2f - w / 2f),
                    pillRect.Y, (int)Math.Round(w), (int)PillH);
                radius = PillH / 2f;
                body = (float)Math.Min(1.0, k * 1.6);
                content = 1.0;
                progress = 0;
                status = "已就绪";
            }

            if (card.Width < 2) card.Width = 2;
            if (card.Height < 2) card.Height = 2;

            
            if (!revealed && t >= TExpandEnd - 20.0)
            {
                revealed = true;
                Action<double> handler = Reveal;
                if (handler != null) handler(1.0);
            }

            if (midMs <= 0 && t >= 1000.0)
            {
                midMs = t;
                midFrames = frames;
            }

            if (!readyLogged && t >= TIdle)
            {
                readyLogged = true;
                LogRate("island ready", TIdle);
                if (midMs > 0 && TIdle - midMs > 100)
                {
                    LogRate(string.Format(CultureInfo.InvariantCulture, "island steady(from {0:0}ms)", midMs),
                        TIdle - midMs, frames - midFrames);
                }
            }

            Graphics g = BeginFrame(card);
            if (g == null) return;
            using (g)
            {
                if (bigArt)
                {
                    
                    
                    EnsureArt();
                    g.InterpolationMode = InterpolationMode.NearestNeighbor;
                    Rectangle dest = new Rectangle(0, 0, card.Width, card.Height);
                    if (body >= 0.999) g.DrawImage(cardArt, dest);
                    else DrawImageAlpha(g, cardArt, dest, body);
                    double word = Clamp01((card.Width - 420.0) / 240.0) * body;
                    if (word > 0.02) DrawImageAlpha(g, wordArt, dest, word);
                }
                else
                {
                    DrawCard(g, new Rectangle(0, 0, card.Width, card.Height), radius, body, content, progress, t, status);
                }
            }
            Push(card);
        }

        
        private void RenderClose(double t)
        {
            Rectangle card;
            float radius;
            double alpha;
            fadeAlpha = 255;

            if (t < TCloseHold)
            {
                closeHoldN++;
                card = panelRect;
                radius = 28f;
                alpha = 1.0;
            }
            else if (t < TCloseShrink)
            {
                closeShrinkN++;
                double k = EaseInOut((t - TCloseHold) / (TCloseShrink - TCloseHold));
                card = Lerp(panelRect, pillRect, k);
                radius = (float)Mix(28.0, pillRect.Height / 2.0, k);
                alpha = 1.0;
            }
            else if (t < TCloseEnd)
            {
                closeFadeN++;
                double k = EaseInOut((t - TCloseShrink) / (TCloseEnd - TCloseShrink));
                float w = (float)Mix(PillMaxW, IdleW * 0.55, k);
                card = new Rectangle(
                    (int)Math.Round(pillRect.X + pillRect.Width / 2f - w / 2f),
                    pillRect.Y, (int)Math.Round(w), (int)PillH);
                radius = PillH / 2f;
                alpha = 1.0 - k;
                if (alpha < 0.02) alpha = 0.0;
            }
            else
            {
                FinishClose();
                return;
            }

            if (card.Width < 2) card.Width = 2;
            if (card.Height < 2) card.Height = 2;

            Graphics g = BeginFrame(card);
            if (g == null) return;
            using (g)
            {
                g.InterpolationMode = InterpolationMode.Bilinear;
                Rectangle dest = new Rectangle(0, 0, card.Width, card.Height);
                if (closeBaked != null || closeShot != null)
                {
                    
                    DrawImageAlpha(g, PickMip(card.Width), dest, alpha);
                }
                else
                {
                    int round = (int)Math.Round(radius);
                    if (round > (card.Height - 1) / 2) round = (card.Height - 1) / 2;
                    if (round < 1) round = 1;
                    using (GraphicsPath path = Liquid.Round(dest, round))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(255 * alpha), 16, 14, 20)))
                        g.FillPath(brush, path);
                }
            }
            Push(card);
        }

        private void FinishClose()
        {
            if (!pumpOn) return;
            pumpOn = false;
            LogRate(string.Format(CultureInfo.InvariantCulture, "island close(hold={0} shrink={1} fade={2})",
                closeHoldN, closeShrinkN, closeFadeN), clock.Elapsed.TotalMilliseconds);
            Action done = closeDone;
            closeDone = null;
            if (done != null)
            {
                try { done(); }
                catch (Exception) { }
            }
        }

        private long costTicks, pushTicks, lastPushTicks, lastTopTicks;
        private long gapTicks, prevRenderT;
        private int gapN;
        private int fadeAlpha = 255;   
        private volatile bool rewind;  
        private double lastFrameT = -1;
        private int closeHoldN, closeShrinkN, closeFadeN;
        private int costN, pushN;
        private double midMs;
        private int midFrames;

        private void LogRate(string tag, double ms)
        {
            LogRate(tag, ms, frames);
        }

        private void LogRate(string tag, double ms, int count)
        {
            try
            {
                double use = Math.Max(1.0, ms);
                double costAvg = costN > 0 ? costTicks * 1000.0 / Stopwatch.Frequency / costN : 0;
                double pushAvg = pushN > 0 ? pushTicks * 1000.0 / Stopwatch.Frequency / pushN : 0;
                double gapAvg = gapN > 0 ? gapTicks * 1000.0 / Stopwatch.Frequency / gapN : 0;
                string line = string.Format(CultureInfo.InvariantCulture,
                    "[{0:yyyy-MM-dd HH:mm:ss}] {1} frames={2} ms={3:0} fps={4:0.0} cost={5:0.00}ms push={6:0.00}ms gap={7:0.00}ms\r\n",
                    DateTime.Now, tag, count, use, count * 1000.0 / use, costAvg, pushAvg, gapAvg);
                File.AppendAllText(Path.Combine(Application.StartupPath, "island_boot.log"), line, Encoding.UTF8);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        private static void DrawImageAlpha(Graphics g, Bitmap source, Rectangle dest, double alpha)
        {
            if (alpha <= 0.002) return;
            if (alpha >= 0.998) { g.DrawImage(source, dest); return; }
            ColorMatrix matrix = new ColorMatrix();
            matrix.Matrix33 = (float)alpha;
            using (ImageAttributes attributes = new ImageAttributes())
            {
                attributes.SetColorMatrix(matrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(source, dest, 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
            }
        }

        
        private void EnsureArt()
        {
            int w = panelRect.Width;
            int h = panelRect.Height;
            if (w <= 0 || h <= 0) return;
            if (cardArt != null && cardArt.Width == w && cardArt.Height == h) return;
            if (cardArt != null) { cardArt.Dispose(); cardArt = null; }
            if (wordArt != null) { wordArt.Dispose(); wordArt = null; }

            cardArt = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(cardArt))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                Rectangle outer = new Rectangle(0, 0, w - 1, h - 1);
                using (GraphicsPath path = Liquid.Round(outer, 28))
                {
                    using (LinearGradientBrush fill = new LinearGradientBrush(
                        new Rectangle(0, 0, w, h), Color.FromArgb(255, 30, 28, 36), Color.FromArgb(255, 8, 8, 11),
                        LinearGradientMode.Vertical))
                        g.FillPath(fill, path);
                    using (Pen rim = new Pen(Color.FromArgb(40, 255, 255, 255), 1.4f))
                        g.DrawPath(rim, path);
                    using (Pen pink = new Pen(Color.FromArgb(56, Theme.Accent), 1f))
                        g.DrawPath(pink, Liquid.Round(new Rectangle(1, 1, w - 3, h - 3), 27));
                }
            }

            wordArt = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(wordArt))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                using (Font font = new Font("Microsoft YaHei UI", 26F, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    g.DrawString(title, font, brush, new RectangleF(0f, 0f, w, h), format);
                }
                using (Font font = new Font("Microsoft YaHei UI", 9F))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(130, 214, 210, 222)))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Center;
                    format.LineAlignment = StringAlignment.Center;
                    g.DrawString("正在展开面板", font, brush, new RectangleF(0f, h / 2f + 26f, w, 30f), format);
                }
            }
        }

        
        internal void PlayClose(Bitmap shot, Action done)
        {
            closeShot = shot;
            BuildMips(shot);
            closeDone = done;
            closing = true;
            revealed = true;
            frames = 0;
            closeHoldN = 0;
            closeShrinkN = 0;
            closeFadeN = 0;
            clock.Restart();
            rewind = true;
            StartPump();
        }

        
        
        
        
        private Bitmap[] closeMips;
        private Bitmap closeBaked;   
        private void BuildMips(Bitmap shot)
        {
            if (closeMips != null) { foreach (Bitmap b in closeMips) if (b != null) b.Dispose(); }
            if (closeBaked != null) { closeBaked.Dispose(); closeBaked = null; }
            closeMips = null;
            if (shot == null) return;
            List<Bitmap> list = new List<Bitmap>();
            try
            {
                closeBaked = new Bitmap(shot.Width, shot.Height, PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(closeBaked))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = Liquid.Round(new Rectangle(0, 0, shot.Width - 1, shot.Height - 1), 28))
                    {
                        g.SetClip(path);
                        g.DrawImage(shot, new Rectangle(0, 0, shot.Width, shot.Height));
                    }
                }
                Bitmap cur = closeBaked;
                for (int i = 0; i < 3; i++)
                {
                    int w = cur.Width / 2, h = cur.Height / 2;
                    if (w < 240 || h < 160) break;
                    Bitmap half = new Bitmap(w, h, PixelFormat.Format32bppPArgb);
                    using (Graphics g = Graphics.FromImage(half))
                    {
                        g.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.DrawImage(cur, new Rectangle(0, 0, w, h));
                    }
                    list.Add(half);
                    cur = half;
                }
            }
            catch (Exception) { }
            closeMips = list.ToArray();
        }

        private Bitmap PickMip(int targetWidth)
        {
            Bitmap root = closeBaked != null ? closeBaked : closeShot;
            if (closeMips == null || closeMips.Length == 0) return root;
            Bitmap best = root;
            for (int i = closeMips.Length - 1; i >= 0; i--)
            {
                if (closeMips[i] != null && closeMips[i].Width >= targetWidth)
                {
                    best = closeMips[i];
                    break;
                }
            }
            return best;
        }

        private void DrawCard(Graphics g, Rectangle card, float radius, float body, double content, double progress, double t, string status)
        {
            int w = card.Width;
            int h = card.Height;
            int alpha = (int)Math.Round(255 * body);
            if (alpha <= 0) return;
            Rectangle outer = new Rectangle(0, 0, w - 1, h - 1);
            int round = (int)Math.Round(radius);
            if (round > (h - 1) / 2) round = (h - 1) / 2;
            if (round < 1) round = 1;

            using (GraphicsPath path = Liquid.Round(outer, round))
            {
                
                using (LinearGradientBrush fill = new LinearGradientBrush(
                    new Rectangle(0, 0, w, Math.Max(1, h)),
                    Color.FromArgb(alpha, 30, 28, 36), Color.FromArgb(alpha, 8, 8, 11), LinearGradientMode.Vertical))
                    g.FillPath(fill, path);
                using (Pen rim = new Pen(Color.FromArgb((int)(alpha * 0.16), 255, 255, 255), 1.4f))
                    g.DrawPath(rim, path);
                using (Pen pink = new Pen(Color.FromArgb((int)(alpha * 0.22), Theme.Accent), 1f))
                {
                    Rectangle inner = new Rectangle(1, 1, w - 3, h - 3);
                    int innerRound = round > 1 ? round - 1 : 1;
                    if (innerRound > (h - 3) / 2) innerRound = Math.Max(1, (h - 3) / 2);
                    using (GraphicsPath inside = Liquid.Round(inner, innerRound))
                        g.DrawPath(pink, inside);
                }
            }

            
            
            if (w > 420)
            {
                double word = Clamp01((w - 420) / 240.0) * body;
                if (word > 0.02)
                {
                    using (Font font = new Font("Microsoft YaHei UI", 26F, FontStyle.Bold))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(200 * word), 255, 255, 255)))
                    using (StringFormat format = new StringFormat())
                    {
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Center;
                        g.DrawString(title, font, brush, new RectangleF(0f, 0f, w, h), format);
                    }
                    using (Font font = new Font("Microsoft YaHei UI", 9F))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(120 * word), 214, 210, 222)))
                    using (StringFormat format = new StringFormat())
                    {
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Center;
                        g.DrawString("正在展开面板", font, brush, new RectangleF(0f, h / 2f + 26f, w, 30f), format);
                    }
                }
            }

            if (content <= 0.01 || w < 100 || h > 62) return;

            int ink = (int)Math.Round(255 * content);
            int pad = Math.Max(14, Math.Min(22, w / 14));
            float mid = h / 2f;
            float pulse = (float)(0.55 + 0.45 * Math.Sin(t / 150.0));
            float dotR = Math.Max(3.0f, Math.Min(5.0f, h * 0.11f));
            float dotX = pad + dotR;

            using (SolidBrush halo = new SolidBrush(Color.FromArgb((int)(64 * content * pulse), Theme.Accent)))
                g.FillEllipse(halo, dotX - dotR * 2.1f, mid - dotR * 2.1f, dotR * 4.2f, dotR * 4.2f);
            using (SolidBrush dot = new SolidBrush(Color.FromArgb(ink, Theme.Accent)))
                g.FillEllipse(dot, dotX - dotR, mid - dotR, dotR * 2, dotR * 2);

            float textX = dotX + dotR + 9f;
            using (Font font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.FromArgb(ink, 255, 255, 255)))
            using (StringFormat format = new StringFormat())
            {
                format.LineAlignment = StringAlignment.Center;
                format.FormatFlags = StringFormatFlags.NoWrap;
                g.DrawString(title, font, brush, new RectangleF(textX, 0f, Math.Max(10f, w - textX - pad), h), format);
            }

            if (w > 230 && status.Length > 0)
            {
                using (Font font = new Font("Microsoft YaHei UI", 8.5F))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(168 * content), 206, 203, 216)))
                using (StringFormat format = new StringFormat())
                {
                    format.Alignment = StringAlignment.Far;
                    format.LineAlignment = StringAlignment.Center;
                    g.DrawString(status, font, brush, new RectangleF(pad, 0f, w - pad * 2, h - 10f), format);
                }
            }

            if (progress > 0.001)
            {
                float barW = w - pad * 2f;
                int barY = h - 6;
                using (GraphicsPath track = Liquid.Round(new Rectangle(pad, barY, (int)barW, 3), 2))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(40 * content), 255, 255, 255)))
                    g.FillPath(brush, track);
                int filled = (int)Math.Round(barW * progress);
                if (filled > 4)
                {
                    using (GraphicsPath bar = Liquid.Round(new Rectangle(pad, barY, filled, 3), 2))
                    using (SolidBrush brush = new SolidBrush(Color.FromArgb((int)(235 * content), Theme.Accent)))
                        g.FillPath(brush, bar);
                }
            }
        }

        
        
        
        private void Push(Rectangle card)
        {
            if (card.Width <= 0 || card.Height <= 0) return;
            if (dib == IntPtr.Zero || hwnd == IntPtr.Zero) return;
            POINT destination = new POINT();
            destination.X = originX + card.Left;
            destination.Y = originY + card.Top;
            SIZE size = new SIZE();
            size.CX = card.Width;
            size.CY = card.Height;
            POINT source = new POINT();
            BLENDFUNCTION blend = new BLENDFUNCTION();
            blend.BlendOp = 0;
            blend.BlendFlags = 0;
            blend.SourceConstantAlpha = (byte)(fadeAlpha < 0 ? 0 : (fadeAlpha > 255 ? 255 : fadeAlpha));
            blend.AlphaFormat = 1;
            long p0 = Stopwatch.GetTimestamp();
            UpdateLayeredWindow(hwnd, IntPtr.Zero, ref destination, ref size, memoryDc, ref source, 0, ref blend, 2);
            lastPushTicks = Stopwatch.GetTimestamp() - p0;
            
            
            if (!closing && Stopwatch.GetTimestamp() - lastTopTicks > Stopwatch.Frequency / 2)
            {
                lastTopTicks = Stopwatch.GetTimestamp();
                SetWindowPos(hwnd, new IntPtr(-1), 0, 0, 0, 0, 0x0001 | 0x0002 | 0x0010);
            }
            frames++;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            pumpOn = false;
            if (memoryDc != IntPtr.Zero)
            {
                if (oldDib != IntPtr.Zero) SelectObject(memoryDc, oldDib);
                if (dib != IntPtr.Zero) DeleteObject(dib);
                DeleteDC(memoryDc);
                memoryDc = IntPtr.Zero;
                dib = IntPtr.Zero;
                bits = IntPtr.Zero;
            }
            if (canvas != null) { canvas.Dispose(); canvas = null; }
            if (cardArt != null) { cardArt.Dispose(); cardArt = null; }
            if (wordArt != null) { wordArt.Dispose(); wordArt = null; }
            if (closeShot != null) { closeShot.Dispose(); closeShot = null; }
            base.OnFormClosed(e);
        }
    }

    internal sealed class EspBox
    {
        internal RectangleF Rect;
        internal float Health, MaxHealth, Distance;
        internal bool Target, Radiation;
    }

    
    
    
    internal sealed class SnowOverlayForm : Form
    {
        [StructLayout(LayoutKind.Sequential)] private struct POINT { internal int X, Y; }
        [StructLayout(LayoutKind.Sequential)] private struct SIZE { internal int CX, CY; }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BLENDFUNCTION
        {
            internal byte BlendOp, BlendFlags, SourceConstantAlpha, AlphaFormat;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BITMAPINFOHEADER
        {
            internal int Size, Width, Height;
            internal short Planes, BitCount;
            internal int Compression, SizeImage, XPelsPerMeter, YPelsPerMeter, ClrUsed, ClrImportant;
        }

        [DllImport("user32.dll")] private static extern IntPtr GetDC(IntPtr hWnd);
        [DllImport("user32.dll")] private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDc);
        [DllImport("user32.dll")]
        private static extern bool UpdateLayeredWindow(IntPtr hwnd, IntPtr hdcDst, ref POINT pptDst,
            ref SIZE psize, IntPtr hdcSrc, ref POINT pptSrc, int crKey, ref BLENDFUNCTION pblend, int dwFlags);
        [DllImport("gdi32.dll")] private static extern IntPtr CreateCompatibleDC(IntPtr hDc);
        [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr hDc);
        [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr hDc, IntPtr hObject);
        [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")]
        private static extern IntPtr CreateDIBSection(IntPtr hDc, ref BITMAPINFOHEADER info, uint usage,
            out IntPtr bits, IntPtr section, uint offset);
        [DllImport("kernel32.dll", EntryPoint = "RtlMoveMemory")]
        private static extern void CopyMemory(IntPtr destination, IntPtr source, uint length);

        private readonly int parentPid;
        private readonly System.Windows.Forms.Timer frame = new System.Windows.Forms.Timer();
        private Bitmap canvas;
        private IntPtr memoryDc, dib, oldDib, bits;
        private int watchdog;

        internal SnowOverlayForm(int parentPid)
        {
            this.parentPid = parentPid;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            Bounds = SystemInformation.VirtualScreen;
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.Black;
            DoubleBuffered = true;
            frame.Interval = 40;
            frame.Tick += FrameTick;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020   
                    | 0x00080000           
                    | 0x00000080           
                    | 0x08000000;          
                return cp;
            }
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BuildSurface();
            Snow.Visible = true;
            
            int count = Math.Max(70, Math.Min(260, Width * Height / 14000));
            Snow.Reset(Width, Height, count);
            frame.Start();
        }

        private void BuildSurface()
        {
            if (Width <= 0 || Height <= 0) return;
            canvas = new Bitmap(Width, Height, PixelFormat.Format32bppPArgb);
            IntPtr screenDc = GetDC(IntPtr.Zero);
            memoryDc = CreateCompatibleDC(screenDc);
            BITMAPINFOHEADER info = new BITMAPINFOHEADER();
            info.Size = Marshal.SizeOf(typeof(BITMAPINFOHEADER));
            info.Width = Width;
            info.Height = -Height;   
            info.Planes = 1;
            info.BitCount = 32;
            info.Compression = 0;    
            dib = CreateDIBSection(memoryDc, ref info, 0, out bits, IntPtr.Zero, 0);
            if (dib != IntPtr.Zero) oldDib = SelectObject(memoryDc, dib);
            ReleaseDC(IntPtr.Zero, screenDc);
        }

        private void FrameTick(object sender, EventArgs e)
        {
            if (canvas == null || bits == IntPtr.Zero) return;
            
            if (++watchdog > 28)
            {
                watchdog = 0;
                if (parentPid > 0 && !Alive(parentPid)) { Close(); return; }
            }
            Snow.Step(Width, Height);
            using (Graphics g = Graphics.FromImage(canvas))
            {
                g.Clear(Color.Transparent);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                Snow.Draw(g, 0f, 0f, Width, Height);
            }
            BitmapData data = canvas.LockBits(new Rectangle(0, 0, Width, Height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppPArgb);
            try
            {
                int rowBytes = Width * 4;
                long dst = bits.ToInt64();
                long src = data.Scan0.ToInt64();
                for (int y = 0; y < Height; y++)
                    CopyMemory(new IntPtr(dst + (long)y * rowBytes), new IntPtr(src + (long)y * data.Stride), (uint)rowBytes);
            }
            finally { canvas.UnlockBits(data); }
            PushFrame();
        }

        private void PushFrame()
        {
            POINT destination = new POINT();
            destination.X = Left;
            destination.Y = Top;
            SIZE size = new SIZE();
            size.CX = Width;
            size.CY = Height;
            POINT source = new POINT();
            BLENDFUNCTION blend = new BLENDFUNCTION();
            blend.BlendOp = 0;
            blend.BlendFlags = 0;
            blend.SourceConstantAlpha = 255;
            blend.AlphaFormat = 1;   
            UpdateLayeredWindow(Handle, IntPtr.Zero, ref destination, ref size, memoryDc, ref source, 0, ref blend, 2);
        }

        private static bool Alive(int pid)
        {
            try
            {
                Process process = Process.GetProcessById(pid);
                return !process.HasExited;
            }
            catch (ArgumentException) { return false; }
            catch (InvalidOperationException) { return false; }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            frame.Stop();
            if (memoryDc != IntPtr.Zero)
            {
                if (oldDib != IntPtr.Zero) SelectObject(memoryDc, oldDib);
                if (dib != IntPtr.Zero) DeleteObject(dib);
                DeleteDC(memoryDc);
                memoryDc = IntPtr.Zero;
                dib = IntPtr.Zero;
                bits = IntPtr.Zero;
            }
            if (canvas != null)
            {
                canvas.Dispose();
                canvas = null;
            }
            base.OnFormClosed(e);
        }
    }

    internal sealed class EspOverlayForm : Form
    {
        private const string DataFile = @"D:\Windows-patched\Windows\MetroScenes\Binaries\Win64\ue4ss\Mods\FreeFly\esp_data.txt";
        private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        private List<EspBox> boxes = new List<EspBox>(24);
        private IntPtr gameWindow;
        private DateTime lastData = DateTime.MinValue;
        private DateTime lastWrite = DateTime.MinValue;
        private Rectangle lastBounds;
        private int windowProbeTicks, topmostTicks;

        private readonly Pen shadowPen = new Pen(Color.FromArgb(190, 0, 0, 0), 3F);
        private readonly Pen normalPen = new Pen(Color.FromArgb(80, 220, 255), 1.25F);
        private readonly Pen targetPen = new Pen(Color.FromArgb(255, 72, 82), 2F);
        private readonly Pen radiationPen = new Pen(Color.FromArgb(255, 178, 64), 1.4F);
        private readonly SolidBrush textBrush = new SolidBrush(Theme.Text);
        private readonly Font labelFont = new Font("Microsoft YaHei UI", 8F, FontStyle.Bold);
        private readonly Font warnFont = new Font("Microsoft YaHei UI", 15F, FontStyle.Bold);
        private const string warnText = "被瞄准";
        private bool showBox = true, showHp = true, showDist = true, aimWarned;

        [DllImport("user32.dll")] private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);
        [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
        [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hWnd);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int count);
        [DllImport("user32.dll")] private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);
        [DllImport("user32.dll")] private static extern bool ClientToScreen(IntPtr hWnd, ref POINT point);
        [DllImport("user32.dll")] private static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);
        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const uint SWP_NOOWNERZORDER = 0x0200;
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        [StructLayout(LayoutKind.Sequential)] private struct RECT { internal int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] private struct POINT { internal int X, Y; }

        internal EspOverlayForm()
        {
            FormBorderStyle = FormBorderStyle.None;
            Text = "Metro ESP";
            ShowInTaskbar = false;
            TopMost = true;
            BackColor = Color.Black;
            TransparencyKey = Color.Black;
            StartPosition = FormStartPosition.Manual;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
            timer.Interval = 80;
            timer.Tick += Tick;
            timer.Start();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x00000020 | 0x00000080 | 0x00080000 | 0x08000000;
                return cp;
            }
        }

        private static IntPtr FindGameWindow()
        {
            Process[] processes = Process.GetProcessesByName("MetroScenes-Win64-Shipping");
            if (processes.Length == 0) return IntPtr.Zero;
            HashSet<uint> ids = new HashSet<uint>(processes.Select(p => (uint)p.Id));
            IntPtr best = IntPtr.Zero;
            long bestScore = -1;
            EnumWindows(delegate(IntPtr hwnd, IntPtr unused)
            {
                uint pid;
                GetWindowThreadProcessId(hwnd, out pid);
                if (!ids.Contains(pid) || !IsWindowVisible(hwnd)) return true;
                StringBuilder title = new StringBuilder(128);
                GetWindowText(hwnd, title, title.Capacity);
                string name = title.ToString();
                if (name.Contains("UE4SS")) return true;
                RECT rect;
                if (!GetClientRect(hwnd, out rect)) return true;
                long area = Math.Max(0, rect.Right - rect.Left) * (long)Math.Max(0, rect.Bottom - rect.Top);
                long score = area + (name.Contains("MetroScenes") ? 1000000000L : 0L);
                if (area > 10000 && score > bestScore) { bestScore = score; best = hwnd; }
                return true;
            }, IntPtr.Zero);
            return best;
        }

        private void Tick(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing) return;
            timer.Stop();
            try
            {
                bool changed = false;
                if (++windowProbeTicks >= 30 || gameWindow == IntPtr.Zero)
                {
                    windowProbeTicks = 0;
                    gameWindow = FindGameWindow();
                }
                if (gameWindow == IntPtr.Zero || !IsWindowVisible(gameWindow))
                {
                    if (Visible) Hide();
                    return;
                }

                RECT rect;
                POINT point = new POINT();
                if (GetClientRect(gameWindow, out rect) && ClientToScreen(gameWindow, ref point))
                {
                    Rectangle bounds = new Rectangle(point.X, point.Y, rect.Right - rect.Left, rect.Bottom - rect.Top);
                    if (bounds.Width > 0 && bounds.Height > 0)
                    {
                        if (!Visible) Show();
                        bool moved = bounds != lastBounds;
                        if (moved || ++topmostTicks >= 10)
                        {
                            topmostTicks = 0;
                            SetWindowPos(Handle, HWND_TOPMOST, bounds.X, bounds.Y, bounds.Width, bounds.Height,
                                SWP_NOACTIVATE | SWP_SHOWWINDOW | SWP_NOOWNERZORDER);
                        }
                        if (moved) { lastBounds = bounds; changed = true; }
                    }
                }

                if (ReadBoxes()) changed = true;
                if (boxes.Count > 0 && DateTime.UtcNow - lastData > TimeSpan.FromMilliseconds(800))
                {
                    boxes = new List<EspBox>(24);
                    changed = true;
                }
                if (changed && !IsDisposed && !Disposing) Invalidate();
            }
            catch (ObjectDisposedException) { }
            catch (InvalidOperationException) { }
            finally { if (!IsDisposed && !Disposing) timer.Start(); }
        }

        private bool ReadBoxes()
        {
            try
            {
                DateTime write = File.GetLastWriteTimeUtc(DataFile);
                if (write == lastWrite) return false;
                string text;
                using (FileStream stream = new FileStream(DataFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (StreamReader reader = new StreamReader(stream, Encoding.UTF8)) text = reader.ReadToEnd();
                string[] lines = text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                if (lines.Length == 0 || lines[lines.Length - 1] != "END") return false;
                string head = lines[0];
                if (head != "MESP1" && !head.StartsWith("MESP2", StringComparison.Ordinal)) return false;
                if (head.StartsWith("MESP2", StringComparison.Ordinal))
                {
                    showBox = head.IndexOf("box=1", StringComparison.Ordinal) >= 0;
                    showHp = head.IndexOf("hp=1", StringComparison.Ordinal) >= 0;
                    showDist = head.IndexOf("dist=1", StringComparison.Ordinal) >= 0;
                    aimWarned = head.IndexOf("warn=1", StringComparison.Ordinal) >= 0;
                }
                else
                {
                    showBox = showHp = showDist = true;
                    aimWarned = false;
                }
                List<EspBox> next = new List<EspBox>(24);
                for (int i = 1; i < lines.Length - 1 && next.Count < 24; i++)
                {
                    string[] p = lines[i].Split('|');
                    if (p.Length != 9) continue;
                    EspBox box = new EspBox
                    {
                        Rect = new RectangleF(F(p[0]), F(p[1]), F(p[2]), F(p[3])),
                        Health = F(p[4]), MaxHealth = F(p[5]), Distance = F(p[6]),
                        Target = p[7] == "1", Radiation = p[8] == "1"
                    };
                    if (box.Rect.Width > 2 && box.Rect.Height > 4) next.Add(box);
                }
                boxes = next;
                lastWrite = write;
                lastData = DateTime.UtcNow;
                return true;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            catch (FormatException) { }
            return false;
        }

        private static float F(string value) { return float.Parse(value, CultureInfo.InvariantCulture); }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            foreach (EspBox box in boxes)
            {
                RectangleF r = box.Rect;
                if (r.Bottom < 0 || r.Right < 0 || r.Left > ClientSize.Width || r.Top > ClientSize.Height) continue;
                Pen pen = box.Target ? targetPen : box.Radiation ? radiationPen : normalPen;
                if (showBox)
                {
                    if (box.Target) e.Graphics.DrawRectangle(shadowPen, r.X, r.Y, r.Width, r.Height);
                    e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
                }
                if (showHp)
                {
                    float ratio = box.MaxHealth > 0 ? Math.Max(0F, Math.Min(1F, box.Health / box.MaxHealth)) : 0F;
                    e.Graphics.FillRectangle(Brushes.Black, r.X - 5, r.Y, 2, r.Height);
                    if (ratio > 0) e.Graphics.FillRectangle(box.Target ? Brushes.OrangeRed : Brushes.LimeGreen,
                        r.X - 5, r.Y + r.Height * (1 - ratio), 2, r.Height * ratio);
                }
                string label = showHp && showDist
                    ? string.Format("{0:0} HP  {1:0}m", box.Health, box.Distance)
                    : showHp ? string.Format("{0:0} HP", box.Health)
                    : showDist ? string.Format("{0:0}m", box.Distance) : "";
                if (label.Length > 0)
                    e.Graphics.DrawString(label, labelFont, textBrush, r.X, Math.Max(0, r.Y - 17));
                if (box.Target && showBox)
                {
                    float cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2;
                    e.Graphics.DrawLine(targetPen, cx - 6, cy, cx + 6, cy);
                    e.Graphics.DrawLine(targetPen, cx, cy - 6, cx, cy + 6);
                }
            }
            if (aimWarned && !string.IsNullOrEmpty(warnText))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                float width = warnFont.Size * warnText.Length * 0.95f + 44f;
                float left = Math.Max(12f, (ClientSize.Width - width) / 2f);
                RectangleF box = new RectangleF(left, ClientSize.Height * 0.07f, width, 52f);
                using (System.Drawing.Drawing2D.GraphicsPath path = Liquid.Round(
                    new Rectangle((int)box.X, (int)box.Y, (int)box.Width, (int)box.Height), 26))
                {
                    using (SolidBrush fill = new SolidBrush(Color.FromArgb(206, 208, 32, 58)))
                        e.Graphics.FillPath(fill, path);
                    using (Pen edge = new Pen(Color.FromArgb(230, 255, 255, 255), 1.6f))
                        e.Graphics.DrawPath(edge, path);
                }
                StringFormat centered = new StringFormat();
                centered.Alignment = StringAlignment.Center;
                centered.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString(warnText, warnFont, Brushes.White, box, centered);
                centered.Dispose();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                timer.Dispose();
                shadowPen.Dispose(); normalPen.Dispose(); targetPen.Dispose(); radiationPen.Dispose();
                textBrush.Dispose(); labelFont.Dispose(); warnFont.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
