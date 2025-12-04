using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace см_2
{
    internal class Settlement
    {
        private Building[] buildings = new Building[5] ;
        private int budget;

        public Settlement(int budget)
        {
            this.budget = budget;
        }
            
        public Building[] Buildings
        {
            get { return buildings; }
        }

        public int AddBuilding(Building building)
        {
            for(int i = 0; i < buildings.Length; i++)
            {
                if (buildings[i] == null)
                {
                    if (building.BuildCost <= budget)
                    {
                        buildings[i] = building;
                        budget -= building.BuildCost;
                        Console.WriteLine($"Вы добавили постройку: {building.Name}");
                        Console.WriteLine("Текущий бюждет:= " + budget);
                        return 0;
                    }
                    else
                    {
                        Console.WriteLine("недостаточно средств");
                        return 0;
                    }
                }
            }
            Console.WriteLine("нет свободных слотов");
            return 0;
        }

        public int GetTotalProduction()
        {
            int summ = 0;
            if (buildings != null)
            {
                foreach (Building build in buildings)
                {
                    if (build != null)
                    {
                        summ += build.Production;
                    }
                }
            }
            return summ;
        }

        public void ShowBuildings()
        {
            foreach(Building build in buildings)
            {
                if (build != null)
                {
                    build.DisplayInfo();
                }
            }
        }
    }
}
