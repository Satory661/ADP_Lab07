namespace ADP_Lab07.HomeSmart
{
    public interface ICommand
    {
        void Execute();
        void Undo();
        string Name { get; }
    }
}
