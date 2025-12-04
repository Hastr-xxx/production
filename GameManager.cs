using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace см_2
{
    internal class GameManager
    {
        private Settlement settlement;
        private int gameTime;

        public GameManager(Settlement settlement, int gameTime)
        {
            this.settlement = settlement;
            this.gameTime = gameTime;
        }

        public void SimulateProduction()
        {
            int prod = 0;
            Building[] curr_build = settlement.Buildings;
            foreach (Building building in curr_build)
            {
                if (building != null)
                {
                    prod += building.Production;
                }
            }

            Console.WriteLine($"За {gameTime} минут производство составим {prod * gameTime} единиц");
        }
    }
}
