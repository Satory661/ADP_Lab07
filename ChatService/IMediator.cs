namespace ADP_Lab07.ChatService;
{
    
    public interface IMediator
    
    {
        void Register(Colleague colleague);
        
        void SendMessage(string message, Colleague sender);
        
        void SendPrivate(string message, Colleague sender, Colleague target);
        
        IReadOnlyList<string> History { get; }
        
    }
}
