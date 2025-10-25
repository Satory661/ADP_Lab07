using System;

namespace ADP_Lab07.DrinkTemplate
{
    class Program
    {
        static void Main()
        
        {
            
            Console.WriteLine("Tea:");
            Beverage tea = new Tea();
            tea.PrepareRecipe();
            

            Console.WriteLine("\nCoffee (no sugar/milk):");
            Beverage coffee = new Coffee();
            coffee.PrepareRecipe(addCondiments: false);

            
            Console.WriteLine("\nHot chocolate:");
            Beverage choco = new HotChocolate();
            choco.PrepareRecipe();
            

            Console.WriteLine("\nTea (no tea leaves):");
            Beverage teaNo = new Tea(hasTeaLeaves: false);
            teaNo.PrepareRecipe();
        }
    }
}