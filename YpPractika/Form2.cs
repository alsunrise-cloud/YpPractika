using System;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace YpPractika
{
    public partial class Form2 : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=yprabota;Integrated Security=True;TrustServerCertificate=True";

        private readonly int role;
        private readonly string fio;

        private Panel topBar;
        private Label lblTitle;
        private Label lblFio;
        private TextBox txtSearch;
        private ComboBox cmbSort;
        private FlowLayoutPanel flp;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnExit;

        public Form2(int role, string fio)
        {
            InitializeComponent(); // дизайнер можно оставить пустым
            this.role = role;
            this.fio = fio;

            BuildUi();
            LoadProducts();
        }

        private void Form2_Load(object sender, EventArgs e) { }

        private void BuildUi()
        {
            Controls.Clear();

            Text = "VaKovSkyi Electronics — Каталог";
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(12, 16, 26);
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(1180, 680);

            topBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 92,
                BackColor = Color.FromArgb(22, 28, 44)
            };

            lblTitle = new Label
            {
                Text = "VaKovSkyi Electronics",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 14)
            };

            lblFio = new Label
            {
                Text = "Пользователь: " + fio,
                ForeColor = Color.FromArgb(160, 180, 210),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(20, 50)
            };

            txtSearch = new TextBox { Width = 300, Location = new Point(520, 28) };
            StyleTextBox(txtSearch, "Поиск по названию...");
            txtSearch.TextChanged += (s, e) => LoadProducts();

            cmbSort = new ComboBox
            {
                Width = 250,
                Location = new Point(840, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbSort.Items.AddRange(new object[]
            {
                "Без сортировки",
                "Остаток (возрастание)",
                "Остаток (убывание)"
            });
            cmbSort.SelectedIndex = 0;
            StyleCombo(cmbSort);
            cmbSort.SelectedIndexChanged += (s, e) => LoadProducts();

            btnAdd = MakeBtn("Добавить");
            btnEdit = MakeBtn("Изменить");
            btnDelete = MakeBtn("Удалить");
            btnExit = MakeBtn("Выход");

            btnAdd.Location = new Point(520, 58);
            btnEdit.Location = new Point(640, 58);
            btnDelete.Location = new Point(760, 58);
            btnExit.Size = new Size(90, 28);
            btnExit.Location = new Point(1090, 28);

            btnAdd.Click += (s, e) =>
            {
                using (var f = new Form3(null))
                {
                    if (f.ShowDialog() == DialogResult.OK) LoadProducts();
                }
            };

            btnEdit.Click += (s, e) =>
            {
                if (!(flp.Tag is int)) { MessageBox.Show("Выберите товар!"); return; }
                int id = (int)flp.Tag;

                using (var f = new Form3(id))
                {
                    if (f.ShowDialog() == DialogResult.OK) LoadProducts();
                }
            };

            btnDelete.Click += BtnDelete_Click;

            btnExit.Click += (s, e) =>
            {
                new Form1().Show();
                Close();
            };

            bool isAdmin = (role == 1);
            btnAdd.Visible = btnEdit.Visible = btnDelete.Visible = isAdmin;

            topBar.Controls.Add(lblTitle);
            topBar.Controls.Add(lblFio);
            topBar.Controls.Add(txtSearch);
            topBar.Controls.Add(cmbSort);
            topBar.Controls.Add(btnAdd);
            topBar.Controls.Add(btnEdit);
            topBar.Controls.Add(btnDelete);
            topBar.Controls.Add(btnExit);

            flp = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                WrapContents = true,
                Padding = new Padding(18),
                BackColor = Color.FromArgb(12, 16, 26)
            };

            Controls.Add(flp);
            Controls.Add(topBar);
        }

        private Button MakeBtn(string text)
        {
            Button b = new Button
            {
                Text = text,
                Size = new Size(110, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(60, 92, 255),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(82, 110, 255);
            b.MouseLeave += (s, e) => b.BackColor = Color.FromArgb(60, 92, 255);
            return b;
        }

        private void StyleTextBox(TextBox tb, string placeholder)
        {
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.FromArgb(14, 18, 30);
            tb.ForeColor = Color.FromArgb(140, 160, 180);
            tb.Font = new Font("Segoe UI", 9f);
            tb.Tag = placeholder;
            tb.Text = placeholder;

            tb.GotFocus += (s, e) =>
            {
                if (tb.Text == (string)tb.Tag)
                {
                    tb.Text = "";
                    tb.ForeColor = Color.White;
                }
            };
            tb.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(tb.Text))
                {
                    tb.Text = (string)tb.Tag;
                    tb.ForeColor = Color.FromArgb(140, 160, 180);
                }
            };
        }

        private void StyleCombo(ComboBox cb)
        {
            cb.BackColor = Color.FromArgb(14, 18, 30);
            cb.ForeColor = Color.White;
            cb.FlatStyle = FlatStyle.Flat;
            cb.Font = new Font("Segoe UI", 9f);
        }

        private string[] GetAllImages(string imagesDir)
        {
            if (!Directory.Exists(imagesDir)) return Array.Empty<string>();

            return Directory.GetFiles(imagesDir)
                .Where(f =>
                    f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                    f.EndsWith(".webp", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f)
                .ToArray();
        }

        private string ResolvePhotoPath(string imagesDir, string photoValue, string[] allImages, ref int autoIndex)
        {
            string photo = (photoValue ?? "").Trim();

            if (string.IsNullOrWhiteSpace(photo))
            {
                if (allImages.Length > 0)
                {
                    string p = allImages[autoIndex % allImages.Length];
                    autoIndex++;
                    return p;
                }
                return "";
            }

            if (File.Exists(photo)) return photo;

            string fileNameOnly = Path.GetFileName(photo);
            string candidate = Path.Combine(imagesDir, fileNameOnly);
            if (File.Exists(candidate)) return candidate;

            if (allImages.Length > 0)
            {
                string p = allImages[autoIndex % allImages.Length];
                autoIndex++;
                return p;
            }

            return "";
        }

        private void LoadProducts()
        {
            flp.Controls.Clear();
            flp.Tag = null;

            string search = txtSearch.Text.Trim();
            if (search == (string)txtSearch.Tag) search = "";

            string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            string[] allImages = GetAllImages(imagesDir);
            int autoImageIndex = 0;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    string sql = @"
SELECT p.id, p.name, p.opisanie,
       pr.name AS ProducerName,
       pv.name AS ProviderName,
       u.name  AS UnitName,
       p.Price, p.Discount, p.Sklad, p.photo
FROM Product p
LEFT JOIN Producer pr ON p.ProducerID = pr.id
LEFT JOIN provider pv ON p.ProviderID = pv.id
LEFT JOIN unit u ON p.UnitID = u.id
WHERE p.name LIKE @s
";

                    if (cmbSort.SelectedIndex == 1) sql += " ORDER BY p.Sklad ASC";
                    else if (cmbSort.SelectedIndex == 2) sql += " ORDER BY p.Sklad DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@s", "%" + search + "%");

                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                int id = Convert.ToInt32(r["id"]);
                                string name = r["name"] == DBNull.Value ? "" : r["name"].ToString();
                                string desc = r["opisanie"] == DBNull.Value ? "" : r["opisanie"].ToString();
                                string prod = r["ProducerName"] == DBNull.Value ? "" : r["ProducerName"].ToString();
                                string prov = r["ProviderName"] == DBNull.Value ? "" : r["ProviderName"].ToString();
                                string unit = r["UnitName"] == DBNull.Value ? "шт." : r["UnitName"].ToString();
                                decimal price = r["Price"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Price"]);
                                int discount = r["Discount"] == DBNull.Value ? 0 : Convert.ToInt32(r["Discount"]);
                                int stock = r["Sklad"] == DBNull.Value ? 0 : Convert.ToInt32(r["Sklad"]);
                                string photoValue = r["photo"] == DBNull.Value ? "" : r["photo"].ToString();

                                string photoPath = ResolvePhotoPath(imagesDir, photoValue, allImages, ref autoImageIndex);

                                ProductCard card = new ProductCard();
                                card.Fill(id, name, desc, prod, prov, price, discount, unit, stock, photoPath);

                                card.Click += (s, e) =>
                                {
                                    foreach (Control c in flp.Controls)
                                        if (c is ProductCard pc) pc.SetSelected(false);

                                    card.SetSelected(true);
                                    flp.Tag = id;
                                };

                                flp.Controls.Add(card);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки товаров:\n" + ex.Message);
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!(flp.Tag is int))
            {
                MessageBox.Show("Выберите товар!");
                return;
            }

            int id = (int)flp.Tag;

            if (MessageBox.Show("Удалить товар?", "Удаление",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    using (SqlCommand cmd1 = new SqlCommand("DELETE FROM ProductInOrder WHERE productID=@id", con))
                    {
                        cmd1.Parameters.AddWithValue("@id", id);
                        cmd1.ExecuteNonQuery();
                    }

                    using (SqlCommand cmd2 = new SqlCommand("DELETE FROM Product WHERE id=@id", con))
                    {
                        cmd2.Parameters.AddWithValue("@id", id);
                        cmd2.ExecuteNonQuery();
                    }

                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления:\n" + ex.Message);
                }
            }
        }
    }
}