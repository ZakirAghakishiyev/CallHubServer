using Microsoft.AspNetCore.SignalR;

public class CallHub : Hub
{
    public async Task SendOffer(string targetId, string offer)
        => await Clients.Client(targetId).SendAsync("ReceiveOffer", Context.ConnectionId, offer);

    public async Task SendAnswer(string targetId, string answer)
        => await Clients.Client(targetId).SendAsync("ReceiveAnswer", Context.ConnectionId, answer);

    public async Task SendIceCandidate(string targetId, string candidate)
        => await Clients.Client(targetId).SendAsync("ReceiveIceCandidate", Context.ConnectionId, candidate);

    public override async Task OnConnectedAsync()
    {
        await Clients.Caller.SendAsync("ReceiveConnectionId", Context.ConnectionId);
        await base.OnConnectedAsync();
    }
}
