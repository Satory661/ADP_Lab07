using System;

namespace ADP_Lab07.HomeSmart;
{
    {
    public class AirConditioner
    {
        public string Location { get; }
        public bool IsOn { get; private set; }
        public int Temperature { get; private set; } = 24;
        public bool EcoMode { get; private set; }

        public AirConditioner(string location) { Location = location; }
        public void On() { IsOn = true; Console.WriteLine($"AC [{Location}] turned on."); }
        public void Off() { IsOn = false; Console.WriteLine($"AC [{Location}] turned off."); }
        public void SetTemp(int t) { Temperature = t; Console.WriteLine($"AC [{Location}] temperature set to {t}°C."); }
        public void SetEco(bool on) { EcoMode = on; Console.WriteLine($"AC [{Location}] eco mode: {(on ? "ON" : "OFF")}"); }
    }
}