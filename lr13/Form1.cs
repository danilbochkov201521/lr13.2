using System;
using System.Drawing;
using System.Windows.Forms;

namespace FormulaCalculatorApp
{
    public partial class Form1 : Form
    {
        // Панели для переключения между формулами
        private Panel panelMainMenu;
        private Panel panelFormula1;
        private Panel panelFormula2;

        // Элементы для главного меню
        private Button btnFormula1;
        private Button btnFormula2;
        private Button btnAbout;
        private Button btnExit;

        // Элементы для формулы 1
        private TextBox txtX;
        private TextBox txtP;
        private TextBox txtTerms;
        private Button btnCalculate1;
        private Button btnBack1;
        private Label lblResult1;
        private ListBox lstTerms;

        // Элементы для формулы 2
        private TextBox txtN;
        private TextBox txtR;
        private TextBox txtA;
        private Button btnCalculate2;
        private Button btnBack2;
        private Label lblResult2;
        private ProgressBar progressBar;

        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            this.Text = "Калькулятор формул";
            this.ClientSize = new Size(600, 500);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(240, 245, 249);

            CreateMainMenu();
            CreateFormula1Panel();
            CreateFormula2Panel();

            // Показываем главное меню при запуске
            ShowMainMenu();
        }

        private void CreateMainMenu()
        {
            panelMainMenu = new Panel();
            panelMainMenu.Size = new Size(560, 460);
            panelMainMenu.Location = new Point(20, 20);
            panelMainMenu.BackColor = Color.White;
            panelMainMenu.BorderStyle = BorderStyle.FixedSingle;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "КАЛЬКУЛЯТОР ФОРМУЛ";
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(41, 128, 185);
            lblTitle.Size = new Size(540, 40);
            lblTitle.Location = new Point(10, 30);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Описание
            Label lblDescription = new Label();
            lblDescription.Text = "Выберите формулу для расчёта:\n\n" +
                "1. Z = -X/2 + pX²/6 - p²X³/24 + p³X⁴/120 - ...\n" +
                "2. Z = Σ Σ (i² + a·j²) / (i³ + j³) для i=1..N, j=1..R";
            lblDescription.Font = new Font("Segoe UI", 10);
            lblDescription.ForeColor = Color.FromArgb(52, 73, 94);
            lblDescription.Size = new Size(520, 100);
            lblDescription.Location = new Point(20, 90);

            // Кнопка формулы 1
            btnFormula1 = new Button();
            btnFormula1.Text = "Формула 1";
            btnFormula1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnFormula1.ForeColor = Color.White;
            btnFormula1.BackColor = Color.FromArgb(41, 128, 185);
            btnFormula1.FlatStyle = FlatStyle.Flat;
            btnFormula1.FlatAppearance.BorderSize = 0;
            btnFormula1.Size = new Size(220, 45);
            btnFormula1.Location = new Point(170, 200);
            btnFormula1.Click += (s, e) => ShowFormula1();

            // Кнопка формулы 2
            btnFormula2 = new Button();
            btnFormula2.Text = "Формула 2";
            btnFormula2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnFormula2.ForeColor = Color.White;
            btnFormula2.BackColor = Color.FromArgb(39, 174, 96);
            btnFormula2.FlatStyle = FlatStyle.Flat;
            btnFormula2.FlatAppearance.BorderSize = 0;
            btnFormula2.Size = new Size(220, 45);
            btnFormula2.Location = new Point(170, 260);
            btnFormula2.Click += (s, e) => ShowFormula2();

        

            // Кнопка "Выход"
            btnExit = new Button();
            btnExit.Text = "Выход";
            btnExit.Font = new Font("Segoe UI", 10);
            btnExit.ForeColor = Color.White;
            btnExit.BackColor = Color.FromArgb(231, 76, 60);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Size = new Size(120, 35);
            btnExit.Location = new Point(400, 340);
            btnExit.Click += (s, e) => ExitApplication();

            // Добавление элементов на панель
            panelMainMenu.Controls.AddRange(new Control[] {
                lblTitle, lblDescription, btnFormula1, btnFormula2, btnAbout, btnExit
            });

            this.Controls.Add(panelMainMenu);
        }

        private void CreateFormula1Panel()
        {
            panelFormula1 = new Panel();
            panelFormula1.Size = new Size(560, 460);
            panelFormula1.Location = new Point(20, 20);
            panelFormula1.BackColor = Color.White;
            panelFormula1.BorderStyle = BorderStyle.FixedSingle;
            panelFormula1.Visible = false;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "ФОРМУЛА 1\nZ = -X/2 + pX²/6 - p²X³/24 + p³X⁴/120 - ...";
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(41, 128, 185);
            lblTitle.Size = new Size(540, 60);
            lblTitle.Location = new Point(10, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Поле X
            Label lblX = new Label();
            lblX.Text = "Введите X:";
            lblX.Location = new Point(40, 100);
            lblX.Size = new Size(150, 25);

            txtX = new TextBox();
            txtX.Location = new Point(200, 100);
            txtX.Size = new Size(300, 25);
            txtX.Font = new Font("Segoe UI", 10);

            // Поле p
            Label lblP = new Label();
            lblP.Text = "Введите p:";
            lblP.Location = new Point(40, 140);
            lblP.Size = new Size(150, 25);

            txtP = new TextBox();
            txtP.Location = new Point(200, 140);
            txtP.Size = new Size(300, 25);
            txtP.Font = new Font("Segoe UI", 10);

            // Поле количества членов
            Label lblTerms = new Label();
            lblTerms.Text = "Количество членов (1-10):";
            lblTerms.Location = new Point(40, 180);
            lblTerms.Size = new Size(150, 25);

            txtTerms = new TextBox();
            txtTerms.Location = new Point(200, 180);
            txtTerms.Size = new Size(300, 25);
            txtTerms.Font = new Font("Segoe UI", 10);
            txtTerms.Text = "5";

            // Кнопка расчета
            btnCalculate1 = new Button();
            btnCalculate1.Text = "РАССЧИТАТЬ";
            btnCalculate1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCalculate1.ForeColor = Color.White;
            btnCalculate1.BackColor = Color.FromArgb(41, 128, 185);
            btnCalculate1.FlatStyle = FlatStyle.Flat;
            btnCalculate1.FlatAppearance.BorderSize = 0;
            btnCalculate1.Size = new Size(200, 45);
            btnCalculate1.Location = new Point(180, 220);
            btnCalculate1.Click += (s, e) => CalculateFormula1();

            // ListBox для членов ряда
            lstTerms = new ListBox();
            lstTerms.Location = new Point(40, 280);
            lstTerms.Size = new Size(480, 120);
            lstTerms.Font = new Font("Consolas", 9);

            // Результат
            lblResult1 = new Label();
            lblResult1.Text = "Результат:";
            lblResult1.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            lblResult1.ForeColor = Color.FromArgb(39, 174, 96);
            lblResult1.Location = new Point(40, 410);
            lblResult1.Size = new Size(480, 30);

            // Кнопка "Назад"
            btnBack1 = new Button();
            btnBack1.Text = "НАЗАД В МЕНЮ";
            btnBack1.Font = new Font("Segoe UI", 10);
            btnBack1.ForeColor = Color.FromArgb(52, 73, 94);
            btnBack1.BackColor = Color.FromArgb(236, 240, 241);
            btnBack1.FlatStyle = FlatStyle.Flat;
            btnBack1.FlatAppearance.BorderSize = 0;
            btnBack1.Size = new Size(150, 35);
            btnBack1.Location = new Point(205, 420);
            btnBack1.Click += (s, e) => ShowMainMenu();

            panelFormula1.Controls.AddRange(new Control[] {
                lblTitle, lblX, txtX, lblP, txtP, lblTerms, txtTerms,
                btnCalculate1, lstTerms, lblResult1, btnBack1
            });

            this.Controls.Add(panelFormula1);
        }

        private void CreateFormula2Panel()
        {
            panelFormula2 = new Panel();
            panelFormula2.Size = new Size(560, 460);
            panelFormula2.Location = new Point(20, 20);
            panelFormula2.BackColor = Color.White;
            panelFormula2.BorderStyle = BorderStyle.FixedSingle;
            panelFormula2.Visible = false;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "ФОРМУЛА 2\nZ = Σ Σ (i² + a·j²) / (i³ + j³)\nдля i=1..N, j=1..R";
            lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(39, 174, 96);
            lblTitle.Size = new Size(540, 80);
            lblTitle.Location = new Point(10, 20);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // Поле N
            Label lblN = new Label();
            lblN.Text = "Введите N (1-100):";
            lblN.Location = new Point(40, 120);
            lblN.Size = new Size(150, 25);

            txtN = new TextBox();
            txtN.Location = new Point(200, 120);
            txtN.Size = new Size(300, 25);
            txtN.Font = new Font("Segoe UI", 10);
            txtN.Text = "10";

            // Поле R
            Label lblR = new Label();
            lblR.Text = "Введите R (1-100):";
            lblR.Location = new Point(40, 160);
            lblR.Size = new Size(150, 25);

            txtR = new TextBox();
            txtR.Location = new Point(200, 160);
            txtR.Size = new Size(300, 25);
            txtR.Font = new Font("Segoe UI", 10);
            txtR.Text = "10";

            // Поле a
            Label lblA = new Label();
            lblA.Text = "Введите a:";
            lblA.Location = new Point(40, 200);
            lblA.Size = new Size(150, 25);

            txtA = new TextBox();
            txtA.Location = new Point(200, 200);
            txtA.Size = new Size(300, 25);
            txtA.Font = new Font("Segoe UI", 10);
            txtA.Text = "1.0";

            // ProgressBar
            progressBar = new ProgressBar();
            progressBar.Location = new Point(40, 240);
            progressBar.Size = new Size(480, 20);
            progressBar.Style = ProgressBarStyle.Continuous;
            progressBar.Visible = false;

            // Кнопка расчета
            btnCalculate2 = new Button();
            btnCalculate2.Text = "РАССЧИТАТЬ";
            btnCalculate2.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            btnCalculate2.ForeColor = Color.White;
            btnCalculate2.BackColor = Color.FromArgb(39, 174, 96);
            btnCalculate2.FlatStyle = FlatStyle.Flat;
            btnCalculate2.FlatAppearance.BorderSize = 0;
            btnCalculate2.Size = new Size(200, 45);
            btnCalculate2.Location = new Point(180, 270);
            btnCalculate2.Click += (s, e) => CalculateFormula2();

            // Результат
            lblResult2 = new Label();
            lblResult2.Text = "Результат появится здесь";
            lblResult2.Font = new Font("Segoe UI", 11);
            lblResult2.ForeColor = Color.FromArgb(52, 73, 94);
            lblResult2.Location = new Point(40, 330);
            lblResult2.Size = new Size(480, 80);
            lblResult2.TextAlign = ContentAlignment.MiddleCenter;

            // Кнопка "Назад"
            btnBack2 = new Button();
            btnBack2.Text = "НАЗАД В МЕНЮ";
            btnBack2.Font = new Font("Segoe UI", 10);
            btnBack2.ForeColor = Color.FromArgb(52, 73, 94);
            btnBack2.BackColor = Color.FromArgb(236, 240, 241);
            btnBack2.FlatStyle = FlatStyle.Flat;
            btnBack2.FlatAppearance.BorderSize = 0;
            btnBack2.Size = new Size(150, 35);
            btnBack2.Location = new Point(205, 410);
            btnBack2.Click += (s, e) => ShowMainMenu();

            panelFormula2.Controls.AddRange(new Control[] {
                lblTitle, lblN, txtN, lblR, txtR, lblA, txtA,
                progressBar, btnCalculate2, lblResult2, btnBack2
            });

            this.Controls.Add(panelFormula2);
        }

        private void ShowMainMenu()
        {
            panelMainMenu.Visible = true;
            panelFormula1.Visible = false;
            panelFormula2.Visible = false;
        }

        private void ShowFormula1()
        {
            panelMainMenu.Visible = false;
            panelFormula1.Visible = true;
            panelFormula2.Visible = false;

            // Сброс полей
            txtX.Text = "";
            txtP.Text = "";
            txtTerms.Text = "5";
            lstTerms.Items.Clear();
            lblResult1.Text = "Результат:";
        }

        private void ShowFormula2()
        {
            panelMainMenu.Visible = false;
            panelFormula1.Visible = false;
            panelFormula2.Visible = true;

            // Сброс полей
            txtN.Text = "10";
            txtR.Text = "10";
            txtA.Text = "1.0";
            progressBar.Visible = false;
            lblResult2.Text = "Результат появится здесь";
        }

        private void CalculateFormula1()
        {
            try
            {
                double X = double.Parse(txtX.Text);
                double p = double.Parse(txtP.Text);
                int termsCount = int.Parse(txtTerms.Text);

                if (termsCount < 1 || termsCount > 10)
                {
                    throw new ArgumentException("Количество членов должно быть от 1 до 10");
                }

                double result = 0;
                lstTerms.Items.Clear();

                for (int i = 1; i <= termsCount; i++)
                {
                    double term = CalculateTerm(i, X, p);
                    result += term;

                    string sign = term >= 0 ? "+" : "-";
                    lstTerms.Items.Add($"Член {i}: {sign} {Math.Abs(term):F10}");
                }

                lblResult1.Text = $"Результат: Z = {result:F10}";
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: введены некорректные числовые значения",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (OverflowException)
            {
                MessageBox.Show("Ошибка: переполнение при расчете",
                    "Ошибка вычисления", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private double CalculateTerm(int n, double X, double p)
        {
            double sign = (n % 2 == 0) ? 1 : -1;
            double numerator = Math.Pow(p, n - 1) * Math.Pow(X, n);
            double denominator = Factorial(n + 1);

            return sign * numerator / denominator;
        }

        private long Factorial(int n)
        {
            long result = 1;
            for (int i = 2; i <= n; i++)
            {
                result *= i;
            }
            return result;
        }

        private async void CalculateFormula2()
        {
            try
            {
                int N = int.Parse(txtN.Text);
                int R = int.Parse(txtR.Text);
                double a = double.Parse(txtA.Text);

                if (N < 1 || N > 100 || R < 1 || R > 100)
                {
                    throw new ArgumentException("N и R должны быть в диапазоне от 1 до 100");
                }

                // Показываем прогресс-бар
                progressBar.Visible = true;
                progressBar.Value = 0;
                progressBar.Maximum = N * R;

                double sum = 0;
                int calculations = 0;

                // Используем Task для асинхронного расчета
                await System.Threading.Tasks.Task.Run(() =>
                {
                    for (int i = 1; i <= N; i++)
                    {
                        for (int j = 1; j <= R; j++)
                        {
                            double denominator = Math.Pow(i, 3) + Math.Pow(j, 3);

                            if (Math.Abs(denominator) < 1e-10)
                            {
                                continue;
                            }

                            double term = (Math.Pow(i, 2) + a * Math.Pow(j, 2)) / denominator;
                            sum += term;
                            calculations++;

                            // Обновляем прогресс-бар
                            this.Invoke(new Action(() =>
                            {
                                progressBar.Value++;
                            }));
                        }
                    }
                });

                lblResult2.Text = $"Результат: Z = {sum:F6}\n" +
                                $"Вычислено слагаемых: {calculations}\n" +
                                $"Среднее значение: {(calculations > 0 ? (sum / calculations) : 0):F6}";

                progressBar.Visible = false;
            }
            catch (FormatException)
            {
                MessageBox.Show("Ошибка: введены некорректные числовые значения",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBar.Visible = false;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBar.Visible = false;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("Ошибка: деление на ноль",
                    "Ошибка вычисления", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBar.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                progressBar.Visible = false;
            }
        }

        private void ShowAbout()
        {
            MessageBox.Show(
                "Калькулятор формул v1.0\n\n" +
                "Формула 1: Z = -X/2 + pX²/6 - p²X³/24 + p³X⁴/120 - ...\n" +
                "Формула 2: Z = Σ Σ (i² + a·j²) / (i³ + j³)\n\n" +
                "Разработано для индивидуального задания\n" +
                "с механизмом перехвата исключений",
                "О программе",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void ExitApplication()
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}