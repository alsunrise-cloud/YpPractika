using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YpPractika
{
    public partial class Form3 : Form
    {
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=yprabota;Integrated Security=True;TrustServerCertificate=True";

        private readonly int? _id;
        private string _photoValue = ""; // в БД кладём имя файла

        // лимиты берём из БД (если не удалось — используем дефолт)
        private int _maxName = 50;
        private int _maxArticle = 50;
        private int _maxDesc = 1000;
        private int _maxPhoto = 255;

        // UI
        private Panel card;
        private Label lblTitle;

        private TextBox txtArticle, txtName, txtPrice, txtDiscount, txtStock, txtDesc;
        private ComboBox cmbProducer, cmbProvider, cmbUnit, cmbCategory;

        private PictureBox pbPhoto;
        private Button btnPickPhoto, btnSave, btnCancel;

        public Form3(int? id)
        {
            _id = id;
            InitializeComponent(); // дизайнер может быть пустой
            BuildUi();
            LoadLookups();
            LoadDbLimitsAndApply();

            if (_id != null) LoadProductData();

            this.Text = _id == null ? "Добавление товара" : "Редактирование товара";
        }

        private void BuildUi()
        {
            this.Controls.Clear();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(12, 16, 26);
            this.Font = new Font("Segoe UI", 10f);
            this.ClientSize = new Size(920, 620);

            card = new Panel();
            card.Size = new Size(860, 560);
            card.Location = new Point((this.ClientSize.Width - card.Width) / 2, (this.ClientSize.Height - card.Height) / 2);
            card.BackColor = Color.FromArgb(22, 28, 44);

            lblTitle = new Label();
            lblTitle.Text = _id == null ? "Добавление товара" : "Редактирование товара";
            lblTitle.ForeColor = Color.White;
            lblTitle.Font = new Font("Segoe UI", 16f, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(18, 16);

            // Фото
            pbPhoto = new PictureBox();
            pbPhoto.Size = new Size(220, 220);
            pbPhoto.Location = new Point(18, 60);
            pbPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pbPhoto.BackColor = Color.FromArgb(14, 18, 30);

            btnPickPhoto = MakeBtn("Выбрать фото");
            btnPickPhoto.Size = new Size(220, 32);
            btnPickPhoto.Location = new Point(18, 290);
            btnPickPhoto.Click += BtnPickPhoto_Click;

            // Поля справа
            int x = 270, y = 70, w = 560, h = 30, gap = 12;

            txtArticle = MakeTextBox("Артикул");
            txtArticle.SetBounds(x, y, w, h); y += h + gap;

            txtName = MakeTextBox("Название");
            txtName.SetBounds(x, y, w, h); y += h + gap;

            cmbCategory = MakeCombo();
            cmbCategory.SetBounds(x, y, w, h); y += h + gap;

            cmbProducer = MakeCombo();
            cmbProducer.SetBounds(x, y, w, h); y += h + gap;

            cmbProvider = MakeCombo();
            cmbProvider.SetBounds(x, y, w, h); y += h + gap;

            cmbUnit = MakeCombo();
            cmbUnit.SetBounds(x, y, w, h); y += h + gap;

            // цена/скидка/склад
            txtPrice = MakeTextBox("Цена");
            txtDiscount = MakeTextBox("Скидка (%)");
            txtStock = MakeTextBox("Остаток (склад)");

            txtPrice.SetBounds(x, y, 170, h);
            txtDiscount.SetBounds(x + 190, y, 170, h);
            txtStock.SetBounds(x + 380, y, 180, h);
            y += h + gap;

            txtDesc = MakeTextBox("Описание");
            txtDesc.Multiline = true;
            txtDesc.Height = 120;
            txtDesc.SetBounds(x, y, w, 120);
            y += 120 + gap;

            btnSave = MakeBtn("Сохранить");
            btnSave.Size = new Size(180, 36);
            btnSave.Location = new Point(x, y);

            btnCancel = MakeBtn("Отмена");
            btnCancel.Size = new Size(140, 36);
            btnCancel.Location = new Point(x + 190, y);

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();

            // подписи к combo
            var lblCat = MakeSmallLabel("Категория"); lblCat.Location = new Point(x, cmbCategory.Top - 18);
            var lblPrd = MakeSmallLabel("Производитель"); lblPrd.Location = new Point(x, cmbProducer.Top - 18);
            var lblPvd = MakeSmallLabel("Поставщик"); lblPvd.Location = new Point(x, cmbProvider.Top - 18);
            var lblUnt = MakeSmallLabel("Ед. измерения"); lblUnt.Location = new Point(x, cmbUnit.Top - 18);

            card.Controls.Add(lblTitle);
            card.Controls.Add(pbPhoto);
            card.Controls.Add(btnPickPhoto);

            card.Controls.Add(txtArticle);
            card.Controls.Add(txtName);
            card.Controls.Add(lblCat);
            card.Controls.Add(cmbCategory);
            card.Controls.Add(lblPrd);
            card.Controls.Add(cmbProducer);
            card.Controls.Add(lblPvd);
            card.Controls.Add(cmbProvider);
            card.Controls.Add(lblUnt);
            card.Controls.Add(cmbUnit);

            card.Controls.Add(txtPrice);
            card.Controls.Add(txtDiscount);
            card.Controls.Add(txtStock);

            card.Controls.Add(txtDesc);

            card.Controls.Add(btnSave);
            card.Controls.Add(btnCancel);

            this.Controls.Add(card);
        }

        private Label MakeSmallLabel(string text)
        {
            return new Label
            {
                Text = text,
                ForeColor = Color.FromArgb(160, 180, 210),
                Font = new Font("Segoe UI", 9f),
                AutoSize = true
            };
        }

        private TextBox MakeTextBox(string placeholder)
        {
            TextBox tb = new TextBox();
            tb.BorderStyle = BorderStyle.FixedSingle;
            tb.BackColor = Color.FromArgb(14, 18, 30);
            tb.ForeColor = Color.White;
            tb.Font = new Font("Segoe UI", 10f);

            tb.Tag = placeholder;
            tb.Text = placeholder;
            tb.ForeColor = Color.FromArgb(140, 160, 180);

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

            return tb;
        }

        private ComboBox MakeCombo()
        {
            ComboBox cb = new ComboBox();
            cb.DropDownStyle = ComboBoxStyle.DropDownList;
            cb.BackColor = Color.FromArgb(14, 18, 30);
            cb.ForeColor = Color.White;
            cb.FlatStyle = FlatStyle.Flat;
            cb.Font = new Font("Segoe UI", 10f);
            return cb;
        }

        private Button MakeBtn(string text)
        {
            Button b = new Button();
            b.Text = text;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.BackColor = Color.FromArgb(60, 92, 255);
            b.ForeColor = Color.White;
            b.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            b.MouseEnter += (s, e) => b.BackColor = Color.FromArgb(82, 110, 255);
            b.MouseLeave += (s, e) => b.BackColor = Color.FromArgb(60, 92, 255);
            return b;
        }

        // ====== Справочники ======
        private void LoadLookups()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                cmbProducer.DataSource = LoadTable(con, "SELECT id, name FROM Producer ORDER BY name");
                cmbProducer.DisplayMember = "name";
                cmbProducer.ValueMember = "id";

                cmbProvider.DataSource = LoadTable(con, "SELECT id, name FROM provider ORDER BY name");
                cmbProvider.DisplayMember = "name";
                cmbProvider.ValueMember = "id";

                cmbUnit.DataSource = LoadTable(con, "SELECT id, name FROM unit ORDER BY name");
                cmbUnit.DisplayMember = "name";
                cmbUnit.ValueMember = "id";

                cmbCategory.DataSource = LoadTable(con, "SELECT id, name FROM Category ORDER BY name");
                cmbCategory.DisplayMember = "name";
                cmbCategory.ValueMember = "id";
            }
        }

        private DataTable LoadTable(SqlConnection con, string sql)
        {
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ====== Лимиты из БД (только чтение) ======
        private void LoadDbLimitsAndApply()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    var limits = GetColumnLimits(con, "Product");

                    _maxName = limits.TryGetValue("name", out int n) ? n : _maxName;
                    _maxArticle = limits.TryGetValue("article", out int a) ? a : _maxArticle;
                    _maxDesc = limits.TryGetValue("opisanie", out int d) ? d : _maxDesc;
                    _maxPhoto = limits.TryGetValue("photo", out int p) ? p : _maxPhoto;
                }

                if (_maxName > 0 && _maxName != -1) txtName.MaxLength = _maxName;
                if (_maxArticle > 0 && _maxArticle != -1) txtArticle.MaxLength = _maxArticle;
                if (_maxDesc > 0 && _maxDesc != -1) txtDesc.MaxLength = _maxDesc;
            }
            catch { }
        }

        private Dictionary<string, int> GetColumnLimits(SqlConnection con, string tableName)
        {
            var result = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            string sql = @"
SELECT COLUMN_NAME, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = @t AND CHARACTER_MAXIMUM_LENGTH IS NOT NULL";

            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@t", tableName);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string col = Convert.ToString(r["COLUMN_NAME"]);
                        int len = Convert.ToInt32(r["CHARACTER_MAXIMUM_LENGTH"]); // -1 = MAX
                        result[col] = len;
                    }
                }
            }
            return result;
        }

        private string SafeCut(string value, int maxLen)
        {
            value = (value ?? "").Trim();
            if (maxLen <= 0 || maxLen == -1) return value;
            if (value.Length <= maxLen) return value;
            return value.Substring(0, maxLen);
        }

        // ====== Загрузка товара ======
        private void LoadProductData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = @"
SELECT article, name, UnitID, Price, ProviderID, ProducerID, CategoryID, Discount, Sklad, opisanie, photo
FROM Product
WHERE id = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", _id.Value);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (!r.Read())
                        {
                            MessageBox.Show("Товар не найден.");
                            Close();
                            return;
                        }

                        SetText(txtArticle, r["article"]);
                        SetText(txtName, r["name"]);
                        SetText(txtPrice, r["Price"]);
                        SetText(txtDiscount, r["Discount"]);
                        SetText(txtStock, r["Sklad"]);
                        SetText(txtDesc, r["opisanie"]);

                        SetComboValue(cmbUnit, r["UnitID"]);
                        SetComboValue(cmbProvider, r["ProviderID"]);
                        SetComboValue(cmbProducer, r["ProducerID"]);
                        SetComboValue(cmbCategory, r["CategoryID"]);

                        _photoValue = r["photo"] == DBNull.Value ? "" : r["photo"].ToString();
                        LoadPhotoToPictureBox(_photoValue);
                    }
                }
            }
        }

        private void SetText(TextBox tb, object value)
        {
            string s = value == DBNull.Value ? "" : Convert.ToString(value);
            if (string.IsNullOrWhiteSpace(s))
            {
                tb.Text = (string)tb.Tag;
                tb.ForeColor = Color.FromArgb(140, 160, 180);
            }
            else
            {
                tb.Text = s;
                tb.ForeColor = Color.White;
            }
        }

        private void SetComboValue(ComboBox cb, object value)
        {
            if (value == DBNull.Value) return;
            cb.SelectedValue = Convert.ToInt32(value);
        }

        // ====== Фото ======
        private void BtnPickPhoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Images|*.png;*.jpg;*.jpeg;*.webp"
            };

            if (ofd.ShowDialog() != DialogResult.OK) return;

            try
            {
                string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                Directory.CreateDirectory(imagesDir);

                string ext = Path.GetExtension(ofd.FileName);
                string newName = "p_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ext;
                if (_maxPhoto > 0 && _maxPhoto != -1)
                    newName = SafeCut(newName, _maxPhoto);

                string dest = Path.Combine(imagesDir, newName);

                File.Copy(ofd.FileName, dest, true);

                _photoValue = newName;
                LoadPhotoToPictureBox(_photoValue);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки фото:\n" + ex.Message);
            }
        }

        private void LoadPhotoToPictureBox(string photoValue)
        {
            try
            {
                pbPhoto.Image = null;
                if (string.IsNullOrWhiteSpace(photoValue)) return;

                string path = photoValue;

                if (!File.Exists(path))
                {
                    string imagesDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                    path = Path.Combine(imagesDir, Path.GetFileName(photoValue));
                }

                if (!File.Exists(path)) return;

                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Image img = Image.FromStream(fs))
                {
                    pbPhoto.Image = new Bitmap(img);
                }
            }
            catch
            {
                pbPhoto.Image = null;
            }
        }

        // ✅ Получаем новый id (если id не Identity)
        private int GetNextProductId(SqlConnection con)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(id), 0) + 1 FROM Product", con))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // ====== Сохранение ======
        private void BtnSave_Click(object sender, EventArgs e)
        {
            string article = SafeCut(GetVal(txtArticle), _maxArticle);
            string name = SafeCut(GetVal(txtName), _maxName);
            string desc = SafeCut(GetVal(txtDesc), _maxDesc);
            _photoValue = SafeCut(_photoValue, _maxPhoto);

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введите название товара!");
                return;
            }

            if (!decimal.TryParse(GetVal(txtPrice), out decimal price) || price < 0)
            {
                MessageBox.Show("Цена введена неверно!");
                return;
            }

            int discount = 0;
            string dscStr = GetVal(txtDiscount);
            if (!string.IsNullOrWhiteSpace(dscStr))
            {
                if (!int.TryParse(dscStr, out discount) || discount < 0 || discount > 100)
                {
                    MessageBox.Show("Скидка должна быть числом 0..100");
                    return;
                }
            }

            if (!int.TryParse(GetVal(txtStock), out int stock) || stock < 0)
            {
                MessageBox.Show("Остаток введён неверно!");
                return;
            }

            int producerId = Convert.ToInt32(cmbProducer.SelectedValue);
            int providerId = Convert.ToInt32(cmbProvider.SelectedValue);
            int unitId = Convert.ToInt32(cmbUnit.SelectedValue);
            int categoryId = Convert.ToInt32(cmbCategory.SelectedValue);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                try
                {
                    con.Open();

                    if (_id == null)
                    {
                        // ✅ id обязателен -> генерируем
                        int newId = GetNextProductId(con);

                        string insertSql = @"
INSERT INTO Product (id, article, name, UnitID, Price, ProviderID, ProducerID, CategoryID, Discount, Sklad, opisanie, photo)
VALUES (@id, @article, @name, @unit, @price, @provider, @producer, @cat, @discount, @sklad, @opis, @photo)";

                        using (SqlCommand cmd = new SqlCommand(insertSql, con))
                        {
                            cmd.Parameters.AddWithValue("@id", newId);
                            cmd.Parameters.AddWithValue("@article", string.IsNullOrWhiteSpace(article) ? (object)DBNull.Value : article);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@unit", unitId);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@provider", providerId);
                            cmd.Parameters.AddWithValue("@producer", producerId);
                            cmd.Parameters.AddWithValue("@cat", categoryId);
                            cmd.Parameters.AddWithValue("@discount", discount);
                            cmd.Parameters.AddWithValue("@sklad", stock);
                            cmd.Parameters.AddWithValue("@opis", string.IsNullOrWhiteSpace(desc) ? (object)DBNull.Value : desc);
                            cmd.Parameters.AddWithValue("@photo", string.IsNullOrWhiteSpace(_photoValue) ? (object)DBNull.Value : _photoValue);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        string updateSql = @"
UPDATE Product SET
    article=@article,
    name=@name,
    UnitID=@unit,
    Price=@price,
    ProviderID=@provider,
    ProducerID=@producer,
    CategoryID=@cat,
    Discount=@discount,
    Sklad=@sklad,
    opisanie=@opis,
    photo=@photo
WHERE id=@id";

                        using (SqlCommand cmd = new SqlCommand(updateSql, con))
                        {
                            cmd.Parameters.AddWithValue("@id", _id.Value);
                            cmd.Parameters.AddWithValue("@article", string.IsNullOrWhiteSpace(article) ? (object)DBNull.Value : article);
                            cmd.Parameters.AddWithValue("@name", name);
                            cmd.Parameters.AddWithValue("@unit", unitId);
                            cmd.Parameters.AddWithValue("@price", price);
                            cmd.Parameters.AddWithValue("@provider", providerId);
                            cmd.Parameters.AddWithValue("@producer", producerId);
                            cmd.Parameters.AddWithValue("@cat", categoryId);
                            cmd.Parameters.AddWithValue("@discount", discount);
                            cmd.Parameters.AddWithValue("@sklad", stock);
                            cmd.Parameters.AddWithValue("@opis", string.IsNullOrWhiteSpace(desc) ? (object)DBNull.Value : desc);
                            cmd.Parameters.AddWithValue("@photo", string.IsNullOrWhiteSpace(_photoValue) ? (object)DBNull.Value : _photoValue);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения:\n" + ex.Message);
                }
            }
        }

        private string GetVal(TextBox tb)
        {
            string t = (tb.Text ?? "").Trim();
            if (t == (string)tb.Tag) return "";
            return t;
        }
    }
}