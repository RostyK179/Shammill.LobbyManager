namespace GameLogic.Interfaces;

public interface IGameServer
{
    public void initServer(IConfiguration settings);
    public void StartService();
}