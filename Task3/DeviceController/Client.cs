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
    /// Реализует TCP-клиент для подключения к серверу и получения состояния устройств.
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

        /// <summary>Признак нахождения устройства в состоянии ремонта.</summary>
        public bool IsRepaire = false;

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
        /// Запрашивает у сервера состояние устройств и возвращает массив значений.
        /// </summary>
        /// <param name="stream">Сетевой поток для обмена данными с сервером.</param>
        /// <param name="n">Строковое представление количества устройств.</param>
        /// <returns>Массив значений состояния устройств в диапазоне от 0 до 1.</returns>
        public double[] GetCondition(NetworkStream stream, string n)
        {
            // Отправка запроса серверу с количеством устройств.
            byte[] request = Encoding.UTF8.GetBytes(n);
            stream.Write(request, 0, request.Length);

            byte[] buffer = new byte[4096];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);

            // Вычисление количества значений типа double в полученных данных.
            int doubleCount = bytesRead / sizeof(double);

            double[] values = new double[doubleCount];

            // Преобразование байтового буфера в массив значений double.
            for (int i = 0; i < doubleCount; i++)
            {
                values[i] = BitConverter.ToDouble(buffer, i * sizeof(double));
            }

            return values;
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