using System;

namespace ADP_Lab07.DrinkTemplate
{
    public class HotChocolate : Beverage
    {
        private readonly bool _hasCocoa;
        public HotChocolate(bool hasCocoa = true) { _hasCocoa = hasCocoa; }
        protected override bool Brew()
        {
            if (!_hasCocoa) return false;
            Console.WriteLine("Dissolving cocoa powder...");
            return true;
        }
        protected override void AddCondiments() => Console.WriteLine("Adding marshmallows...");
    }
}