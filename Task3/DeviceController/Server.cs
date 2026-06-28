using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace CPUController
{
    /// <summary>
    /// Реализует TCP-сервер для приёма подключений клиентов и обработки запросов о состоянии устройств.
    /// </summary>
    public class Server
    {
        /// <summary>IP-адрес, на котором запускается сервер.</summary>
        private IPAddress ipAddress;

        /// <summary>Порт, на котором сервер принимает подключения.</summary>
        private int port;

        /// <summary>Слушатель входящих TCP-подключений.</summary>
        private TcpListener listener;

        /// <summary>Генератор случайных чисел для формирования состояний устройств.</summary>
        private Random random;

        /// <summary>
        /// Получает или задаёт IP-адрес сервера.
        /// </summary>
        /// <exception cref="ArgumentNullException">Выбрасывается, если переданное значение равно null.</exception>
        /// <exception cref="ArgumentException">Выбрасывается при использовании зарезервированных адресов.</exception>
        public IPAddress IpAddress
        {
            get { return ipAddress; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(IpAddress), "IP-адрес не может быть null.");
                }

                if (IPAddress.Any.Equals(value))
                {
                    throw new ArgumentException("Нельзя использовать 0.0.0.0");
                }

                if (IPAddress.Broadcast.Equals(value))
                {
                    throw new ArgumentException("Нельзя использовать broadcast-адрес.");
                }

                ipAddress = value;
            }
        }

        /// <summary>
        /// Получает или задаёт номер порта сервера.
        /// </summary>
        /// <exception cref="ArgumentException">Выбрасывается, если номер порта отрицательный.</exception>
        public int Port
        {
            get { return port; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Значение порта не может быть отрицательным!");
                }

                port = value;
            }
        }

        /// <summary>
        /// Получает или задаёт слушатель входящих TCP-подключений.
        /// </summary>
        public TcpListener Listener
        {
            get { return listener; }
            set => listener = value;
        }

        /// <summary>
        /// Инициализирует новый экземпляр сервера и создаёт генератор случайных чисел.
        /// </summary>
        public Server()
        {
            random = new Random();
        }

        /// <summary>
        /// Запускает сервер и начинает прослушивание входящих подключений по указанному адресу.
        /// </summary>
        /// <param name="addressServer">Адрес сервера в формате «ip:port».</param>
        public void Run(string addressServer)
        {
            // Разбиение строки адреса на IP и порт.
            string[] parts = addressServer.Split(':');

            IpAddress = IPAddress.Parse(parts[0]);
            Port = Convert.ToInt32(parts[1]);

            Listener = new TcpListener(IpAddress, Port);
            Listener.Start();

            Console.WriteLine("Сервер запущен. Ожидание подключений...");
        }

        /// <summary>
        /// Обрабатывает запрос клиента и генерирует случайные значения состояния для каждого устройства.
        /// </summary>
        /// <param name="req">Строка с количеством устройств.</param>
        /// <returns>Массив случайных значений состояния устройств в диапазоне от 0 до 1.</returns>
        public double[] ProcessRequest(string req)
        {
            int n = Convert.ToInt32(req);

            double[] conditions = new double[n];

            // Заполнение массива случайными значениями состояния устройств.
            for (int i = 0; i < n; i++)
            {
                conditions[i] = random.NextDouble();
            }

            return conditions;
        }

        /// <summary>
        /// Запускает цикл ожидания и обслуживания клиентских подключений.
        /// Для каждого подключённого клиента обрабатываются входящие запросы до разрыва соединения.
        /// </summary>
        public void WaitingClients()
        {
            // Бесконечный цикл ожидания новых клиентов.
            while (true)
            {
                TcpClient client = Listener.AcceptTcpClient();

                var remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
                if (remoteEndPoint != null)
                {
                    Console.WriteLine($"Клиент соединился с адреса {remoteEndPoint.Address}");
                }

                NetworkStream stream = client.GetStream();

                // Цикл обработки запросов от подключённого клиента.
                while (client.Connected)
                {
                    try
                    {
                        byte[] buffer = new byte[1024];
                        int bytesRead = stream.Read(buffer, 0, buffer.Length);

                        // Нулевое количество байт означает, что клиент отключился.
                        if (bytesRead == 0)
                        {
                            break;
                        }

                        string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine($"Запрос: {request}");

                        double[] response = ProcessRequest(request);

                        // Преобразование массива double в байтовый буфер для отправки.
                        byte[] responseData = new byte[response.Length * sizeof(double)];
                        Buffer.BlockCopy(response, 0, responseData, 0, responseData.Length);

                        stream.Write(responseData, 0, responseData.Length);
                    }
                    catch
                    {
                        // Выход из цикла при отключении клиента или сетевой ошибке.
                        break;
                    }
                }

                client.Close();
                Console.WriteLine("Клиент отключился.");
            }
        }
    }
}