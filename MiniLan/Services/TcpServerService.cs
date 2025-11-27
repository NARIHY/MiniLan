using MiniLan.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniLan.Services
{
    public class TcpServerService
    {
        private readonly int _port;
        private CancellationTokenSource? _cts;
        private TcpListener? _listener;

        public event Action<JsonMessage>? MessageReceived;

        public TcpServerService(int port = 9000)
        {
            _port = port;
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();
            Task.Run(() => ListenLoop(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
            _listener?.Stop();
        }

        private async Task ListenLoop(CancellationToken token)
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();

            while (!token.IsCancellationRequested)
            {
                try
                {
                    var client = await _listener.AcceptTcpClientAsync();
                    _ = Task.Run(() => HandleClient(client), token);
                }
                catch (ObjectDisposedException) { break; }
                catch { /* ignore */ }
            }
        }

        private async Task HandleClient(TcpClient client)
        {
            using (client)
            {
                using var stream = client.GetStream();
                using var reader = new StreamReader(stream);

                try
                {
                    var raw = await reader.ReadToEndAsync();

                    if (string.IsNullOrWhiteSpace(raw))
                        return;

                    var msg = JsonSerializer.Deserialize<JsonMessage>(raw);

                    if (msg != null)
                        MessageReceived?.Invoke(msg);
                }
                catch
                {
                    // Ignore errors
                }
            }
        }


    }
}
