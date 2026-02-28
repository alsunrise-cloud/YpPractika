using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace YpPractika
{
    public partial class Form1 : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=yprabota;Integrated Security=True;TrustServerCertificate=True";

        private Panel card;
        private Label title;
        private Label subtitle;

        public Form1()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            ApplyTheme();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void ApplyTheme()
        {
            this.Text = "ООО Vakovskiy";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(12, 16, 26);
            this.ClientSize = new Size(900, 520);
            this.Font = new Font("Segoe UI", 10f);

            label1.Visible = false;
            label2.Visible = false;

            StyleTextBox(textBox1, "Почта (логин)");
            StyleTextBox(textBox2, "Пароль");

            StyleButton(button1, "Вход");

            card = new Panel();
            card.Size = new Size(420, 420);
            card.BackColor = Color.FromArgb(22, 28, 44);
            card.Location = new Point((this.ClientSize.Width - 420) / 2, (this.ClientSize.Height - 420) / 2);
            card.Paint += Card_Paint;

            title = new Label();
            title.Text = "VaKovSkyi";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 22f, FontStyle.Bold);
            title.AutoSize = true;
            title.Location = new Point(140, 20);

            subtitle = new Label();
            subtitle.Text = "Electronics • Авторизация";
            subtitle.ForeColor = Color.FromArgb(160, 180, 210);
            subtitle.Font = new Font("Segoe UI", 10f);
            subtitle.AutoSize = true;
            subtitle.Location = new Point(120, 60);

            pictureBox1.Parent = card;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Size = new Size(140, 90);
            pictureBox1.Location = new Point((card.Width - pictureBox1.Width) / 2, 95);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            textBox1.Parent = card;
            textBox2.Parent = card;
            button1.Parent = card;

            textBox1.Width = 320;
            textBox2.Width = 320;
            button1.Width = 320;
            button1.Height = 44;

            textBox1.Location = new Point((card.Width - textBox1.Width) / 2, 210);
            textBox2.Location = new Point((card.Width - textBox2.Width) / 2, 265);
            button1.Location = new Point((card.Width - button1.Width) / 2, 330);

            title.Parent = card;
            subtitle.Parent = card;

            GraphicsPath path = RoundedRect(new Rectangle(0, 0, card.Width, card.Height), 18);
            card.Region = new Region(path);

            this.Controls.Add(card);

            Label footer = new Label();
            footer.Text = "Лучший магазин электроники в городе";
            footer.ForeColor = Color.FromArgb(120, 140, 160);
            footer.AutoSize = true;
            footer.Font = new Font("Segoe UI", 9f);
            footer.Location = new Point((this.ClientSize.Width - 260) / 2, this.ClientSize.Height - 35);

            this.Controls.Add(footer);
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(Color.FromArgb(60, 92, 255), 2))
            using (GraphicsPath path = RoundedRect(new Rectangle(1, 1, card.Width - 2, card.Height - 2), 18))
            {
                e.Graphics.DrawPath(p, path);
            }
        }

        private void StyleTextBox(TextBox tb, string placeholder)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.FromArgb(14, 18, 30);
            tb.ForeColor = Color.FromArgb(140, 160, 180);
            tb.Font = new Font("Segoe UI", 10f);
            tb.Height = 34;

            tb.Tag = placeholder;
            tb.Text = placeholder;

            tb.GotFocus += delegate
            {
                if (tb.Text == (string)tb.Tag)
                {
                    tb.Text = "";
                    tb.ForeColor = Color.White;

                    if (tb == textBox2)
                        tb.UseSystemPasswordChar = true;
                }
            };

            tb.LostFocus += delegate
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    if (tb == textBox2)
                        tb.UseSystemPasswordChar = false;

                    tb.Text = (string)tb.Tag;
                    tb.ForeColor = Color.FromArgb(140, 160, 180);
                }
            };
        }

        private void StyleButton(Button b, string text)
        {
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(60, 92, 255);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 11f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;

            b.MouseEnter += (s, e) =>
            {
                b.BackColor = Color.FromArgb(82, 110, 255);
            };

            b.MouseLeave += (s, e) =>
            {
                b.BackColor = Color.FromArgb(60, 92, 255);
            };

            b.Paint += (s, e) =>
            {
                using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, b.Width, b.Height), 12))
                {
                    b.Region = new Region(path);
                }
            };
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

        // ===== АВТОРИЗАЦИЯ =====
        private void button1_Click(object sender, EventArgs e)
        {
            string log = textBox1.Text.Trim();
            string pass = textBox2.Text.Trim();

            if (log == (string)textBox1.Tag) log = "";
            if (pass == (string)textBox2.Tag) pass = "";

            if (string.IsNullOrWhiteSpace(log) || string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Введите логин и пароль", "Внимание",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    string query = @"
SELECT roleID, Surname, name, ochestvo
FROM dbo.[user]
WHERE login=@log AND password=@pass";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@log", log);
                        cmd.Parameters.AddWithValue("@pass", pass);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int roleId = Convert.ToInt32(reader["roleID"]);
                                string fio = reader["Surname"] + " " +
                                             reader["name"] + " " +
                                             reader["ochestvo"];

                                MessageBox.Show(
                                    "Вы успешно вошли в систему.\nДобро пожаловать, " + fio,
                                    "Авторизация",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);

                                Form2 f = new Form2(roleId, fio);
                                f.Show();
                                this.Hide();
                            }
                            else
                            {
                                MessageBox.Show("Неверный логин или пароль",
                                    "Ошибка",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка:\n" + ex.Message,
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}