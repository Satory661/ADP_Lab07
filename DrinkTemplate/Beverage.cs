using System;

namespace ADP_Lab07.DrinkTemplate
{
    public abstract class Beverage
    {
        public void PrepareRecipe(bool addCondiments = true)
        {
            BoilWater();
            if (!Brew()) { Console.WriteLine("No ingredients — preparation cancelled."); return; }
            PourInCup();
            if (addCondiments) AddCondiments();
        }

        private void BoilWater() => Console.WriteLine("Boiling water...");
        private void PourInCup() => Console.WriteLine("Pouring into the cup...");

        protected abstract bool Brew();
        protected abstract void AddCondiments();
    }
}