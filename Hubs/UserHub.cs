using Microsoft.AspNetCore.SignalR;

namespace AvioCompany.Hubs
{
    public class UserHub : Hub
    {
        public async Task SendUpdate()
        {
            await Clients.All.SendAsync("ReceiveUpdate");
        }
    }
}
