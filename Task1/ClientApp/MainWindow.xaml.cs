using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ClientApp
{
    /// <summary>
    /// Главное окно клиентского приложения.
    /// Управляет подключением, навигацией по файловой системе и обменом данными с сервером.
    /// </summary>
    public partial class MainWindow : Window
    {
        private Stack<string> backStack = new Stack<string>();
        private Stack<string> forwardStack = new Stack<string>();
        private bool isNavigating = false;

        public NetworkStream stream;
        public TcpClient client;

        private string currentDirectory = "";

        public MainWindow()
        {
            InitializeComponent();
            UpdateNavigationButtons();
        }

        /// <summary>
        /// Кнопка "Назад" — переход к родительской директории.
        /// </summary>
        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (isNavigating)
            {
                return;
            }

            try
            {
                string trimmed = currentDirectory.TrimEnd('\\', '/');
                string parentPath = System.IO.Path.GetDirectoryName(trimmed);

                if (string.IsNullOrEmpty(parentPath))
                {
                    return;
                }

                isNavigating = true;
                currentDirectory = parentPath;
                DriverList.Text = currentDirectory;

                SendAndReceiveData(currentDirectory);

                isNavigating = false;
                UpdateNavigationButtons();
            }
            catch
            {
                isNavigating = false;
            }
        }

        /// <summary>
        /// Кнопка "Вперед" — восстановление выбранного пути.
        /// </summary>
        private void ForwardBtn_Click(object sender, RoutedEventArgs e)
        {
            if (isNavigating || FilesListBox.SelectedItem == null)
            {
                return;
            }

            isNavigating = true;

            string selected = DriverList.Text;
            currentDirectory = selected;

            DriverList.Text = currentDirectory;
            FilesListBox.SelectedItem = null;

            SendAndReceiveData(currentDirectory);

            isNavigating = false;
            UpdateNavigationButtons();
        }

        /// <summary>
        /// Обновление состояния кнопок навигации (Назад/Вперед).
        /// </summary>
        private void UpdateNavigationButtons()
        {
            bool hasParent = false;

            try
            {
                string parent = System.IO.Path.GetDirectoryName(currentDirectory);
                hasParent = !string.IsNullOrEmpty(parent);
            }
            catch
            {
                hasParent = false;
            }

            BackBtn.IsEnabled = hasParent;
            ForwardBtn.IsEnabled = FilesListBox.SelectedItem != null;
        }

        /// <summary>
        /// Подключение к серверу и получение списка дисков.
        /// </summary>
        private void Connect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ipAddress = ipEntry.Text;
                int port = Convert.ToInt32(portEntry.Text);

                (client, stream) = Client.Connect(ipAddress, port);

                MessageBox.Show("Соединение с сервером установлено!", "Подключение");

                string drivers = Client.GetDriversList(stream);
                AddToComboBox(drivers);

                ClientLog.Text = $"Клиент получил {DateTime.Now} {drivers}\n";

                Button_Connect.IsEnabled = false;
                Button_Disconnect.IsEnabled = true;
                Button_Send.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения: {ex.Message}");
            }
        }

        /// <summary>
        /// Заполнение списка доступных дисков в интерфейсе.
        /// </summary>
        private void AddToComboBox(string drivers)
        {
            bool first = false;
            string[] driversList = drivers.Split(';');

            DriverList.Items.Clear();

            foreach (string driver in driversList)
            {
                if (!first)
                {
                    DriverList.Text = driver;
                    first = true;

                    // автоматически загружаем первый диск
                    SendAndReceiveData(driver);
                }

                DriverList.Items.Add(driver);
            }
        }

        /// <summary>
        /// Отправка пути на сервер и обработка ответа (файл или каталог).
        /// </summary>
        private void SendAndReceiveData(string selected)
        {
            try
            {
                if (!isNavigating && !string.IsNullOrEmpty(currentDirectory) && currentDirectory != selected)
                {
                    backStack.Push(currentDirectory);
                    forwardStack.Clear();
                    UpdateNavigationButtons();
                }

                Client.SendPathToServer(selected, stream);
                string res = Client.ReceiveResFromServer(stream);

                if (res.StartsWith("FILE"))
                {
                    // обработка файла
                    string subRes = res.Substring(4);

                    ClientLog.Text = $"Клиент получил {DateTime.Now} {subRes}\n";

                    FilesListBox.Visibility = Visibility.Collapsed;
                    FileContentTextBox.Visibility = Visibility.Visible;
                    FileContentTextBox.Text = subRes;
                }
                else
                {
                    // обработка директории
                    string subRes = res.Substring(3);

                    ClientLog.Text = $"Клиент получил {DateTime.Now} {subRes}\n";

                    currentDirectory = selected;

                    string[] files = subRes.Split(';');

                    FileContentTextBox.Visibility = Visibility.Collapsed;
                    FilesListBox.Visibility = Visibility.Visible;

                    FilesListBox.Items.Clear();

                    foreach (string file in files)
                    {
                        if (!string.IsNullOrWhiteSpace(file))
                        {
                            FilesListBox.Items.Add(file);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка получения данных: {ex.Message}", "Ошибка получения");
            }
        }

        /// <summary>
        /// Обработка выбора элемента списка файлов/папок.
        /// </summary>
        private void FilesListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FilesListBox.SelectedItem == null)
            {
                UpdateNavigationButtons();
                return;
            }

            string selected = FilesListBox.SelectedItem.ToString();
            string fullPath = System.IO.Path.Combine(currentDirectory, selected);

            DriverList.Text = fullPath;

            UpdateNavigationButtons();
        }

        /// <summary>
        /// Открытие элемента двойным кликом.
        /// </summary>
        private void FilesListBox_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (FilesListBox.SelectedItem == null)
            {
                return;
            }

            string selected = DriverList.Text.ToString();
            currentDirectory = selected;

            SendAndReceiveData(selected);
        }

        /// <summary>
        /// Ввод пути вручную через Enter.
        /// </summary>
        private void DriverList_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter)
            {
                return;
            }

            string selected = DriverList.Text;

            if (string.IsNullOrEmpty(selected))
            {
                return;
            }

            currentDirectory = selected;
            SendAndReceiveData(selected);
        }

        /// <summary>
        /// Отправка текущего пути на сервер по кнопке.
        /// </summary>
        private void SendToServer_Click(object sender, RoutedEventArgs e)
        {
            string selected = DriverList.Text;

            if (string.IsNullOrEmpty(selected))
            {
                MessageBox.Show("Выберите файл или каталог!", "Ошибка");
                return;
            }

            SendAndReceiveData(selected);
        }

        /// <summary>
        /// Выбор диска из ComboBox.
        /// </summary>
        private void DriverList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DriverList.SelectedItem == null)
            {
                return;
            }

            currentDirectory = DriverList.SelectedItem.ToString();
            DriverList.Text = currentDirectory;

            SendAndReceiveData(currentDirectory);
        }

        /// <summary>
        /// Отключение клиента от сервера и очистка состояния.
        /// </summary>
        private void Disconnect()
        {
            try
            {
                client.Close();
                client = null;
                stream = null;

                Button_Connect.IsEnabled = true;
                Button_Disconnect.IsEnabled = false;
                Button_Send.IsEnabled = false;

                backStack.Clear();
                forwardStack.Clear();

                UpdateNavigationButtons();

                MessageBox.Show("Соединение прервано", "Отключение");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Отключение");
            }
        }

        private void Disconnect_Click(object sender, RoutedEventArgs e)
        {
            Disconnect();
        }

        private void Button_Exit(object sender, RoutedEventArgs e)
        {
            client?.Close();
            Application.Current.Shutdown();
        }

        /// <summary>
        /// Автоскролл логов клиента вниз при добавлении текста.
        /// </summary>
        private void ClientLog_TextChanged(object sender, TextChangedEventArgs e)
        {
            ClientLog.ScrollToEnd();
        }
    }
}