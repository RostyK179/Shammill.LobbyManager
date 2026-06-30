
using BackgroundService;


public class GameServerHostedService : BackgroundService
{
    private readonly DurakServer _durakServer;

    public GameServerHostedService(DurakServer durakServer)
    {
        _durakServer = durakServer;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _durakServer.StartService();

        while (!stoppingToken.IsCancellationRequested)
        {
            // Mantieni il server attivo
            await Task.Delay(1000, stoppingToken);
        }

        // Logica per gestione shutdown se necessario
    }

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        // Logica di spegnimento server se richiesto
        return base.StopAsync(cancellationToken);
    }
}