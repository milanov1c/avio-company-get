using Microsoft.AspNetCore.SignalR;

namespace AvioCompany.Hubs
{
    public class FlightHub : Hub
    {
        public async Task SendUpdate()
        {
            await Clients.All.SendAsync("ReceiveUpdate");
        }
    }
}
