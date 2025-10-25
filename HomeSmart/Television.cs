using System;

namespace ADP_Lab07.HomeSmart
{
    public class Television
    {
        public string Location { get; }
        public bool IsOn { get; private set; }
        public Television(string location) { Location = location; }
        public void On() { IsOn = true; Console.WriteLine($"TV [{Location}] On."); }
        public void Off() { IsOn = false; Console.WriteLine($"TV [{Location}] Off."); }
    }
}
