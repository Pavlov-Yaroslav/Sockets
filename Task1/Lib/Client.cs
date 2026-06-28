using System;
using System.IO;
using System.Net.Sockets;
using System.Text;

/// <summary>
/// Клиент для работы с сервером.
/// </summary>
public class Client
{
    /// <summary>
    /// Подключается к серверу.
    /// </summary>
    public static (TcpClient, NetworkStream) Connect(string serverAddress, int port)
    {
        TcpClient client = new TcpClient(serverAddress, port);
        NetworkStream stream = client.GetStream();

        return (client, stream);
    }

    /// <summary>
    /// Получает список дисков от сервера.
    /// </summary>
    public static string GetDriversList(NetworkStream stream)
    {
        byte[] buffer = new byte[4096];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);

        string drivesList = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        return drivesList;
    }

    /// <summary>
    /// Отправляет путь на сервер.
    /// </summary>
    public static void SendPathToServer(string path, Stream stream)
    {
        byte[] requestData = Encoding.UTF8.GetBytes(path);
        stream.Write(requestData, 0, requestData.Length);
    }

    /// <summary>
    /// Получает ответ от сервера.
    /// </summary>
    public static string ReceiveResFromServer(Stream stream)
    {
        byte[] buffer = new byte[4096];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);

        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        if (response == "SERVER_SHUTDOWN")
        { 
            throw new Exception("Сервер отключился");
        }
           

        return response;
    }
}
