using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace YpPractika
{
    public class ProductCard : UserControl
    {
        private Panel root;
        private PictureBox pic;
        private Label lblName;
        private Label lblDesc;
        private Label lblMeta;
        private Label lblPrice;
        private Label lblStock;
        private Label badgeDiscount;

        private bool _selected;

        public int ProductId { get; private set; }

        public ProductCard()
        {
            BuildUi();
            SetSelected(false);
        }

        public void SetSelected(bool selected)
        {
            _selected = selected;
            root.BackColor = selected ? Color.FromArgb(30, 36, 54) : Color.FromArgb(22, 28, 44);
            root.Invalidate();
        }

        private void BuildUi()
        {
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Size = new Size(520, 150);
            Margin = new Padding(10);

            root = new Panel
            {
                Size = Size,
                BackColor = Color.FromArgb(22, 28, 44),
                Location = new Point(0, 0),
                Padding = new Padding(12)
            };
            root.Paint += Root_Paint;

            pic = new PictureBox
            {
                Size = new Size(120, 120),
                Location = new Point(12, 12),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(14, 18, 30)
            };

            lblName = new Label
            {
                AutoSize = false,
                Location = new Point(145, 12),
                Size = new Size(350, 24),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };

            lblDesc = new Label
            {
                AutoSize = false,
                Location = new Point(145, 38),
                Size = new Size(350, 42),
                ForeColor = Color.FromArgb(160, 180, 210),
                Font = new Font("Segoe UI", 9f),
                TextAlign = ContentAlignment.TopLeft
            };

            lblMeta = new Label
            {
                AutoSize = false,
                Location = new Point(145, 82),
                Size = new Size(350, 18),
                ForeColor = Color.FromArgb(120, 140, 160),
                Font = new Font("Segoe UI", 9f)
            };

            lblPrice = new Label
            {
                AutoSize = false,
                Location = new Point(145, 105),
                Size = new Size(200, 24),
                ForeColor = Color.FromArgb(60, 92, 255),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold)
            };

            lblStock = new Label
            {
                AutoSize = false,
                Location = new Point(350, 108),
                Size = new Size(145, 20),
                ForeColor = Color.FromArgb(180, 200, 220),
                Font = new Font("Segoe UI", 9f),
                TextAlign = ContentAlignment.MiddleRight
            };

            badgeDiscount = new Label
            {
                AutoSize = false,
                Size = new Size(56, 22),
                Location = new Point(12 + 120 - 56, 12),
                BackColor = Color.FromArgb(255, 76, 76),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Visible = false
            };

            root.Controls.Add(pic);
            root.Controls.Add(lblName);
            root.Controls.Add(lblDesc);
            root.Controls.Add(lblMeta);
            root.Controls.Add(lblPrice);
            root.Controls.Add(lblStock);
            root.Controls.Add(badgeDiscount);
            Controls.Add(root);

            foreach (Control c in root.Controls) c.Click += (s, e) => OnClick(e);
            root.Click += (s, e) => OnClick(e);
        }

        private void Root_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color border = _selected ? Color.FromArgb(120, 140, 255) : Color.FromArgb(60, 92, 255);

            using (Pen p = new Pen(border, 2))
            using (GraphicsPath path = RoundedRect(new Rectangle(1, 1, root.Width - 2, root.Height - 2), 16))
            {
                e.Graphics.DrawPath(p, path);
            }

            using (GraphicsPath rp = RoundedRect(new Rectangle(0, 0, root.Width, root.Height), 16))
            {
                root.Region = new Region(rp);
            }
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public void Fill(int id, string name, string description, string producer, string provider,
                         decimal price, int discount, string unit, int stock, string photoPath)
        {
            ProductId = id;

            lblName.Text = name ?? "";
            lblDesc.Text = (description ?? "").Trim();
            lblMeta.Text = $"Производитель: {producer ?? ""} • Поставщик: {provider ?? ""}";

            decimal finalPrice = price;
            if (discount > 0) finalPrice = price - (price * discount / 100m);

            lblPrice.Text = $"{finalPrice:N0} ₽";
            lblStock.Text = $"Остаток: {stock} {(!string.IsNullOrWhiteSpace(unit) ? unit : "шт.")}";

            if (discount > 0)
            {
                badgeDiscount.Text = "-" + discount + "%";
                badgeDiscount.Visible = true;
            }
            else badgeDiscount.Visible = false;

            SetImage(photoPath);
            SetSelected(false);
        }

        private void SetImage(string photoPath)
        {
            if (string.IsNullOrWhiteSpace(photoPath) || !File.Exists(photoPath))
            {
                Bitmap bmp = new Bitmap(pic.Width, pic.Height);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(14, 18, 30));
                    using (Pen pen = new Pen(Color.FromArgb(60, 92, 255), 2))
                        g.DrawRectangle(pen, 10, 10, pic.Width - 20, pic.Height - 20);

                    using (Brush br = new SolidBrush(Color.FromArgb(160, 180, 210)))
                    using (StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString("NO\nIMAGE", new Font("Segoe UI", 10, FontStyle.Bold), br,
                            new RectangleF(0, 0, pic.Width, pic.Height), sf);
                }

                pic.Image?.Dispose();
                pic.Image = bmp;
                return;
            }

            try
            {
                pic.Image?.Dispose();
                using (var fs = new FileStream(photoPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var img = Image.FromStream(fs))
                    pic.Image = new Bitmap(img);
            }
            catch
            {
                pic.Image = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) pic.Image?.Dispose();
            base.Dispose(disposing);
        }
    }
}