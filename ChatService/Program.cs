namespace ADP_Lab07.ChatService;
{
    
    class Program
    {
        static void Main()
        {
            var chat = new ChatMediator();

            var mrkrabs = new User(chat, "MR.KRABS");
            
            var shrek = new User(chat, "SHREK");
            
            var valera = new User(chat, "valera");

            chat.Register(mrkrabs);
            chat.Register(shrek);
            chat.Register(valera);

            mrkrabs.Send("hello everyone");
            
            shrek.Send("Hello Shrek");
            
            valera.SendPrivate(mrkrabs, "Secret: let's call later.");

            Console.WriteLine("\nHistory:");
            foreach (var line in chat.History) Console.WriteLine(line);
        }
    }
}