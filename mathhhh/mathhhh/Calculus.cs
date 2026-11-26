using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace mathhhh
{
    internal class Calculus
    {
        private static int defn = 100000;
        static private double TrapeZoidIntegration(double lower, double upper, double[] y , int n)
        {
            double h = (upper - lower) / n;
            double sum = 0;

            for(int i = 1; i < n; i++)
            {
                sum += y[i];
            }

            double integral = (h / 2) * (y[0] + 2 * sum + y[n]);

            return integral;
        }

        static public double TrapeZoidIntegrate_N(double lower, double upper, Func<double, double> f, int n)
        {
            double h = (upper - lower) / n;
            double[] y = new double[n + 1];
            for(int i = 0; i <= n; i++)
            {
                double x = lower + i * h;
                y[i] = f(x);
            }
            return TrapeZoidIntegration(lower, upper, y, n);
        }

        static public double TrapeZoidIntegrate(double lower, double upper, Func<double, double> f)
        {
            //int n = 100000; // Default number of subintervals
            double h = (upper - lower) / defn;
            double[] y = new double[defn + 1];
            for (int i = 0; i <= defn; i++)
            {
                double x = lower + i * h;
                y[i] = f(x);
            }
            return TrapeZoidIntegration(lower, upper, y, defn);
        }

        static private double SimpsonIntegration(double lower, double upper, double[] y, int n)
        {
            double h = (upper - lower) / n;
            double sumeven = 0;
            double sumodd = 0;
            for (int i = 1; i < n; i+= 2)
            {
                sumeven += y[i];
            }
            for (int i = 2; i < n; i += 2)
            {
                sumodd += y[i];
            }

            
            double ans = (h / 3) * (y[0] + (4 * sumeven) + (2 * sumodd) + y[n]);
            return ans;
        }

        static public double SimpsonIntegrate_N(double lower, double upper, Func<double, double> f, int n)
        {
            double h = (upper - lower) / n;
            double[] y = new double[n + 1];
            for (int i = 0; i <= n; i++)
            {
                double x = lower + i * h;
                y[i] = f(x);
            }
            return SimpsonIntegration(lower, upper, y, n);
        }

        static public double SimpsonIntegrate(double lower, double upper, Func<double, double> f)
        {
            //int n = 100000; // Default number of subintervals
            double h = (upper - lower) / defn;
            double[] y = new double[defn + 1];
            for (int i = 0; i <= defn; i++)
            {
                double x = lower + i * h;
                y[i] = f(x);
            }
            return SimpsonIntegration(lower, upper, y, defn);
        }

        static public double SimpsonIntegrate_Yarray(double lower, double upper ,double[] y)
        {
            int n = y.Length - 1;
            
            return SimpsonIntegration(lower, upper, y, n);
        }


    }
}
