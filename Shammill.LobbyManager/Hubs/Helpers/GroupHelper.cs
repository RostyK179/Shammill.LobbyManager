using System.Threading.Tasks;

namespace Shammill.LobbyManager.Hubs.Helpers
{
    public class GroupHelper
    {
        SignalRHub SignalRHub;
        public GroupHelper(SignalRHub signalRHub)
        {
            SignalRHub = signalRHub;
        }

        public async Task AddConnectionToGroup(string connectionId, string group)
        {
            await SignalRHub.Groups.AddToGroupAsync(connectionId, group);
        }

        public async Task RemoveConnectionFromGroup(string connectionId, string group)
        {
            await SignalRHub.Groups.RemoveFromGroupAsync(connectionId, group);
        }
    }
}
