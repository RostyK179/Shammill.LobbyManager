using GameLogic.Interfaces;

namespace GameAPI.Services;

public class AdministrationService(IGameServer gameServer)
{
    protected IGameServer _gameServer = gameServer;

    public void StartService()
    {
        _gameServer.StartService();
    } 
}