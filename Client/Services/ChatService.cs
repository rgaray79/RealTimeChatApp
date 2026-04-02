using Microsoft.AspNetCore.SignalR.Client;
using Shared.Models;

namespace Client.Services
{
    public class ChatService
    {
        private readonly HubConnection _hubConnection;

        public event Action<ChatMessage> OnMessageReceived;

        public ChatService()
        {
            _hubConnection = new HubConnectionBuilder()
                .WithUrl("http://localhost:5097/chathub")
                .WithAutomaticReconnect()
                .Build();

            _hubConnection.On<ChatMessage>(
                "ReceiveMessage",
                (message) =>
            {
                OnMessageReceived?.Invoke(message);
            }
            );
            _hubConnection.Closed += async (error) =>
            {
                Console.WriteLine("Connection lost. Reconnecting...");
                await Task.Delay(5000);
                await _hubConnection.StartAsync();
            };
        }

        public async Task StartAsync() => await _hubConnection.StartAsync();

        public async Task SendMessage(ChatMessage message) => await _hubConnection.SendAsync("SendMessage", message);
    }
}