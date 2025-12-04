using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace см_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Building building_1 = new Building("Фемняшка", 3000, 150);
            Building building_2 = new Building("Кукинг", 2500, 300);

            building_1.DisplayInfo();
            Console.WriteLine();
            building_2.DisplayInfo();
            Console.WriteLine();

            Settlement sett = new Settlement(100000);

            sett.AddBuilding(building_1);
            Console.WriteLine();
            sett.AddBuilding(building_2);
            Console.WriteLine();

            Console.WriteLine("Текущее производство:= " + sett.GetTotalProduction());
            Console.WriteLine();

            sett.ShowBuildings();
            Console.WriteLine();

            GameManager gameManager = new GameManager(sett, 5);
            sett.AddBuilding(building_1);
            Console.WriteLine();
            sett.AddBuilding(building_2);
            Console.WriteLine();

            sett.AddBuilding(building_1);
            Console.WriteLine();
            sett.AddBuilding(building_2);
            Console.WriteLine();

            sett.ShowBuildings();
            Console.WriteLine();

            gameManager.SimulateProduction();
        }
    }
}
