using MiniLan.Helpers;
using MiniLan.Models;
using MiniLan.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MiniLan.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Peer> Peers { get; } = new();
        public ObservableCollection<string> Messages { get; } = new();

        private readonly DiscoveryService _discovery;
        private readonly TcpServerService _server;
        private readonly TcpClientService _client;

        private Peer? _selectedPeer;
        public Peer? SelectedPeer
        {
            get => _selectedPeer;
            set { _selectedPeer = value; OnPropertyChanged(nameof(SelectedPeer)); }
        }

        private string _outgoingText = "";
        public string OutgoingText
        {
            get => _outgoingText;
            set { _outgoingText = value; OnPropertyChanged(nameof(OutgoingText)); }
        }

        public ICommand SendCommand { get; }

        public MainViewModel()
        {
            _discovery = new DiscoveryService();
            _server = new TcpServerService();
            _client = new TcpClientService();

            _discovery.PeerDiscovered += OnPeerDiscovered;
            _server.MessageReceived += OnMessageReceived;

            SendCommand = new RelayCommand(async _ => await SendAsync(), _ => SelectedPeer != null && !string.IsNullOrWhiteSpace(OutgoingText));

            _discovery.Start();
            _server.Start();

            // Add local self as peer (loopback)
            Peers.Add(new Peer { MachineName = Environment.MachineName + " (You)", Ip = GetLocalIp() });
        }

        private void OnPeerDiscovered(Peer p)
        {
            var existing = Peers.FirstOrDefault(x => x.Ip == p.Ip);
            if (existing == null)
            {
                App.Current.Dispatcher.Invoke(() => Peers.Add(p));
                Messages.Add($"Découvert: {p}");
            }
            else
            {
                existing.LastSeen = DateTime.UtcNow;
            }
        }

        private void OnMessageReceived(JsonMessage msg)
        {
            var line = $"[{msg.Timestamp:HH:mm:ss}] {msg.FromMachine}@{msg.FromIp}: {msg.Text}";
            App.Current.Dispatcher.Invoke(() => Messages.Add(line));
        }

        private async Task SendAsync()
        {
            if (SelectedPeer == null) return;
            var msg = new JsonMessage
            {
                FromMachine = Environment.MachineName,
                FromIp = GetLocalIp(),
                Timestamp = DateTime.UtcNow,
                Text = OutgoingText.Trim()
            };

            await _client.SendMessageAsync(SelectedPeer.Ip, msg);
            Messages.Add($"[you -> {SelectedPeer.MachineName}] {OutgoingText.Trim()}");
            OutgoingText = "";
        }

        private string GetLocalIp()
        {
            // retourne la première IPv4 non-loopback
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                var ip = host.AddressList.FirstOrDefault(a => a.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork);
                return ip?.ToString() ?? "127.0.0.1";
            }
            catch { return "127.0.0.1"; }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    // Simple RelayCommand
    public class RelayCommand : ICommand
    {
        private readonly Func<object?, Task>? _asyncExecute;
        private readonly Action<object?>? _execute;
        private readonly Predicate<object?>? _canExecute;

        public RelayCommand(Func<object?, Task> asyncExecute, Predicate<object?>? canExecute = null)
        {
            _asyncExecute = asyncExecute;
            _canExecute = canExecute;
        }

        public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

        public event EventHandler? CanExecuteChanged;

        public async void Execute(object? parameter)
        {
            if (_asyncExecute != null) await _asyncExecute(parameter);
            else _execute?.Invoke(parameter);
        }

        public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
