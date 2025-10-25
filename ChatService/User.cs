namespace ADP_Lab07.ChatService;
{
    public class User : Colleague
    {
        public User(IMediator mediator, string name) : base(mediator, name)
        {}
        
        public override void ReceiveMessage(string message, string from) => Console.WriteLine($"{Name} received a message from {from}: {message}");
    }
}