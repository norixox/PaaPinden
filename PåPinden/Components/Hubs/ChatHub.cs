using Microsoft.AspNetCore.SignalR;
namespace PåPinden.Hubs;

public class ChatHub : Hub
{
    public async Task SendMessage(string user, string message)
    {
        // sender beskeden videre til alle, der er forbundet
        await Clients.All.SendAsync("ReceiveMessage", user, message);
    }
}