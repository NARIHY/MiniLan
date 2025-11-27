using MiniLan.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniLan.Services
{
    public class TcpClientService
    {
        private readonly int _port;
        public TcpClientService(int port = 9000)
        {
            _port = port;
        }

        public async Task SendMessageAsync(string ip, JsonMessage msg)
        {
            try
            {
                using var client = new TcpClient();
                await client.ConnectAsync(ip, _port);
                using var stream = client.GetStream();
                var json = JsonSerializer.Serialize(msg);
                using var writer = new StreamWriter(stream) { AutoFlush = true };
                await writer.WriteAsync(json);
                // close -> automatic via using
            }
            catch (Exception ex)
            {
                // remonter l'erreur si utile
                Console.WriteLine($"Failed to send to {ip}: {ex.Message}");
            }
        }
    }
}
