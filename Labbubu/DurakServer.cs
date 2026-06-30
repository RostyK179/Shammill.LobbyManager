namespace BackgroundService;

public class DurakServer : Server
{
    public DurakServer( IServer transport, string logName ) : base(transport,logName)
    {
        RiptideLogger.Initialize(
            Console.WriteLine,
            Console.WriteLine,
            Console.WriteLine,
            Console.WriteLine,
            false
        );
    }

    public void StartService()
    {
        try
        {
            _server.Start(
                port: 8888,
                maxClientCount: 8
            );
        }
        catch (Exception e)
        {
            //TODO leter 
        }
        
    }

    
}