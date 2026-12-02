using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miscchallenges
{
    internal class MiscChallenges
    {
        public static void Main()
        {
            int n = int.Parse(Console.ReadLine());
            Console.Write(Darts(n));
        }
        public static string Darts(int points)
        {
            Dictionary<int, string> possibleShots = new Dictionary<int, string>();
            for (int i = 1; i <= 20; i++)
            {
                if (!possibleShots.ContainsKey(i)) { possibleShots.Add(i, i.ToString()); }
                if (!possibleShots.ContainsKey(i * 2)) { possibleShots.Add(i * 2, "double " + i.ToString()); }
                if (!possibleShots.ContainsKey(i * 3)) { possibleShots.Add(i * 3, "triple " + i.ToString()); }
            }
            possibleShots.Add(25, "single bull");
            possibleShots.Add(50, "bullseye");
            string output = "";
            int remainingPoints = points;
            for (int i = 0; i < 3 ; i++)
            {
                int x = 0;
                foreach (KeyValuePair<int, string> kvp in possibleShots)
                {
                    if (remainingPoints - kvp.Key < remainingPoints - x && remainingPoints - kvp.Key >= 0) 
                    { 
                        x = kvp.Key;
                    }
                }
                remainingPoints -= x;
                output += possibleShots[x] + "\n";
                if (remainingPoints == 0)
                {
                    return output;
                }
            }
            return "impossible";
        }
    }
}
