using System;

namespace ADP_Lab07.HomeSmart
{
    public class Light
    {
        public string Location { get; }
        public bool IsOn { get; private set; }
        public Light(string location) { Location = location; }
        public void On() { IsOn = true; Console.WriteLine($"Light [{Location}] On."); }
        public void Off() { IsOn = false; Console.WriteLine($"Light [{Location}] Off."); }
    }
}
