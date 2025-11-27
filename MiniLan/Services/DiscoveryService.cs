using MiniLan.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MiniLan.Services
{
    public class DiscoveryService
    {
        public event Action<Peer>? PeerDiscovered;
        private readonly int _udpPort;
        private readonly string _machineName;
        private CancellationTokenSource? _cts;
        private const int BroadcastIntervalMs = 5000;

        public DiscoveryService(int udpPort = 7777)
        {
            _udpPort = udpPort;
            _machineName = Environment.MachineName;
        }

        public void Start()
        {
            _cts = new CancellationTokenSource();
            Task.Run(() => BroadcastLoop(_cts.Token));
            Task.Run(() => ListenLoop(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private async Task BroadcastLoop(CancellationToken token)
        {
            using var udp = new UdpClient();
            udp.EnableBroadcast = true;

            var payload = new { MachineName = _machineName };
            var json = JsonSerializer.Serialize(payload);
            var bytes = Encoding.UTF8.GetBytes(json);
            var endpoint = new IPEndPoint(IPAddress.Broadcast, _udpPort);

            while (!token.IsCancellationRequested)
            {
                try
                {
                    await udp.SendAsync(bytes, bytes.Length, endpoint);
                }
                catch { /* ignore transient errors */ }

                await Task.Delay(BroadcastIntervalMs, token).ContinueWith(_ => { });
            }
        }

        private async Task ListenLoop(CancellationToken token)
        {
            using var listener = new UdpClient(_udpPort);
            while (!token.IsCancellationRequested)
            {
                try
                {
                    var result = await listener.ReceiveAsync();
                    var json = Encoding.UTF8.GetString(result.Buffer);
                    var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("MachineName", out var nameElem))
                    {
                        var name = nameElem.GetString() ?? "Unknown";
                        var peer = new Peer
                        {
                            MachineName = name,
                            Ip = result.RemoteEndPoint.Address.ToString(),
                            LastSeen = DateTime.UtcNow
                        };
                        PeerDiscovered?.Invoke(peer);
                    }
                }
                catch { /* ignore parse/errors */ }
            }
        }
    }
}
