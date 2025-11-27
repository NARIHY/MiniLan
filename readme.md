# MiniLan – LAN Chat Application in C# WPF

## Project Overview

MiniLan is a simple **LAN-based chat application** built with **C# and WPF**. It allows users connected to the same local network to discover each other automatically and exchange messages in real time. The project demonstrates the use of **UDP broadcast for peer discovery** and **TCP connections for messaging**.

---

## Features

* Automatic peer discovery on the local network using **UDP broadcast**
* Real-time messaging via **TCP connections**
* Display of connected peers with IP addresses
* Simple WPF interface for chat and peer selection
* JSON-based message serialization for extensibility
* MVVM architecture for clean separation of UI and logic

---

## Architecture

1. **DiscoveryService (UDP)**

   * Broadcasts presence every few seconds
   * Listens for other peers on the network
   * Raises events when new peers are discovered

2. **TcpServerService (TCP)**

   * Listens for incoming messages on a fixed port
   * Deserializes messages from JSON
   * Notifies the ViewModel when a message is received

3. **TcpClientService (TCP)**

   * Sends messages to selected peers
   * Uses JSON serialization for structured data

4. **MainViewModel (MVVM)**

   * Holds collections of peers and messages
   * Exposes commands for sending messages
   * Updates the UI via `INotifyPropertyChanged`

5. **MainWindow (WPF UI)**

   * ListBox for displaying discovered peers
   * Scrollable area for messages
   * Input box and send button

---

## Requirements

* **.NET 6 / .NET 7 / .NET 9 SDK**
* **Visual Studio 2022+** (or any compatible IDE)
* Windows Firewall must allow:

  * **UDP port 7777** (peer discovery)
  * **TCP port 9000** (chat messaging)

---

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/yourusername/MiniLan.git
cd MiniLan
```

### 2. Build the project

Open `MiniLan.sln` in Visual Studio and build the solution.

### 3. Run the application

* Launch `MiniLan.exe` on two or more machines in the same LAN.
* The peers should appear automatically in the **Peers** list.

### 4. Send messages

* Select a peer in the list
* Type a message in the input box
* Click **Send**
* Messages are displayed in the chat area

---

## Project Structure

```
MiniLan/
├─ MiniLan.sln
├─ MiniLan.csproj
├─ App.xaml
├─ App.xaml.cs
├─ MainWindow.xaml
├─ MainWindow.xaml.cs
├─ ViewModels/
│  └─ MainViewModel.cs
├─ Models/
│  └─ Peer.cs
├─ Services/
│  ├─ DiscoveryService.cs
│  ├─ TcpServerService.cs
│  └─ TcpClientService.cs
├─ Helpers/
│  └─ JsonMessage.cs
```

---

## Extending the Project

* **File transfer**: send files between peers using TCP streams
* **Authentication**: add username/password for peers
* **Encryption**: secure messages with AES or RSA
* **Server mode**: centralize messaging for larger networks
* **Logging & persistence**: save chat history to SQLite or SQL Server

---

## Notes

* UDP broadcast works only in the same subnet; routers may block broadcast packets.
* Actions that modify other machines’ network settings are **not supported**.
* For multi-instance testing on one PC, use different IPs or loopback addresses.

---

## License

This project is **open-source** and available under the **MIT License**.
