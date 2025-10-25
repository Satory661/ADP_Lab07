using System;

namespace ADP_Lab07.DrinkTemplate
{
    public class Coffee : Beverage
    {
        private readonly bool _hasBeans;
        private readonly string _milk;
        public Coffee(bool hasBeans = true, string milk = "regular") { _hasBeans = hasBeans; _milk = milk; }
        protected override bool Brew()
        {
            if (!_hasBeans) return false;
            Console.WriteLine("Brewing coffee");
            return true;
        }
        protected override void AddCondiments() => Console.WriteLine($"Adding sugar and milk ({_milk})");
    }
}