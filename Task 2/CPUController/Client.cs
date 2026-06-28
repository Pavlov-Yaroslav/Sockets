using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace CPUController
{
    /// <summary>
    /// Реализует TCP-клиент для подключения к серверу
    /// и получения данных о температуре и давлении.
    /// </summary>
    public class Client
    {
        /// <summary>IP-адрес сервера.</summary>
        private string ipAddress;

        /// <summary>Порт сервера.</summary>
        private int port;

        /// <summary>Экземпляр TCP-клиента для сетевого соединения.</summary>
        private TcpClient tcpClient;

        /// <summary>
        /// Получает или задаёт IP-адрес сервера.
        /// </summary>
        /// <exception cref="ArgumentNullException">Выбрасывается, если переданное значение равно null.</exception>
        public string IpAddress
        {
            get { return ipAddress; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("IP-адрес не может быть null.");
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
        /// Получает или задаёт экземпляр TCP-клиента.
        /// </summary>
        public TcpClient TcpClient
        {
            get { return tcpClient; }
            set => tcpClient = value;
        }

        /// <summary>
        /// Устанавливает TCP-соединение с сервером по указанному адресу.
        /// </summary>
        /// <param name="addressServer">Адрес сервера в формате «ip:port».</param>
        /// <returns>Сетевой поток для обмена данными с сервером.</returns>
        public NetworkStream Connect(string addressServer)
        {
            // Разбиение строки адреса на IP и порт.
            string[] parts = addressServer.Split(':');

            IpAddress = parts[0];
            Port = Convert.ToInt32(parts[1]);

            TcpClient = new TcpClient(IpAddress, Port);
            NetworkStream stream = TcpClient.GetStream();

            return stream;
        }

        /// <summary>
        /// Запрашивает у сервера строку с текущей температурой процессора.
        /// </summary>
        /// <param name="stream">Сетевой поток для обмена данными с сервером.</param>
        /// <returns>Строка с меткой времени и значением температуры.</returns>
        public string GetTempeture(NetworkStream stream)
        {
            // Отправка кода команды запроса температуры.
            byte[] request = Encoding.UTF8.GetBytes("1");
            stream.Write(request, 0, request.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string temperature = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            return temperature;
        }

        /// <summary>
        /// Запрашивает у сервера строку с текущим атмосферным давлением.
        /// </summary>
        /// <param name="stream">Сетевой поток для обмена данными с сервером.</param>
        /// <returns>Строка с меткой времени и значением давления.</returns>
        public string GetPressure(NetworkStream stream)
        {
            // Отправка кода команды запроса давления.
            byte[] request = Encoding.UTF8.GetBytes("2");
            stream.Write(request, 0, request.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string pressure = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            return pressure;
        }

        /// <summary>
        /// Запрашивает у сервера числовое значение температуры процессора.
        /// </summary>
        /// <param name="stream">Сетевой поток для обмена данными с сервером.</param>
        /// <returns>Значение температуры в виде числа двойной точности.</returns>
        public double GetOnlyTempeture(NetworkStream stream)
        {
            // Отправка кода команды запроса числового значения температуры.
            byte[] request = Encoding.UTF8.GetBytes("3");
            stream.Write(request, 0, request.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            double temperature = BitConverter.ToDouble(buffer, 0);

            return temperature;
        }

        /// <summary>
        /// Запрашивает у сервера числовое значение атмосферного давления.
        /// </summary>
        /// <param name="stream">Сетевой поток для обмена данными с сервером.</param>
        /// <returns>Значение давления в виде числа двойной точности.</returns>
        public double GetOnlyPressure(NetworkStream stream)
        {
            // Отправка кода команды запроса числового значения давления.
            byte[] request = Encoding.UTF8.GetBytes("4");
            stream.Write(request, 0, request.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            double pressure = BitConverter.ToDouble(buffer, 0);

            return pressure;
        }

        /// <summary>
        /// Получает текстовый ответ от сервера.
        /// </summary>
        /// <param name="stream">Поток для чтения данных от сервера.</param>
        /// <returns>Строка с ответом сервера.</returns>
        /// <exception cref="Exception">Выбрасывается при получении сигнала об отключении сервера.</exception>
        public string ReceiveResFromServer(Stream stream)
        {
            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

            // Проверка сигнала об отключении сервера.
            if (response == "SERVER_SHUTDOWN")
            {
                throw new Exception("Сервер отключился");
            }

            return response;
        }
    }
}