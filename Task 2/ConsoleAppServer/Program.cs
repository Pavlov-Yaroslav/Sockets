using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CPUController;

namespace ConsoleAppServer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Запуск сервера");
            Console.Write("Введите ip-адрес и порт (ip-адрес:порт): ");

            string AddressServer = Console.ReadLine();

            Server server = new Server();

            server.Run(AddressServer);
            server.WaitingClients();
        }
    }
}
