using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace AutoService
{
    public partial class Form1 : Form
    {
        private RepairingTask _task;
        private string pictPath;
        private string filename;

        // Элементы управления — создаются программно
        private TextBox tbStoreName;
        private Label lbStoreName;
        private Button bntCreateStore;
        private Label lbDBName;

        private TextBox tbUserNumber;
        private Label labelUserNumber;
        private Button btnBrowsePicture;
        private Button btnExtractPicture;

        public Form1()
        {
            InitializeComponent(); // Пустой метод — оставляем для совместимости
            InitializeControls();
        }

        private void InitializeComponent()
        {
            // Оставляем пустым — чтобы не было конфликтов
        }

        private void InitializeControls()
        {
            this.Text = "AutoService — Управление задачами";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimumSize = new Size(600, 500);

            int startX = 40;
            int startY = 40;
            int spacing = 30; // Отступ между блоками
            int controlWidth = 300;
            int labelWidth = 150;

            // === Блок 1: Имя хранилища ===
            lbStoreName = new Label
            {
                Text = "Имя базы данных (БД):",
                Location = new Point(startX, startY),
                Size = new Size(labelWidth, 25),
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) // ✅ Исправлено
            };
            this.Controls.Add(lbStoreName);

            tbStoreName = new TextBox
            {
                Location = new Point(startX + labelWidth + 10, startY),
                Size = new Size(controlWidth, 25),
                Font = new Font(FontFamily.GenericSansSerif, 10)
            };
            this.Controls.Add(tbStoreName);

            // === Блок 2: Кнопка создания хранилища ===
            bntCreateStore = new Button
            {
                Text = "Создать хранилище",
                Location = new Point(startX, startY + spacing),
                Size = new Size(200, 30),
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold), // ✅ Исправлено
                BackColor = Color.LightGreen
            };
            bntCreateStore.Click += bntCreateStore_Click;
            this.Controls.Add(bntCreateStore);

            // === Блок 3: Статус создания ===
            lbDBName = new Label
            {
                Text = "",
                Location = new Point(startX, startY + spacing * 2),
                Size = new Size(500, 20),
                ForeColor = Color.Green,
                Font = new Font(FontFamily.GenericSansSerif, 9, FontStyle.Italic) // ✅ Исправлено
            };
            this.Controls.Add(lbDBName);

            // === Блок 4: Номер задачи ===
            labelUserNumber = new Label
            {
                Text = "Номер задачи:",
                Location = new Point(startX, startY + spacing * 3),
                Size = new Size(labelWidth, 25),
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) // ✅ Исправлено
            };
            this.Controls.Add(labelUserNumber);

            tbUserNumber = new TextBox
            {
                Location = new Point(startX + labelWidth + 10, startY + spacing * 3),
                Size = new Size(150, 20),
                Font = new Font(FontFamily.GenericSansSerif, 10)
            };
            this.Controls.Add(tbUserNumber);

            // === Блок 5: Прикрепить картинку ===
            btnBrowsePicture = new Button
            {
                Text = "📁 Прикрепить картинку",
                Location = new Point(startX, startY + spacing * 4),
                Size = new Size(200, 30),
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold), // ✅ Исправлено
                BackColor = Color.LightBlue
            };
            btnBrowsePicture.Click += btnBrowsePicture_Click;
            this.Controls.Add(btnBrowsePicture);

            // === Блок 6: Выгрузить фото ===
            btnExtractPicture = new Button
            {
                Text = "📤 Выгрузить фото по номеру",
                Location = new Point(startX, startY + spacing * 5),
                Size = new Size(200, 30),
                Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold), // ✅ Исправлено
                BackColor = Color.LightSalmon
            };
            btnExtractPicture.Click += btnExtractPicture_Click;
            this.Controls.Add(btnExtractPicture);

            // === Блок 7: Подсказка ===
            var hintLabel = new Label
            {
                Text = "ℹ️ Сначала создайте хранилище.\nЗатем введите номер задачи и выберите фото для сохранения.\nПозже можно выгрузить фото по этому же номеру.",
                Location = new Point(startX, startY + spacing * 6),
                Size = new Size(500, 70),
                Font = new Font(FontFamily.GenericSansSerif, 9, FontStyle.Italic), // ✅ Исправлено
                ForeColor = Color.Gray,
                TextAlign = ContentAlignment.MiddleLeft
            };
            hintLabel.MaximumSize = new Size(500, 0);
            this.Controls.Add(hintLabel);
        }

        private void bntCreateStore_Click(object sender, EventArgs e)
        {
            filename = tbStoreName.Text.Trim();
            if (string.IsNullOrWhiteSpace(filename))
            {
                MessageBox.Show("Введите имя базы данных!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!filename.EndsWith(".db", StringComparison.OrdinalIgnoreCase))
                filename += ".db";

            try
            {
                _task = new RepairingTask();
                DBWorker.InitDBSQLite(filename, _task.InitQuery);
                lbDBName.Text = $"✅ Хранилище создано: {filename}";
                lbDBName.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                lbDBName.Text = $"❌ Ошибка: {ex.Message}";
                lbDBName.ForeColor = Color.Red;
            }
        }

        private void btnBrowsePicture_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filename))
            {
                MessageBox.Show("Сначала создайте хранилище!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png|JPEG|*.jpg;*.jpeg|PNG|*.png|Все файлы|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictPath = ofd.FileName;
                string userNumber = tbUserNumber.Text.Trim();
                if (string.IsNullOrEmpty(userNumber))
                {
                    MessageBox.Show("Введите номер задачи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                try
                {
                    DBWorker.AddPictureSQLite(filename, pictPath, userNumber, _task.AddPictQuery);
                    MessageBox.Show($"✅ Фото сохранено с номером: {userNumber}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnExtractPicture_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(filename))
            {
                MessageBox.Show("Сначала создайте хранилище!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string userNumber = tbUserNumber.Text.Trim();
            if (string.IsNullOrEmpty(userNumber))
            {
                MessageBox.Show("Введите номер задачи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "JPEG Image|*.jpg|PNG Image|*.png|All files|*.*";
            sfd.FileName = $"car_{userNumber}.jpg";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                bool success = DBWorker.ExtractPictureByNumber(filename, userNumber, sfd.FileName);
                if (success)
                {
                    MessageBox.Show($"✅ Фото выгружено: {sfd.FileName}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("❌ Фото с таким номером не найдено.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}