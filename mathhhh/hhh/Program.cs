using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace hhh
{
    internal class Program
    {
        static char[] var = { 'x', 'y', 'z', 't', '=' };

        static double VarX(double y, double z, double t)
        {
            return (75.6 - (2 * y) + (4 * z) + (4 * t)) / 10;
            //return (98.2 + (4*y) - (4*z) + (5*t))/25;
            //return (-54 - (6 * y) + (4 * z)) / -16;
        }

        static double VarY(double x, double z, double t)
        {   return (-112.3 + (5 * x) - (4 * t)) / -16;
            //return (98.3 - (5 * x) - (2 * z) + (6 * t)) / 16;
            //return (99.8 - (4*x) - (6*z))/20;
        }

        static double VarZ(double x, double y, double t)
        {
            return (-171.4 - (5 * x) + (2 * y) + (5 * t)) / 20;
            //eturn (18.9 + (5 * x) + (6 * y) + (4 * t)) / -20;
            //return (-35.4 - (3 * y)) / 10;
        }

        static double VarT(double x, double y, double z)
        {
            return (127.6 + (2*x)+(2 * y) + (3 * z)) / 25;
            //return (61.1 + (2 * y) + (3 * z)) / 10;
        }

        static double Ea (double newVar, double oldVar)
        {
            return Math.Abs((newVar - oldVar) / newVar) * 100;
        }


        static void Main(string[] args)
        {
            
            //double x, y, z, t, EaX, EaY, EaZ ,EaT;
            //x = 0;
            //y = 0;
            //z = 0;
            //t = 0;
            //int i = 0;
            ////console output header 
            //Console.WriteLine("Enter number of var 3 or 4");
            //int numberofvar = int.Parse(Console.ReadLine());
            //if (numberofvar == 3)
            //{
            //    Console.WriteLine("i\t\tx\t\tEaX\t\ty\t\tEaY\t\tz\t\tEaZ");
            //    while (true)
            //    {
            //        if (i == 0)
            //        {
            //            Console.WriteLine($"{i}\t\t{Math.Round(x, 4)}" +
            //                $"\t\t___" +
            //                $"\t\t{Math.Round(y, 4)}" +
            //                $"\t\t___" +
            //                $"\t\t{Math.Round(z, 4)}" +
            //                $"\t\t___");
            //        }
            //        else
            //        {
            //            double oldx = x;
            //            double oldy = y;
            //            double oldz = z;
            //            x = VarX(y, z, t);
            //            y = VarY(x, z, t);
            //            z = VarZ(x, y, t);
            //            EaX = Ea(x, oldx);
            //            EaY = Ea(y, oldy);
            //            EaZ = Ea(z, oldz);
            //            Console.WriteLine($"{i}\t\t{Math.Round(x, 4)}" +
            //                $"\t\t{Math.Round(EaX, 4)}" +
            //                $"\t\t{Math.Round(y, 4)}" +
            //                $"\t\t{Math.Round(EaY, 4)}" +
            //                $"\t\t{Math.Round(z, 4)}" +
            //                $"\t\t{Math.Round(EaZ, 4)}");
            //            if (EaX < 0.01 && EaY < 0.01 && EaZ < 0.01)
            //            {
            //                Console.WriteLine("________________________________________________________________________________________________________________________");
            //                Console.WriteLine("Solution Reached");
            //                //show x, y, z round with Format F4
            //                Console.WriteLine($"x = {x:F4}, y = {y:F4}, z = {z:F4}");
            //            }
            //        }
            //        Console.ReadLine();
            //        i++;
            //    }
            //}
            //else if (numberofvar == 4)
            //{
            //    //do the same but with t
            //    Console.WriteLine("i\t\tx\t\tEaX\t\ty\t\tEaY\t\tz\t\tEaZ\t\tt\t\tEaT");
            //    while (true)
            //    {
            //        if (i == 0)
            //        {
            //            Console.WriteLine($"{i}\t\t{Math.Round(x, 4)}" +
            //                $"\t\t___" +
            //                $"\t\t{Math.Round(y, 4)}" +
            //                $"\t\t___" +
            //                $"\t\t{Math.Round(z, 4)}" +
            //                $"\t\t___" +
            //                $"\t\t{Math.Round(t, 4)}" +
            //                $"\t\t___");
            //        }
            //        else
            //        {
            //            double oldx = x;
            //            double oldy = y;
            //            double oldz = z;
            //            double oldt = t;
            //            x = VarX(y, z, t);
            //            y = VarY(x, z, t);
            //            z = VarZ(x, y, t);
            //            t = VarT(x, y, z);
            //            EaX = Ea(x, oldx);
            //            EaY = Ea(y, oldy);
            //            EaZ = Ea(z, oldz);
            //            EaT = Ea(t, oldt);
            //            Console.WriteLine($"{i}\t\t{Math.Round(x, 4)}" +
            //                $"\t\t{Math.Round(EaX, 4)}" +
            //                $"\t\t{Math.Round(y, 4)}" +
            //                $"\t\t{Math.Round(EaY, 4)}" +
            //                $"\t\t{Math.Round(z, 4)}" +
            //                $"\t\t{Math.Round(EaZ, 4)}" +
            //                $"\t\t{Math.Round(t, 4)}" +
            //                $"\t\t{Math.Round(EaT, 4)}");
            //            if (EaX < 0.01 && EaY < 0.01 && EaZ < 0.01 && EaT < 0.01)
            //            {
            //                Console.WriteLine("______________________________________________________________________________________________________________________________________________");
            //                Console.WriteLine("Solution Reached");
            //                //show x, y, z, t round with Format F4
            //                Console.WriteLine($"x = {x:F4}, y = {y:F4}, z = {z:F4}, t = {t:F4}");
            //            }
            //        }
            //        Console.ReadLine();
            //        i++;
            //    }
            //}
        
        }
    }
}
