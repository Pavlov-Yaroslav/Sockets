using System;
using System.Drawing;
using System.Net.Sockets;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CPUController;

namespace WindowApp
{
    /// <summary>
    /// Главная форма приложения. Реализует подключение к серверу
    /// и отображение графиков температуры и давления в реальном времени.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// Инициализирует новый экземпляр главной формы приложения.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>Сетевой поток для обмена данными с сервером.</summary>
        public NetworkStream stream;

        /// <summary>Клиент для установки TCP-соединения с сервером.</summary>
        public Client client;

        /// <summary>Таймер для периодического обновления графика температуры.</summary>
        public Timer timerT;

        /// <summary>Таймер для периодического обновления графика давления.</summary>
        public Timer timerP;

        /// <summary>Серия данных для отображения температуры на графике.</summary>
        private Series tempetureSeries;

        /// <summary>Серия данных для отображения давления на графике.</summary>
        private Series pressureSeries;

        /// <summary>
        /// Инициализирует график температуры и запускает таймер его обновления.
        /// </summary>
        private void ShowTempeture()
        {
            TempetureGraph.Series.Clear();

            tempetureSeries = new Series("Температура процессора (°C)");
            tempetureSeries.ChartType = SeriesChartType.Line;
            tempetureSeries.Color = Color.Red;
            tempetureSeries.BorderWidth = 2;
            tempetureSeries.XValueType = ChartValueType.DateTime;

            TempetureGraph.Series.Add(tempetureSeries);

            // Настройка формата оси X для отображения времени.
            TempetureGraph.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            TempetureGraph.ChartAreas[0].AxisX.Interval = 1;
            TempetureGraph.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            timerT = new Timer();
            timerT.Interval = 1000;
            timerT.Tick += Timer_Tempeture;
            timerT.Start();
        }

        /// <summary>
        /// Округляет дату и время до целых секунд.
        /// </summary>
        /// <param name="dt">Исходное значение даты и времени.</param>
        /// <returns>Дата и время с обнулёнными миллисекундами.</returns>
        private DateTime RoundToSecond(DateTime dt)
        {
            return new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);
        }

        /// <summary>
        /// Обработчик события таймера температуры. Запрашивает актуальное значение
        /// температуры с сервера и добавляет точку на график, удаляя устаревшие данные.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void Timer_Tempeture(object sender, EventArgs e)
        {
            string data = client.GetTempeture(stream);

            // Разбор строки ответа сервера для извлечения числового значения.
            string[] parts = data.Split(new string[] { ": " }, StringSplitOptions.None);
            string[] parts2 = parts[1].Split('°');

            double value = double.Parse(parts2[0]);

            DateTime now = RoundToSecond(DateTime.Now);
            tempetureSeries.Points.AddXY(now, value);

            // Удаление точек старше 10 секунд для скользящего окна графика.
            while (tempetureSeries.Points.Count > 0)
            {
                DateTime oldest = DateTime.FromOADate(tempetureSeries.Points[0].XValue);

                if ((now - oldest).TotalSeconds > 10)
                { 
                    tempetureSeries.Points.RemoveAt(0);
                }
                else
                { 
                    break;
                }
                   
            }

            // Обновление видимого диапазона оси X.
            TempetureGraph.ChartAreas[0].AxisX.Minimum = now.AddSeconds(-10).ToOADate();
            TempetureGraph.ChartAreas[0].AxisX.Maximum = now.ToOADate();
        }

        /// <summary>
        /// Инициализирует график атмосферного давления и запускает таймер его обновления.
        /// </summary>
        private void ShowPressure()
        {
            PressureGraph.Series.Clear();

            pressureSeries = new Series("Атмосферное давление (атм)");
            pressureSeries.ChartType = SeriesChartType.Line;
            pressureSeries.Color = Color.Blue;
            pressureSeries.BorderWidth = 2;
            pressureSeries.XValueType = ChartValueType.DateTime;

            PressureGraph.Series.Add(pressureSeries);

            // Настройка формата оси X для отображения времени.
            PressureGraph.ChartAreas[0].AxisX.LabelStyle.Format = "HH:mm:ss";
            PressureGraph.ChartAreas[0].AxisX.Interval = 1;
            PressureGraph.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Seconds;

            timerP = new Timer();
            timerP.Interval = 1000;
            timerP.Tick += Timer_Pressure;
            timerP.Start();
        }

        /// <summary>
        /// Обработчик события таймера давления. Запрашивает актуальное значение
        /// давления с сервера и добавляет точку на график, удаляя устаревшие данные.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void Timer_Pressure(object sender, EventArgs e)
        {
            string data = client.GetPressure(stream);

            // Разбор строки ответа сервера для извлечения числового значения.
            string[] parts = data.Split(new string[] { ": " }, StringSplitOptions.None);
            string[] parts2 = parts[1].Split(' ');

            double value = double.Parse(parts2[0]);

            DateTime now = RoundToSecond(DateTime.Now);
            pressureSeries.Points.AddXY(now, value);

            // Удаление точек старше 10 секунд для скользящего окна графика.
            while (pressureSeries.Points.Count > 0)
            {
                DateTime oldest = DateTime.FromOADate(pressureSeries.Points[0].XValue);
                if ((now - oldest).TotalSeconds > 10)
                    pressureSeries.Points.RemoveAt(0);
                else
                    break;
            }

            // Обновление видимого диапазона оси X.
            PressureGraph.ChartAreas[0].AxisX.Minimum = now.AddSeconds(-10).ToOADate();
            PressureGraph.ChartAreas[0].AxisX.Maximum = now.ToOADate();
        }

        /// <summary>
        /// Обработчик нажатия кнопки «Подключить».
        /// Устанавливает соединение с сервером и запускает графики.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void ConnectToServer_Click(object sender, EventArgs e)
        {
            try
            {
                string ipAddress = ipEntry.Text;
                string port = portEntry.Text;
                string fullAddress = ipAddress + ":" + port;

                client = new Client();
                stream = client.Connect(fullAddress);

                MessageBox.Show("Соединение с сервером установлено!", "Подключение");

                ConnectToServer.Enabled = false;
                Btn_Disconnect.Enabled = true;
                ShowPressure();
                ShowTempeture();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки «Отключить».
        /// Останавливает таймеры, закрывает соединение и сбрасывает состояние кнопок.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            try
            {
                client.TcpClient.Close();
                timerT.Stop();
                timerP.Stop();
                client = null;
                stream = null;
                ConnectToServer.Enabled = true;
                Btn_Disconnect.Enabled = false;
                MessageBox.Show($"Соединение прервано", "Отключение");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Отключение");
            }
        }

        private void ipEntry_TextChanged(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void portEntry_TextChanged(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}