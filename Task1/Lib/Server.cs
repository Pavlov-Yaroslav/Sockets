using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace ClientLib
{
    /// <summary>
    /// Серверная логика работы с файловой системой.
    /// </summary>
    public class Server
    {
        /// <summary>
        /// Возвращает список доступных дисков.
        /// </summary>
        public static string GetDriveList()
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            string result = "";

            foreach (DriveInfo drive in drives)
            {
                result += drive.Name + ";";
            }

            return result;
        }

        /// <summary>
        /// Обрабатывает запрос клиента (файл или каталог).
        /// </summary>
        public static string ProcessRequest(string path)
        {
            try
            {
                if (Directory.Exists(path))
                {
                    string[] entries = Directory.GetFileSystemEntries(path);
                    string result = "DIR";

                    foreach (string entry in entries)
                    {
                        result += Path.GetFileName(entry) + ";";
                    }

                    return result;
                }

                if (File.Exists(path))
                {
                    string content = File.ReadAllText(path);
                    return $"FILE{path}:\n\n{content}";
                }

                throw new Exception($"Ошибка: '{path}' не существует или не является файлом/каталогом");
            }
            catch (Exception ex)
            {
                return $"Ошибка: {ex.Message}";
            }
        }

        /// <summary>
        /// Запуск TCP-сервера.
        /// </summary>
        public static TcpListener Start(string serverAddress, int port)
        {
            IPAddress ip = IPAddress.Parse(serverAddress);
            TcpListener listener = new TcpListener(ip, port);

            listener.Start();

            return listener;
        }

        /// <summary>
        /// Ожидание подключения клиента.
        /// </summary>
        public static (TcpClient, string) ConnectClient(TcpListener listener)
        {
            TcpClient client = listener.AcceptTcpClient();

            IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;

            if (remoteEndPoint != null)
            {
                return (client, $"Клиент {DateTime.Now} соединился с адреса {remoteEndPoint.Address}");
            }

            throw new Exception("Клиент не смог подключиться");
        }

        /// <summary>
        /// Основной цикл обработки клиентов.
        /// </summary>
        public static void WaitingClients(TcpListener listener)
        {
            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();

                IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;

                if (remoteEndPoint != null)
                {
                    Console.WriteLine($"Клиент соединился с адреса {remoteEndPoint.Address}");
                }

                NetworkStream stream = client.GetStream();

                string drives = GetDriveList();
                byte[] drivesData = Encoding.UTF8.GetBytes(drives);
                stream.Write(drivesData, 0, drivesData.Length);

                while (client.Connected)
                {
                    try
                    {
                        byte[] buffer = new byte[1024];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);

                        if (bytesRead == 0)
                        {
                            break;
                        }

                        string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine($"Запрос: {request}");

                        string response = ProcessRequest(request);
                        byte[] responseData = Encoding.UTF8.GetBytes(response);
                        stream.Write(responseData, 0, responseData.Length);
                    }
                    catch
                    {
                        break;
                    }
                }

                client.Close();

                Console.WriteLine("Клиент отключился.");
            }
        }
    }
}