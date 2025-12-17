using System.Net;
using System.Xml.Linq;
using System;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Security.AccessControl;

namespace HashTable_SAOD
{
    public partial class MainForm : Form
    {
        private PhoneHashTable? pht;
        private Chart? chart;
        int[]? coeff;
        private readonly TextBox[] TB_COEFFS;

        public MainForm()
        {
            InitializeComponent();
            TB_COEFFS = [tbCoeff1, tbCoeff2, tbCoeff3, tbCoeff4, tbCoeff5];
            coeff = GetCoeff();
            btnReadFile.Enabled = false;
        }

        private void UpdateChart()
        {
            if (pht == null)
            {
                MessageBox.Show("Таблица не инициализирована", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            chart = new Chart();
            chart.Dock = DockStyle.Fill;

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.Title = "N";
            area.AxisY.Title = "Collisions";
            chart.ChartAreas.Add(area);

            Series series = new Series("Data");
            series.ChartType = SeriesChartType.Column;
            series.ChartArea = "MainArea";

            int[] stat = pht.GetCollisionStats();

            for (int i = 0; i < stat.Length; i++)
            {
                series.Points.AddXY(i, stat[i]);
            }

            chart.Series.Add(series);

            pnlChart.Controls.Clear();
            pnlChart.Controls.Add(chart);
        }



        private int[]? GetCoeff()
        {
            int[] coeff = new int[5];
            for (int i = 0; i < 5; i++)
            {
                if (String.IsNullOrEmpty(TB_COEFFS[i].Text))
                {
                    TB_COEFFS[i].Focus();
                    return null;
                }
                coeff[i] = Int32.Parse(TB_COEFFS[i].Text);
            }
            return coeff;
        }

        public (string phone, string name, string address) ParseSubscriberLine(string line)
        {
            // Телефон всегда первые 5 символов
            string phone = line.Length >= 5 ? line.Substring(0, 5).Trim() : "00000";

            // Остаток строки после телефона
            string rest = line.Length > 5 ? line.Substring(5).Trim() : "";

            string name = "НЕ УКАЗАНО";
            string address = "НЕ УКАЗАНО";

            if (!string.IsNullOrWhiteSpace(rest))
            {
                int doubleSpaceIndex = rest.IndexOf("  ", StringComparison.Ordinal);

                if (doubleSpaceIndex >= 0)
                {
                    name = rest.Substring(0, doubleSpaceIndex).Trim();
                    address = rest.Substring(doubleSpaceIndex).Trim();
                }
                else
                {
                    // Если нет двойного пробела, пробуем найти переход
                    // Считаем что адрес начинается с улицы (типичные начала: "просп.", "ул.", "акад.", и т.д.)
                    // Это сложно определить точно, поэтому в простом случае считаем все адресом

                    // Проверим, есть ли разделение на два слова
                    string[] parts = rest.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if (parts.Length >= 2)
                    {
                        // Пробуем определить, где кончается имя
                        // Для простоты считаем, что имя - первое слово, остальное - адрес
                        name = parts[0];
                        address = rest.Substring(rest.IndexOf(parts[1], StringComparison.Ordinal)).Trim();
                    }
                    else
                    {
                        // Только одно слово - скорее всего это адрес (если нет имени)
                        // Но проверим, может это имя
                        if (rest.Contains(".") || (rest.Length <= 30 && !rest.Contains("просп") && !rest.Contains("акад")))
                        {
                            name = rest;
                        }
                        else
                        {
                            address = rest;
                        }
                    }
                }

                // Если имя пустое или слишком длинное (скорее всего это адрес)
                if (string.IsNullOrWhiteSpace(name) || name.Length > 50 || name.Contains("просп") || name.Contains("акад"))
                {
                    address = name;
                    name = "НЕ УКАЗАНО";
                }
            }

            // Очистка от лишних пробелов
            phone = phone.Trim();
            name = name.Trim();
            address = address.Trim();

            // Замена пустых значений на заглушки
            if (string.IsNullOrWhiteSpace(name)) name = "НЕ УКАЗАНО";
            if (string.IsNullOrWhiteSpace(address)) address = "НЕ УКАЗАНО";

            return (phone, name, address);
        }

        private void AddSubscriber(string line)
        {
            var (phone, name, address) = ParseSubscriberLine(line);
            Subscriber subscriber = new Subscriber(phone, name, address);

            if (pht == null)
            {
                MessageBox.Show("Хэш-таблица не инициализирована. Невозможно добавить элемент", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            pht.Add(subscriber);
        }

        private void UpdateOutput()
        {
            if (pht == null)
            {
                return;
            }

            tbConsole.Clear();
            tbConsole.Text = pht.ToString();
        }

        private void btnTableInit_Click(object sender, EventArgs e)
        {
            int[] coeffs = GetCoeff();
            if (coeffs != null)
            {
                int size;
                bool parseResult = Int32.TryParse(tbSize.Text, out size);
                if (!parseResult)
                {
                    MessageBox.Show("Не удалось спарсить начальный размер таблицы. Установлено значение по умолчанию - 100 элементов", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    size = 100;
                }
                bool isExtendable = cbExtendable.Checked;
                pht = new PhoneHashTable(coeffs, size, isExtendable);

                string extandableStr = isExtendable ? "Да" : "Нет";
                string coeffsStr = "";
                foreach (var coeff in coeffs)
                {
                    coeffsStr += coeff.ToString() + " ";
                }

                MessageBox.Show($"Инициализирована таблица:\r\nНачальный размер: {size}\r\nКоэффициенты: {coeffsStr}\r\nАвтоматически расширяемая: {extandableStr}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnTableInit.BackColor = Color.DarkSeaGreen;
            }
            btnReadFile.Enabled = true;
            gbFind.Enabled = true;
        }

        private void UpdateInfo()
        {
            List<string> info = new List<string>();
            info.Add($"Размер таблицы {pht.N}");
            info.Add($"Количество элементов: {pht.Count}");
            info.Add($"Коэффициент заполненности: {pht.LoadFactor}");
            lblInfo.Text = string.Join(Environment.NewLine, info);
        }

        private void btnReadFile_Click(object sender, EventArgs e)
        {
            string path = "./data/astra.txt";

            if (pht == null)
            {
                MessageBox.Show("Таблица не инициализирована", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var lines = File.ReadLines(path, Encoding.UTF8);

                foreach (string line in lines)
                {
                    AddSubscriber(line);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка чтения файла: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            UpdateOutput();
            UpdateChart();
            UpdateInfo();
        }

        private void settings_Changed(object sender, EventArgs e)
        {
            btnTableInit.BackColor = Color.IndianRed;
            pht = null;
            btnReadFile.Enabled = false;
            gbFind.Enabled = false;
        }

        Random rand = new Random();
        private void btnRandCoeff_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < coeff.Length; i++)
            {
                TB_COEFFS[i].Text = PrimeGenerator.GeneratePrimes(rand.Next(1000, 10000)).Take(1).First().ToString();
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string phone = tbPhone.Text;
            try
            {
                Subscriber subscriber = pht.Find(phone);
                tbFound.Text = subscriber != null ? subscriber.ToStringFull() : "Абонент не найден";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show($"Ошибка поиска: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
    }
}
