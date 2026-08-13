using Microsoft.AspNetCore.SignalR;

namespace Assignment1_EventSignup.Hubs
{
    public class EventHub : Hub
    {
        public async Task JoinEventGroup(int eventId)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                $"event-{eventId}");
        }
    }
}
