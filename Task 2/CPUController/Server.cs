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
    /// Реализует TCP-сервер для приёма подключений клиентов
    /// и передачи данных о температуре и давлении.
    /// </summary>
    public class Server
    {
        /// <summary>IP-адрес, на котором запускается сервер.</summary>
        private IPAddress ipAddress;

        /// <summary>Порт, на котором сервер принимает подключения.</summary>
        private int port;

        /// <summary>Слушатель входящих TCP-подключений.</summary>
        private TcpListener listener;

        /// <summary>Генератор случайных чисел для формирования значений датчиков.</summary>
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
        /// Генерирует случайное значение температуры процессора и возвращает его в виде строки.
        /// </summary>
        /// <returns>Строка с меткой времени и значением температуры в градусах Цельсия.</returns>
        public string SendTempeture()
        {
            double tempeture = random.NextDouble() * 100;

            return $"{DateTime.Now}: {tempeture:F2}°C";
        }

        /// <summary>
        /// Генерирует случайное значение атмосферного давления и возвращает его в виде строки.
        /// </summary>
        /// <returns>Строка с меткой времени и значением давления в атмосферах.</returns>
        public string SendPressure()
        {
            double pressure = random.NextDouble() * 6;

            return $"{DateTime.Now}: {pressure:F3} атм";
        }

        /// <summary>
        /// Обрабатывает запрос клиента и возвращает соответствующие данные датчика.
        /// </summary>
        /// <param name="req">Код команды: «1» — температура, «2» — давление.</param>
        /// <returns>Строка с запрошенными данными датчика.</returns>
        /// <exception cref="Exception">Выбрасывается при получении неизвестного кода команды.</exception>
        public string ProcessRequest(string req)
        {
            if (req == "1")
            {
                return SendTempeture();
            }
            else if (req == "2")
            {
                return SendPressure();
            }

            throw new Exception("Неизвестная команда");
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

                        string response = ProcessRequest(request);
                        byte[] responseData = Encoding.UTF8.GetBytes(response);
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