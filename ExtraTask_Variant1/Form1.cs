using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ExtraTask_Variant1
{
    // Власний клас виключення для перевірки коректності введених розмірів
    public class InvalidPrismException : Exception
    {
        public InvalidPrismException(string message) : base(message) { }
    }

    // Базовий абстрактний клас "Правильна призма"
    public abstract class TPrism
    {
        private double baseSide;
        private double height;

        public double BaseSide
        {
            get { return baseSide; }
            set
            {
                if (value <= 0)
                    throw new InvalidPrismException("Помилка: сторона основи призми має бути більшою за 0!");
                baseSide = value;
            }
        }

        public double Height
        {
            get { return height; }
            set
            {
                if (value <= 0)
                    throw new InvalidPrismException("Помилка: висота призми має бути більшою за 0!");
                height = value;
            }
        }

        // Абстрактна властивість для назви типу призми
        public abstract string PrismType { get; }

        public TPrism()
        {
            BaseSide = 1.0;
            Height = 1.0;
        }

        public TPrism(double baseSide, double height)
        {
            SetData(baseSide, height);
        }

        // Віртуальний метод вводу (встановлення) параметрів призми
        public virtual void SetData(double baseSide, double height)
        {
            BaseSide = baseSide;
            Height = height;
        }

        // Абстрактні методи для площі та периметра основи (реалізуються у нащадках)
        public abstract double GetBaseArea();
        public abstract double GetPerimeter();

        // Віртуальний метод обчислення площі повної поверхні призми: S = 2 * S_осн + P_осн * h
        public virtual double GetSurfaceArea()
        {
            return 2.0 * GetBaseArea() + GetPerimeter() * Height;
        }

        // Віртуальний метод обчислення об'єму призми: V = S_осн * h
        public virtual double GetVolume()
        {
            return GetBaseArea() * Height;
        }

        // Віртуальний метод виводу інформації про призму у вигляді рядка
        public virtual string GetInfo()
        {
            return string.Format("{0}: сторона a = {1:F2}, висота h = {2:F2}, S = {3:F2}, V = {4:F2}",
                PrismType, BaseSide, Height, GetSurfaceArea(), GetVolume());
        }
    }

    // Клас-нащадок: Правильна трикутна призма (в основі — рівносторонній трикутник)
    public class TPrism3 : TPrism
    {
        public override string PrismType
        {
            get { return "Трикутна призма (TPrism3)"; }
        }

        public TPrism3() : base() { }

        public TPrism3(double baseSide, double height) : base(baseSide, height) { }

        public override double GetBaseArea()
        {
            return (BaseSide * BaseSide * Math.Sqrt(3.0)) / 4.0;
        }

        public override double GetPerimeter()
        {
            return 3.0 * BaseSide;
        }
    }

    // Клас-нащадок: Правильна чотирикутна призма (в основі — квадрат)
    public class TPrism4 : TPrism
    {
        public override string PrismType
        {
            get { return "Чотирикутна призма (TPrism4)"; }
        }

        public TPrism4() : base() { }

        public TPrism4(double baseSide, double height) : base(baseSide, height) { }

        public override double GetBaseArea()
        {
            return BaseSide * BaseSide;
        }

        public override double GetPerimeter()
        {
            return 4.0 * BaseSide;
        }
    }

    // Головна форма застосунку Windows Forms
    public partial class Form1 : Form
    {
        // Клас-колекція List<TPrism> для поліморфного зберігання об'єктів призм
        private List<TPrism> prismsCollection;
        private TextBox txtSide3;
        private TextBox txtHeight3;
        private TextBox txtSide4;
        private TextBox txtHeight4;
        private TextBox txtCountM;
        private DataGridView dgvPrisms;
        private Label lblTotalVolume3;
        private Label lblTotalSurface4;

        public Form1()
        {
            InitializeComponent();
            prismsCollection = new List<TPrism>();
            SetupInterface();
        }

        private void SetupInterface()
        {
            this.Controls.Clear();
            this.Text = "Додаткове завдання (Варіант 1) — Правильні призми (TPrism)";
            this.Size = new Size(920, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Блок введення даних для трикутної призми
            GroupBox grpPrism3 = new GroupBox
            {
                Text = "Початкова трикутна призма (TPrism3)",
                Left = 15,
                Top = 15,
                Width = 290,
                Height = 115
            };

            Label lblSide3 = new Label { Text = "Сторона основи (a):", Left = 15, Top = 32, Width = 140 };
            txtSide3 = new TextBox { Left = 165, Top = 29, Width = 105, Text = "4" };

            Label lblHeight3 = new Label { Text = "Висота призми (h):", Left = 15, Top = 70, Width = 140 };
            txtHeight3 = new TextBox { Left = 165, Top = 67, Width = 105, Text = "5" };

            grpPrism3.Controls.AddRange(new Control[] { lblSide3, txtSide3, lblHeight3, txtHeight3 });

            // Блок введення даних для чотирикутної призми
            GroupBox grpPrism4 = new GroupBox
            {
                Text = "Початкова чотирикутна призма (TPrism4)",
                Left = 320,
                Top = 15,
                Width = 295,
                Height = 115
            };

            Label lblSide4 = new Label { Text = "Сторона основи (a):", Left = 15, Top = 32, Width = 140 };
            txtSide4 = new TextBox { Left = 165, Top = 29, Width = 110, Text = "3" };

            Label lblHeight4 = new Label { Text = "Висота призми (h):", Left = 15, Top = 70, Width = 140 };
            txtHeight4 = new TextBox { Left = 165, Top = 67, Width = 110, Text = "6" };

            grpPrism4.Controls.AddRange(new Control[] { lblSide4, txtSide4, lblHeight4, txtHeight4 });

            // Блок кількості m та кнопок керування
            GroupBox grpActions = new GroupBox
            {
                Text = "Параметри генерації",
                Left = 630,
                Top = 15,
                Width = 260,
                Height = 115
            };

            Label lblCountM = new Label { Text = "Кількість призм (m):", Left = 15, Top = 30, Width = 135 };
            txtCountM = new TextBox { Left = 155, Top = 27, Width = 85, Text = "4" };

            Button btnGenerate = new Button
            {
                Text = "Створити та обчислити",
                Left = 15,
                Top = 64,
                Width = 155,
                Height = 34
            };
            btnGenerate.Click += BtnGenerate_Click;

            Button btnClear = new Button
            {
                Text = "Очистити",
                Left = 178,
                Top = 64,
                Width = 65,
                Height = 34
            };
            btnClear.Click += BtnClear_Click;

            grpActions.Controls.AddRange(new Control[] { lblCountM, txtCountM, btnGenerate, btnClear });

            // Таблиця для відображення колекції призм
            dgvPrisms = new DataGridView
            {
                Left = 15,
                Top = 145,
                Width = 875,
                Height = 315,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvPrisms.Columns.Add("Index", "№");
            dgvPrisms.Columns.Add("Type", "Вид призми");
            dgvPrisms.Columns.Add("BaseSide", "Сторона основи (a)");
            dgvPrisms.Columns.Add("Height", "Висота (h)");
            dgvPrisms.Columns.Add("BaseArea", "Площа основи");
            dgvPrisms.Columns.Add("SurfaceArea", "Площа поверхні (S)");
            dgvPrisms.Columns.Add("Volume", "Об'єм (V)");
            dgvPrisms.Columns[0].FillWeight = 35;
            dgvPrisms.Columns[1].FillWeight = 150;

            // Панель результатів обчислень
            Panel pnlResults = new Panel
            {
                Left = 15,
                Top = 472,
                Width = 875,
                Height = 75,
                BorderStyle = BorderStyle.FixedSingle,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };

            lblTotalVolume3 = new Label
            {
                Text = "Сумарний об'єм трикутних призм (TPrism3): —",
                Left = 15,
                Top = 12,
                Width = 840,
                Font = new Font(this.Font.FontFamily, 10, FontStyle.Bold)
            };

            lblTotalSurface4 = new Label
            {
                Text = "Сума площ поверхні чотирикутних призм (TPrism4): —",
                Left = 15,
                Top = 40,
                Width = 840,
                Font = new Font(this.Font.FontFamily, 10, FontStyle.Bold)
            };

            pnlResults.Controls.AddRange(new Control[] { lblTotalVolume3, lblTotalSurface4 });

            this.Controls.AddRange(new Control[] { grpPrism3, grpPrism4, grpActions, dgvPrisms, pnlResults });
        }

        private double ParsePositiveDouble(string text, string fieldName)
        {
            string normalized = text.Trim().Replace(',', '.');
            double value;
            if (!double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                throw new InvalidPrismException($"Помилка введення: поле «{fieldName}» має містити число!");
            if (value <= 0)
                throw new InvalidPrismException($"Помилка: значення поля «{fieldName}» має бути більшим за 0!");
            return value;
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                double side3 = ParsePositiveDouble(txtSide3.Text, "Сторона трикутної призми");
                double height3 = ParsePositiveDouble(txtHeight3.Text, "Висота трикутної призми");
                double side4 = ParsePositiveDouble(txtSide4.Text, "Сторона чотирикутної призми");
                double height4 = ParsePositiveDouble(txtHeight4.Text, "Висота чотирикутної призми");

                int m;
                if (!int.TryParse(txtCountM.Text.Trim(), out m))
                    throw new InvalidPrismException("Помилка введення: кількість призм m має бути цілим числом!");
                if (m <= 0)
                    throw new InvalidPrismException("Помилка: кількість призм m має бути більшою за 0!");

                prismsCollection.Clear();

                // 1. Поступове створення m трикутних призм (об'єм кожної наступної на 5 більший за попередню)
                TPrism3 firstPrism3 = new TPrism3(side3, height3);
                prismsCollection.Add(firstPrism3);

                double currentVolume3 = firstPrism3.GetVolume();
                double baseArea3 = firstPrism3.GetBaseArea();

                for (int i = 1; i < m; i++)
                {
                    currentVolume3 += 5.0;
                    double nextHeight3 = currentVolume3 / baseArea3;
                    prismsCollection.Add(new TPrism3(side3, nextHeight3));
                }

                // 2. Поступове створення m чотирикутних призм (об'єм кожної наступної на 5 більший за попередню)
                TPrism4 firstPrism4 = new TPrism4(side4, height4);
                prismsCollection.Add(firstPrism4);
                double currentVolume4 = firstPrism4.GetVolume();
                double baseArea4 = firstPrism4.GetBaseArea();

                for (int i = 1; i < m; i++)
                {
                    currentVolume4 += 5.0;
                    double nextHeight4 = currentVolume4 / baseArea4;
                    prismsCollection.Add(new TPrism4(side4, nextHeight4));
                }

                // 3. Виведення колекції у таблицю та підрахунок шуканих сум
                dgvPrisms.Rows.Clear();
                double sumVolume3 = 0.0;
                double sumSurface4 = 0.0;

                for (int i = 0; i < prismsCollection.Count; i++)
                {
                    TPrism prism = prismsCollection[i];
                    double baseArea = prism.GetBaseArea();
                    double surfaceArea = prism.GetSurfaceArea();
                    double volume = prism.GetVolume();

                    dgvPrisms.Rows.Add(
                        i + 1,
                        prism.PrismType,
                        prism.BaseSide.ToString("F2"),
                        prism.Height.ToString("F4"),
                        baseArea.ToString("F2"),
                        surfaceArea.ToString("F2"),
                        volume.ToString("F2")
                    );

                    if (prism is TPrism3)
                    {
                        sumVolume3 += volume;
                    }
                    if (prism is TPrism4)
                    {
                        sumSurface4 += surfaceArea;
                    }
                }

                lblTotalVolume3.Text = $"Сумарний об'єм трикутних призм (TPrism3): {sumVolume3:F2}";
                lblTotalSurface4.Text = $"Сума площ поверхні чотирикутних призм (TPrism4): {sumSurface4:F2}";
            }
            catch (InvalidPrismException ex)
            {
                MessageBox.Show(ex.Message, "Помилка введення даних", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Системна помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            prismsCollection.Clear();
            dgvPrisms.Rows.Clear();
            lblTotalVolume3.Text = "Сумарний об'єм трикутних призм (TPrism3): —";
            lblTotalSurface4.Text = "Сума площ поверхні чотирикутних призм (TPrism4): —";
        }
    }
}