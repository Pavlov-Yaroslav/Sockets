using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using ClientLib;

namespace ServerApp
{
    /// <summary>
    /// Главное окно серверного приложения.
    /// </summary>
    public partial class MainWindow : Window
    {
        /// <summary>
        /// Объект прослушивания подключений.
        /// </summary>
        private TcpListener listener;

        /// <summary>
        /// Текущий подключенный клиент.
        /// </summary>
        private TcpClient client;

        /// <summary>
        /// Флаг состояния сервера.
        /// </summary>
        private bool serverOn = false;

        /// <summary>
        /// Инициализирует главное окно приложения.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Запускает сервер.
        /// </summary>
        public void Start()
        {
            try
            {
                string ipAddress = ipEntry.Text;
                int port = Convert.ToInt32(portEntry.Text);

                listener = Server.Start(ipAddress, port);

                MessageBox.Show("Сервер включен.");

                serverOn = true;
                Run_Server.Content = "Отключить сервер";

                ServerLog.Text += $"{DateTime.Now} Сервер запущен на {ipAddress}:{port}\n";

                // Запускаем ожидание клиентов в фоновом потоке.
                Task.Run(() => WaitingClients());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска сервера: {ex.Message}");
            }
        }

        /// <summary>
        /// Прокручивает журнал сервера вниз при обновлении.
        /// </summary>
        private void ServerLog_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            ServerLog.ScrollToEnd();
        }

        /// <summary>
        /// Ожидает подключения клиентов и обрабатывает запросы.
        /// </summary>
        private void WaitingClients()
        {
            while (serverOn)
            {
                try
                {
                    // Ожидаем подключения клиента без блокировки UI.
                    (TcpClient newClient, string message) =
                        Server.ConnectClient(listener);

                    client = newClient;

                    // Обновляем интерфейс через Dispatcher.
                    Dispatcher.Invoke(() =>
                    {
                        ServerLog.Text += $"{message}\n";
                    });

                    NetworkStream stream = client.GetStream();

                    string drives = Server.GetDriveList();
                    byte[] drivesData = Encoding.UTF8.GetBytes(drives);

                    stream.Write(drivesData, 0, drivesData.Length);

                    while (client.Connected)
                    {
                        try
                        {
                            byte[] buffer = new byte[4096];

                            int bytesRead = stream.Read(
                                buffer,
                                0,
                                buffer.Length);

                            if (bytesRead == 0)
                            {
                                break;
                            }

                            string request =  Encoding.UTF8.GetString(buffer, 0, bytesRead);

                            Dispatcher.Invoke(() =>
                            {
                                ServerLog.Text +=
                                    $"[{DateTime.Now}] " +
                                    $"Запрос: {request}\n";
                            });

                            string response = Server.ProcessRequest(request);

                            byte[] responseData = Encoding.UTF8.GetBytes(response);

                            stream.Write(responseData, 0, responseData.Length);
                        }
                        catch
                        {
                            break;
                        }
                    }

                    client.Close();

                    Dispatcher.Invoke(() =>
                    {
                        ServerLog.Text += "Клиент отключился.\n";
                    });
                }
                catch
                {
                    break;
                }
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки запуска сервера.
        /// </summary>
        private void Run_Server_Click(object sender, RoutedEventArgs e)
        {
            if (!serverOn)
            {
                Start();
            }
            else
            {
                if (client != null && client.Connected)
                {
                    try
                    {
                        NetworkStream stream = client.GetStream();

                        byte[] message = Encoding.UTF8.GetBytes("SERVER_SHUTDOWN");

                        stream.Write(message, 0, message.Length);
                    }
                    catch
                    {
                    }
                }

                serverOn = false;

                client?.Close();
                listener?.Stop();

                MessageBox.Show("Сервер отключен.");

                Run_Server.Content = "Запустить сервер";
            }
        }

        /// <summary>
        /// Обрабатывает нажатие кнопки закрытия приложения.
        /// </summary>
        private void Close_Button_Click(object sender, RoutedEventArgs e)
        {
            serverOn = false;

            listener?.Stop();

            Close();
        }
    }
}