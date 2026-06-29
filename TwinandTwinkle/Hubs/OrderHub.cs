using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace TwinandTwinkle.Hubs
{
    public class OrderHub:Hub
    {
        public override async Task OnConnectedAsync()
        {
            var user = Context.User;

            if (user != null && user.IsInRole("Admin"))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, "Admin");
            }

            await base.OnConnectedAsync();
        }
    }
}
