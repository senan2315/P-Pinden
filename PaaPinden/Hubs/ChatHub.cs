using Microsoft.AspNetCore.SignalR;

namespace PaaPinden.Hubs
{
    public class ChatHub : Hub
    {
        // Hver bruger tilmelder sig en gruppe med sit eget id. 
        // Dette gør det muligt at sende beskeder til specifikke brugere
        public async Task JoinUser(string userId) => await Groups.AddToGroupAsync(Context.ConnectionId, userId);

        // Sender beskeden til både modtager og afsender
        public async Task SendMessage(string senderId, string receiverId, string content) 
            => await Clients.Groups(senderId, receiverId)
            .SendAsync("ReceiveMessage", senderId, receiverId, content, DateTime.Now);
    }
}
