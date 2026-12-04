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
            int a = int.Parse(Console.ReadLine());
            Console.ReadLine();
            int b = int.Parse(Console.ReadLine());
            Console.WriteLine(SolidusFraction(a, b));
        }
        public static string Darts(int points) //i give up this shit is fucked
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
            Dictionary<int, string> possibleCheckouts = new Dictionary<int, string>();
            for (int i = 1; i <= 20; i++)
            {
                if (!possibleCheckouts.ContainsKey(i * 2)) { possibleCheckouts.Add(i * 2, "double " + i.ToString()); }
            }
            possibleCheckouts.Add(50, "bullseye");
            string output = "";
            int remainingPoints = points;
            //first throw, checkout or reduce score
            if (possibleCheckouts.ContainsKey(remainingPoints))
            {;
                return possibleCheckouts[remainingPoints];
            } 
            else
            {
                int x = 0;
                foreach (KeyValuePair<int, string> kvp in possibleShots)
                {
                    if (remainingPoints - kvp.Key < remainingPoints - x && remainingPoints - kvp.Key > 0)
                    {
                        x = kvp.Key;
                    }
                }
                remainingPoints -= x;
                if (x > 0) { output += possibleShots[x] + "\n"; }
            }
            //second throw, checkout or reduce score to even total
            if (possibleCheckouts.ContainsKey(remainingPoints))
            {
                output += possibleCheckouts[remainingPoints];
                return output;
            }
            else
            {
                int x = 0;
                foreach (KeyValuePair<int, string> kvp in possibleShots)
                {
                    if (remainingPoints - kvp.Key < remainingPoints - x && remainingPoints - kvp.Key > 0 && (remainingPoints - x) % 2 == 0)
                    {
                        x = kvp.Key;
                    }
                }
                remainingPoints -= x;
                if (x > 0) { output += possibleShots[x] + "\n"; }
            }
            //third throw, must checkout or impossible
            if (possibleCheckouts.ContainsKey(remainingPoints))
            {
                output += possibleCheckouts[remainingPoints];
                return output;
            }
            return "impossible";
        }
        static string SolidusFraction(int numerator, int denominator)
        {
            if (numerator % denominator == 0) { return (numerator / denominator).ToString(); }
            return numerator.ToString() + "/" + denominator.ToString();
        }
        static void Roethun()
        {
            string line1 = Console.ReadLine();
            (int n, int k) = 
        }
    }
}
