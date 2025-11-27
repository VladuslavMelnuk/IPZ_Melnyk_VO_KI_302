using System.Net.Sockets;
using System.Text;

namespace CarSeatShop.WpfApp
{
    public static class NetworkClient
    {
        public static string SendRequestToServer(string request)
        {
            int port = 8888;
            string ip = "127.0.0.1";

            using (TcpClient client = new TcpClient(ip, port))
            {
                using (NetworkStream stream = client.GetStream())
                {
                    byte[] requestBytes = Encoding.UTF8.GetBytes(request);
                    stream.Write(requestBytes, 0, requestBytes.Length);

                    byte[] responseBytes = new byte[4096]; 
                    int bytesRead = stream.Read(responseBytes, 0, responseBytes.Length);
                    string response = Encoding.UTF8.GetString(responseBytes, 0, bytesRead);

                    return response;
                }
            }
        }
    }
}