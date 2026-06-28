using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using System.Xml.Linq;
using CPUController;

namespace ClientApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml.
    /// Реализует подключение к серверу, отображение состояния устройств и управление таймером опроса.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Инициализирует новый экземпляр главного окна приложения.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>Сетевой поток для обмена данными с сервером.</summary>
        public NetworkStream stream;

        /// <summary>Клиент для установки TCP-соединения с сервером.</summary>
        public Client client;

        /// <summary>Таймер для периодического опроса состояния устройств.</summary>
        private DispatcherTimer timer;

        /// <summary>Список устройств, полученных из конфигурационного файла.</summary>
        private static List<Device> s_devices = new List<Device>();

        /// <summary>Количество устройств.</summary>
        private static int s_units;

        /// <summary>Строковое представление количества устройств для передачи на сервер.</summary>
        private static string s_unitsInfo;

        /// <summary>Список кнопок, отображающих состояние устройств на панели.</summary>
        public List<Button> buttons = new List<Button>();

        /// <summary>
        /// Инициализирует и запускает таймер периодического опроса состояния устройств.
        /// Интервал опроса составляет 2 секунды.
        /// </summary>
        private void StartTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += PrintInfo;
            timer.Start();
        }

        /// <summary>
        /// Обработчик события таймера. Запрашивает состояние устройств с сервера
        /// и обновляет цвет соответствующих кнопок на панели.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void PrintInfo(object sender, EventArgs e)
        {
            // Получение актуального состояния всех устройств с сервера.
            double[] conditions = client.GetCondition(stream, s_unitsInfo);

            // Обновление значений состояния для каждого устройства.
            for (int i = 0; i < s_units; i++)
            {
                s_devices[i].Condition = conditions[i];
            }

            // Обновление цвета кнопок в зависимости от состояния устройств.
            for (int i = 0; i < s_units; i++)
            {
                if (!s_devices[i].IsRepaire && s_devices[i].Condition > 0.2)
                {
                    buttons[i].Background = Brushes.Green;
                }
                else if (!s_devices[i].IsRepaire && s_devices[i].Condition <= 0.2)
                {
                    s_devices[i].IsRepaire = true;
                    buttons[i].Background = Brushes.Red;
                }
                else if (s_devices[i].IsRepaire && s_devices[i].Condition > 0.5)
                {
                    s_devices[i].IsRepaire = false;
                    buttons[i].Background = Brushes.Green;
                }
                else
                {
                    buttons[i].Background = Brushes.Gray;
                }
            }
        }

        /// <summary>
        /// Считывает конфигурацию из файла config.xml: количество устройств,
        /// создаёт объекты устройств и соответствующие кнопки на панели управления.
        /// </summary>
        private void ReadXML()
        {
            XDocument doc = XDocument.Load("config.xml");

            s_unitsInfo = doc.Root.Element("units_count").Value;
            s_units = Convert.ToInt32(s_unitsInfo);

            // Создание объектов устройств по количеству из конфигурации.
            for (int i = 0; i < s_units; i++)
            {
                s_devices.Add(new Device());
            }

            // Создание и добавление кнопок на панель для каждого устройства.
            for (int i = 0; i < s_units; i++)
            {
                Button btn = new Button();
                btn.Width = 100;
                btn.Height = 50;
                btn.Content = $"Устр-во {i + 1}";
                btn.Margin = new Thickness(5);
                btn.Foreground = Brushes.White;

                buttons.Add(btn);
                MainPanel.Children.Add(btn);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки «Подключить».
        /// Устанавливает соединение с сервером по указанному адресу и порту,
        /// читает конфигурацию и запускает таймер опроса.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ipAddress = ipEntry.Text;
                string port = portEntry.Text;
                string fullAddress = ipAddress + ':' + port;

                client = new Client();
                stream = client.Connect(fullAddress);
                MessageBox.Show("Соединение с сервером установлено!", "Подключение");

                Button_Connect.IsEnabled = false;
                Button_Disconnect.IsEnabled = true;

                ReadXML();
                StartTimer();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }

        /// <summary>
        /// Закрывает соединение с сервером и сбрасывает состояние кнопок управления.
        /// </summary>
        private void Disconnect()
        {
            try
            {
                client.TcpClient.Close();
                client = null;
                stream = null;
                Button_Connect.IsEnabled = true;
                Button_Disconnect.IsEnabled = false;
                MessageBox.Show($"Соединение прервано", "Отключение");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Отключение");
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки «Отключить».
        /// Вызывает метод разрыва соединения с сервером.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void Disconnect_Click(object sender, RoutedEventArgs e)
        {
            Disconnect();
        }

        /// <summary>
        /// Обработчик нажатия кнопки «Выход».
        /// Закрывает TCP-соединение и завершает работу приложения.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Аргументы события.</param>
        private void Button_Exit(object sender, RoutedEventArgs e)
        {
            client.TcpClient?.Close();
            Application.Current.Shutdown();
        }
    }
}