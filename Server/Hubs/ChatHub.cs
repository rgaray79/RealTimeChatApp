using Microsoft.AspNetCore.SignalR;
using Shared.Models;

namespace Server.Hubs
{
    public class ChatHub : Hub
    {
        public async Task SendMessage(ChatMessage message)
        {
            int existingMessages = GetExistingVersion(message.User);

            if (message.Version <= existingMessages)
            {
                Console.WriteLine($"Received an outdated message from {message.User}. Ignoring.");
            }

            message.Timestamp = DateTime.UtcNow;
            await Clients.All.SendAsync("ReceiveMessage", message);
        }

        private int GetExistingVersion(string user)
        {
            // Simulate retrieving the existing version for the user from a database or other storage.
            return 1;
        }
    }
}
