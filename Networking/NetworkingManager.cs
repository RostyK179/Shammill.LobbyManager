using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Riptide;
using Riptide.Utils;

namespace Networking;

public class NetworkingManager(ushort port, ushort maxConnections, ILogger<NetworkingManager> logger)
{
    private ushort port = port;
    private ushort maxConnections = maxConnections;
    private ILogger<NetworkingManager> _logger = logger;
    protected Server _server { get; private set; }
    
    public void Start()
    {
        RiptideLogger.Initialize(
            debugMethod: msg => _logger.LogDebug(msg),
            infoMethod: msg => _logger.LogInformation(msg),
            warningMethod: msg => _logger.LogWarning(msg),
            errorMethod: msg => _logger.LogError(msg),
            includeTimestamps: true
        );
        
        _server = new Server();
        _server.Start(port, maxConnections);
        _server.MessageReceived += HandleMessage;
    }

    protected virtual void HandleMessage(object? obj, MessageReceivedEventArgs args)
    {
        
    } 
    
}

