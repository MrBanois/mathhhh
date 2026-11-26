using PdfSharp;
using PdfSharp.Pdf.Content.Objects;
using ScottPlot;
using ScottPlot.Palettes;
using ScottPlot.Plottables;
using ScottPlot.Statistics;
using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Security.Cryptography;
using System.Threading;
using System.Xml.Linq;


namespace mathhhh
{
    internal class Program
    {
        static bool comparelessthan_or_equal(double a, double b)
        {
            //base 2 prompting model can't handle double precision well so we will use a small epsilon value to compare the two doubles
            double epsilon = 0.0000001;
            //a <= b?
            return a < b || Math.Abs(a - b) < epsilon;
        }
        static bool comparegreaterthan(double a, double b)
        {
            double epsilon = 0.0000001;
            return a > b && Math.Abs(a - b) > epsilon;
        }
        static double EA(double n, double o)
        {
            return Math.Abs((n - o) / n) * 100;
        }
        static void printline()
        {
            string br = "";
            for (int i = 0; i < Console.BufferWidth; i++)
            {
                br += "_";
            }
            Console.WriteLine(br);
        }
        static void printpon()
        {
            string br = "";
            for (int i = 0; i < Console.BufferWidth; i++)
            {
                br += "#";
            }
            Console.WriteLine(br);
        }
        struct Week12Q1Q2
        {
            public double lower;
            public double upper;

            public double a;
            public double b;
            public double c;
            public double d;
        }

        struct week12pattern1
        {
            public double a;
            public double b;
            public double c;

            public string trigonometricfunction;
        }
        struct week12pattern2
        {
            public double a;
            public double b;
        }
        struct week12pattern3
        {
            public double a;
            public double b;
            public double c;
            public double d;

            public string trigonometricfunction;
        }

        struct week12pattern4
        {
            public double a;
            public double b;
            public double c;
        }

        struct week12Q3_additional
        {
            public double a;
            public double h;
            public double exact;
        }

        struct week12Q4_6_additional
        {
            public double a;
            public double h1;
            public double h2;
            public double exact;
        }


        struct week12Data
        {
            public Week12Q1Q2 Q1Q2data;
            public Func<double, double> f1;

            public int q3pattern;
            public int q4pattern;
            public int q5pattern;
            public int q6pattern;

            public week12Q3_additional Q3additional;
            public week12Q4_6_additional Q4additional;
            public week12Q4_6_additional Q5additional;
            public week12Q4_6_additional Q6additional;

            public Func<double, double> f3;
            public Func<double, double> f4;
            public Func<double, double> f5;
            public Func<double, double> f6;

        }

        struct patternArray
        {
            public week12pattern1 p1;
            public week12pattern2 p2;
            public week12pattern3 p3;
            public week12pattern4 p4;
        }

        static Func<double, double> getFunc(patternArray patterndata, int pattern)
        {
            if(pattern == 2)
            {
                //Console.WriteLine("Hit patern 2");
                //Console.WriteLine($"F(x) = (({patterndata.p2.a} * x)*Math.Pow(Math.Log(x),2)) + ({patterndata.p2.b} * x)");
                return x => ((patterndata.p2.a * x)*Math.Pow(Math.Log(x),2)) + (patterndata.p2.b * x);
            }
            else if(pattern == 4)
            {
                //Console.WriteLine("Hit patern 4");
                //Console.WriteLine($"F(x) = ((1/ {patterndata.p4.a}) * Math.Exp({patterndata.p4.b}*x)) + Math.Pow(x + {patterndata.p4.c},2) ");
                return x => ((1/ patterndata.p4.a) * Math.Exp(patterndata.p4.b*x)) + Math.Pow(x + patterndata.p4.c,2);
            }
            else if(pattern == 3)
            {
                //Console.WriteLine("Hit patern 3");
                //Console.WriteLine(patterndata.p3.a);
                //Console.WriteLine(patterndata.p3.b);
                //Console.WriteLine(patterndata.p3.c);
                //Console.WriteLine(patterndata.p3.d);
                //Console.WriteLine(patterndata.p3.trigonometricfunction);
                if (patterndata.p3.trigonometricfunction == "sin")
                {
                    return x => ((patterndata.p3.a * x * Math.Sin(x / patterndata.p3.b)) + (patterndata.p3.c * Math.Pow(x, 2) * Math.Exp(x / patterndata.p3.d)));
                }
                else
                {
                    return x => ((patterndata.p3.a * x * Math.Cos(x / patterndata.p3.b)) + (patterndata.p3.c * Math.Pow(x, 2) * Math.Exp(x / patterndata.p3.d)));
                }
            }
            else if(pattern == 1)
            {
                //Console.WriteLine("Hit patern 1");
                //Console.WriteLine(patterndata.p1.a);
                //Console.WriteLine(patterndata.p1.b);
                //Console.WriteLine(patterndata.p1.c);
                //Console.WriteLine(patterndata.p1.trigonometricfunction);
                if (patterndata.p1.trigonometricfunction == "sin")
                {
                    return x => ((patterndata.p1.a * Math.Sin(patterndata.p1.b*x)) - (patterndata.p1.c*x));
                }
                else
                {
                    return x => ((patterndata.p1.a * Math.Cos(patterndata.p1.b * x)) - (patterndata.p1.c * x));
                }
            }

            return x => (-1);
        }

        static int patternindex(string q)
        {
            if(q == "NO3")
            {
                return 0;
            }
            else if (q == "NO4")
            {
                return 1;
            }
            else if (q == "NO5")
            {
                return 2;
            }
            else if (q == "NO6")
            {
                return 3;
            }

            return -1;

        }

        static void identify(ref week12Data data, string datachunk)
        {
            patternArray patternarray = new patternArray();
            int[] pattern = new int[4];

            int additionalindex = 1;
            string[] chunklines = datachunk.Split('\n');

            //read untill found string that contain NO
            for (int i = 0; i < chunklines.Length; i++)
            {
                if (chunklines[i].Contains("NO"))
                {
                    for (int j = i; j < chunklines.Length; j++)
                    {
                        if (chunklines[j].Trim() == "a")
                        {
                            if (additionalindex == 1)
                            {
                                data.Q3additional.a = double.Parse(chunklines[j + 1].Trim());
                                data.Q3additional.h = double.Parse(chunklines[j + 2].Trim());
                                data.Q3additional.exact = double.Parse(chunklines[j + 3].Trim());
                            }
                            else if (additionalindex == 2)
                            {
                                data.Q4additional.a = double.Parse(chunklines[j + 1].Trim());
                                data.Q4additional.h1 = double.Parse(chunklines[j + 2].Trim());
                                data.Q4additional.h2 = double.Parse(chunklines[j + 3].Trim());
                                data.Q4additional.exact = double.Parse(chunklines[j + 4].Trim());
                            }
                            else if (additionalindex == 3)
                            {
                                data.Q5additional.a = double.Parse(chunklines[j + 1].Trim());
                                data.Q5additional.h1 = double.Parse(chunklines[j + 2].Trim());
                                data.Q5additional.h2 = double.Parse(chunklines[j + 3].Trim());
                                data.Q5additional.exact = double.Parse(chunklines[j + 4].Trim());
                            }
                            else if (additionalindex == 4)
                            {
                                data.Q6additional.a = double.Parse(chunklines[j + 1].Trim());
                                data.Q6additional.h1 = double.Parse(chunklines[j + 2].Trim());
                                data.Q6additional.h2 = double.Parse(chunklines[j + 3].Trim());
                                data.Q6additional.exact = double.Parse(chunklines[j + 4].Trim());
                            }
                            break;
                        }
                    }
                    additionalindex++;
                }

                if (additionalindex == 5)
                {
                    break;
                }
            }

            //pattern 2
            for (int i = 0; i < chunklines.Length; i++)
            {
                if (chunklines[i].Contains("ln"))
                {
                    pattern[patternindex(chunklines[i - 2])] = 2;

                    patternarray.p2.a = double.Parse(chunklines[i - 1].Replace("x", ""));
                    string temp = chunklines[i + 1].Replace("x", "");
                    if (temp == "")
                    {
                        patternarray.p2.b = 1;
                    }
                    else
                    {
                        patternarray.p2.b = double.Parse(temp);
                    }
                    break;
                }
            }

            //pattern 4
            for (int i = 0; i < chunklines.Length; i++)
            {
                if (chunklines[i].Contains("e") && chunklines[i - 2].Contains("NO"))
                {
                    pattern[patternindex(chunklines[i - 2])] = 4;

                    patternarray.p4.a = double.Parse(chunklines[i][0].ToString());
                    if (chunklines[i].Contains("ex"))
                    {
                        patternarray.p4.b = 1;
                        patternarray.p4.c = double.Parse(chunklines[i + 2][0].ToString());
                    }
                    else
                    {
                        patternarray.p4.b = double.Parse(chunklines[i + 1].Replace("x", ""));
                        patternarray.p4.c = double.Parse(chunklines[i + 3][0].ToString());
                    }
                    break;
                }
                
            }

            for (int i = 0; i < chunklines.Length; i++)
            {
                if (chunklines[i].Contains("sin") || chunklines[i].Contains("cos"))
                {
                    //pattern 3
                    if (chunklines[i - 1].Contains("x"))
                    {
                        pattern[patternindex(chunklines[i - 2])] = 3;
                        if (chunklines[i].Contains("sin"))
                        {
                            patternarray.p3.trigonometricfunction = "sin";
                        }
                        else
                        {
                            patternarray.p3.trigonometricfunction = "cos";
                        }

                        patternarray.p3.a = double.Parse(chunklines[i - 1].Replace("x", ""));
                        patternarray.p3.b = double.Parse(chunklines[i + 1]);
                        if (chunklines[i + 2][0] == 'x')
                        {
                            patternarray.p3.c = 1;
                        }
                        else
                        {
                            patternarray.p3.c = double.Parse(chunklines[i + 2][0].ToString());
                        }
                        patternarray.p3.d = double.Parse(chunklines[i + 4]);
                    }
                    //patern 1
                    else
                    {
                        pattern[patternindex(chunklines[i - 2])] = 1;
                        if (chunklines[i].Contains("sin"))
                        {
                            patternarray.p1.trigonometricfunction = "sin";
                        }
                        else
                        {
                            patternarray.p1.trigonometricfunction = "cos";
                        }
                        patternarray.p1.a = double.Parse(chunklines[i - 1]);
                        if (chunklines[i].Replace("sin", "").Replace("cos", "").Replace("x", "") == "")
                        {
                            patternarray.p1.b = 1;
                        }
                        else
                        {
                            patternarray.p1.b = double.Parse(chunklines[i].Replace("sin", "").Replace("cos", "").Replace("x", ""));
                        }
                        if (chunklines[i + 1][0] == 'x')
                        {
                            patternarray.p1.c = 1;
                        }
                        else
                        {
                            patternarray.p1.c = double.Parse(chunklines[i + 1][0].ToString());
                        }


                    }
                }
            }


            data.q3pattern = pattern[0];
            data.q4pattern = pattern[1];
            data.q5pattern = pattern[2];
            data.q6pattern = pattern[3];

            data.f3 = getFunc(patternarray, pattern[0]);
            data.f4 = getFunc(patternarray, pattern[1]);
            data.f5 = getFunc(patternarray, pattern[2]);
            data.f6 = getFunc(patternarray, pattern[3]);
        }

        static week12Data Readfile(string path, string id)
        {
            week12Data data = new week12Data();
            using (StreamReader sr = new StreamReader(path))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (line.Contains(id))
                    {
                        data.Q1Q2data.lower = double.Parse(sr.ReadLine());
                        data.Q1Q2data.upper = double.Parse(sr.ReadLine());
                        data.Q1Q2data.a = double.Parse(sr.ReadLine().Trim().Replace("x",""));
                        data.Q1Q2data.b = double.Parse(sr.ReadLine().Trim());
                        data.Q1Q2data.c = double.Parse(sr.ReadLine().Trim().Replace("x", ""));
                        data.Q1Q2data.d = double.Parse(sr.ReadLine().Trim());
                        //create function for Q1 and Q2
                        data.f1 = (x) => (Math.Exp((data.Q1Q2data.a * x) - data.Q1Q2data.b)) / (Math.Sqrt((data.Q1Q2data.c * x) + data.Q1Q2data.d));

                        string chunkLine = "";
                        while (!sr.EndOfStream)
                        {
                            string temp = sr.ReadLine();
                            //Console.WriteLine(chunkLine);
                            if (temp.Trim().Length >= 10)
                            {                               
                                break;
                            }
                            chunkLine += temp + "\n";
                        }
                        //Console.WriteLine(chunkLine);
                        identify(ref data, chunkLine);
                        break;
                    }
                }
            }
            return data;
        }

        static void forwarddifference(double a, double h , Func<double,double> f, double exact)
        {
            double df = (f(a + h) - f(a)) / h;
            //show calculation steps
            Console.WriteLine($"f'({a}) = (f({a} + {h}) - f({a})) / {h}");
            Console.WriteLine($"f'({a}) = (f({a + h}) - f({a})) / {h}");
            //show vaule of f(x) in step
            Console.WriteLine($"f'({a}) = ({Math.Round(f(a+h),4)} - {Math.Round(f(a), 4)} ) / {h}");
            //show result
            Console.WriteLine("df = " + df);
            //show error use EA()
            Console.WriteLine($"EA = {EA(exact, df)}%");
        }
        static void backwarddifference(double a, double h, Func<double, double> f, double exact)
        {
            double df = (f(a) - f(a - h)) / h;
            //show calculation steps
            Console.WriteLine($"f'({a}) = (f({a}) - f({a} - {h})) / {h}");
            Console.WriteLine($"f'({a}) = (f({a}) - f({a - h})) / {h}");
            Console.WriteLine($"f'({a}) = ({Math.Round(f(a),4)} - {Math.Round(f(a - h),4)}) / {h}");
            Console.WriteLine("df = " + df);
            Console.WriteLine($"EA = {EA(exact, df)}%");

        }

        static void centraldifference(double a, double h, Func<double, double> f, double exact)
        {
            double df = (f(a + h) - f(a - h)) / (2 * h);
            //show calculation steps
            //Console.WriteLine($"f'({a}) = (f({a} + {h}) - f({a} - {h})) / (2 * {h})");
            //Console.WriteLine($"f'({a}) = (f({a + h}) - f({a - h})) / (2 * {h})");
            //Console.WriteLine($"f'({a}) = ({Math.Round(f(a + h),4)} - {Math.Round(f(a - h),4)}) / (2 * {h})");
            //Console.WriteLine("df = " + df);
            //Console.WriteLine($"EA = {EA(exact, df)}%");

        }

        struct week13ref
        {
            public double Yparam;
            public double Yvalue;
            public double find;
            public double exact;
            public double h1;
            public double h2; //Q3 don't use h2
        }

        struct week13Data
        {
            //double[] in func = {x,y}
            public Func<double, double, double> eq1;
            public Func<double, double, double> eq2;

            public string eq1str;
            public string eq2str;

            public week13ref q1_2_ref;
            public week13ref q3_ref;

            public bool spacialcase;
        }

        static void processweek13data(ref week13Data data, string datachunk)
        {
            string[] chunklines = datachunk.Split('\n');
            int refindex = 1;


            for (int i = 0; i < chunklines.Length; i++)
            {
                if (chunklines[i].Contains(","))
                {
                    double[] values = chunklines[i].Split(',').Select(x => double.Parse(x.Trim())).ToArray();
                    if (refindex == 1)
                    {
                        data.q1_2_ref.Yparam = values[0];
                        data.q1_2_ref.Yvalue = values[1];
                        data.q1_2_ref.find = values[2];
                        data.q1_2_ref.exact = double.Parse(chunklines[i + 1]);
                        data.q1_2_ref.h1 = double.Parse(chunklines[i + 2]);
                        data.q1_2_ref.h2 = double.Parse(chunklines[i + 3]);
                    }
                    else if (refindex == 2)
                    {
                        data.q3_ref.Yparam = values[0];
                        data.q3_ref.Yvalue = values[1];
                        data.q3_ref.find = values[2];
                        data.q3_ref.exact = double.Parse(chunklines[i + 1]);
                        data.q3_ref.h1 = double.Parse(chunklines[i + 2]);
                    }
                    refindex++;
                }

                if (chunklines[i].Trim() == "EQ1"&& chunklines[i+2].Contains("ln")) //eq1 use pattern 1 eq2 use pattern 2
                {
                    double a, b;
                    a = double.Parse(chunklines[i + 5]);
                    b = double.Parse(chunklines[i + 9]);

                    double eq1(double x, double y) => (Math.Log(Math.Pow(x, 2) + a) - (y / (x + b)));
                    string eq1str = $"f(x,y) = ln(x^2 + {a}) - (y / (x + {b}))";
                    data.eq1 = eq1;
                    data.eq1str = eq1str;
                }

                else if (chunklines[i].Trim() == "EQ1" && !chunklines[i + 2].Contains("ln"))//eq1 use pattern 2 eq2 use pattern 1
                {
                    double a, b, c, d;
                    if (chunklines[i + 1].Contains("sin"))//spacial case detected where a = 1
                    {
                        data.spacialcase = true;
                        a = 1;
                        b = double.Parse(chunklines[i + 1].Replace("x", "").Replace("sin", ""));
                        try
                        {
                            c = double.Parse(chunklines[i + 4].Replace("y", ""));
                        }
                        catch
                        {
                            c = 1;
                        }
                        d = double.Parse(chunklines[i + 5]);
                        if (chunklines[i + 3] =="-")
                        {
                            d *= -1;
                        }
                    }
                    else
                    {
                        a = double.Parse(chunklines[i + 2]);
                        b = double.Parse(chunklines[i + 3].Replace("x", "").Replace("sin", ""));
                        try
                        {
                            c = double.Parse(chunklines[i + 6].Replace("y", ""));
                        }
                        catch
                        {
                            c = 1;
                        }
                        d = double.Parse(chunklines[i + 7]);
                        if (chunklines[i + 5] == "-")
                        {
                            d = -d;
                        }
                    }
                    double eq1(double x, double y) => ((1/a) * (Math.Sin(b * x) /  Math.Cos((c * y)+ d)));
                    string eq1str = $"f(x,y) = (1/{a}) * ((sin({b} * x) / cos(({c} * y) + {d})))";
                    data.eq1 = eq1;
                    data.eq1str = eq1str;

                }
                else if (chunklines[i].Trim() == "EQ2" && chunklines[i + 2].Contains("ln"))
                {
                    //do the same as eq1 but for eq2
                    double a, b;
                    a = double.Parse(chunklines[i + 5]);
                    b = double.Parse(chunklines[i + 9]);
                    double eq2(double x, double y) => (Math.Log(Math.Pow(x, 2) + a) - (y / (x + b)));
                    string eq2str = $"f(x,y) = ln(x^2 + {a}) - (y / (x + {b}))";
                    data.eq2 = eq2;
                    data.eq2str = eq2str;
                }
                else if (chunklines[i].Trim() == "EQ2" && !chunklines[i + 2].Contains("ln"))
                {
                    //do the same as eq1 but for eq2
                    double a, b, c, d;
                    if (chunklines[i + 1].Contains("sin"))//spacial case detected where a = 1
                    {
                        data.spacialcase = true;
                        a = 1;
                        b = double.Parse(chunklines[i + 1].Replace("x", "").Replace("sin", ""));
                        try
                        {
                            c = double.Parse(chunklines[i + 4].Replace("y", ""));
                        }
                        catch
                        {
                            c = 1;
                        }
                        d = double.Parse(chunklines[i + 5]);
                        if (chunklines[i + 3] == "-")
                        {
                            d *= -1;
                        }
                    }
                    else
                    {
                        a = double.Parse(chunklines[i + 2]);
                        b = double.Parse(chunklines[i + 3].Replace("x", "").Replace("sin", ""));
                        try
                        {
                            c = double.Parse(chunklines[i + 6].Replace("y", ""));
                        }
                        catch
                        {
                            c = 1;
                        }
                        d = double.Parse(chunklines[i + 7]);
                        if (chunklines[i + 5] == "-" )
                        {
                            d = -d;
                        }
                    }
                    double eq2(double x, double y) => ((1 / a) * (Math.Sin(b * x) / Math.Cos((c * y) + d)));
                    string eq2str = $"f(x,y) = (1/{a}) * ((sin({b} * x) / cos(({c} * y) + {d})))";
                    data.eq2 = eq2;
                    data.eq2str = eq2str;
                }
            }
        }
        static bool readed;
        static week13Data readweek13data(string path, string id)
        {
            week13Data data = new week13Data();
            data.spacialcase = false;
            readed = false;
            using (StreamReader sr = new StreamReader(path))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (line.Contains(id))
                    {
                        string chunkLine = "";
                        while (!sr.EndOfStream)
                        {
                            string temp = sr.ReadLine();
                            //Console.WriteLine(chunkLine);
                            if (temp.Trim().Length >= 10 && !temp.Contains(","))
                            {
                                break;
                            }
                            chunkLine += temp + "\n";
                        }
                        processweek13data(ref data, chunkLine);
                        readed = true;
                        break;
                    }
                }
            }
            return data;
        }

        static double eulerdiff(double x0, double y0, double h, Func<double,double, double> f, double xTarget)
        {
            double x = x0;
            double y = y0;

            int n = (int)Math.Round((xTarget - x0) / h);
            if (n < 0) throw new ArgumentException("Step direction wrong");

            Console.WriteLine();
            Console.WriteLine($"i\tx\ty");
            Console.WriteLine($"{0}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}");
            for (int i = 0; i < n; i++)
            {
                
                y += h * f(x, y);
                x += h;
                //if(i == n - 1)
                //{
                //    Console.WriteLine($"{i + 1}\t-\t-");
                //    continue;
                //}
                Console.WriteLine($"{i+1}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}");
            }
            Console.WriteLine();

            return y;
        }
        static void PrintRow(object[] values, int[] widths)
        {
            for (int i = 0; i < values.Length; i++)
            {
                string formatted;

                if (values[i] is double d)
                    formatted = d.ToString("F4");
                else
                    formatted = values[i].ToString();

                Console.Write(formatted.PadLeft(widths[i]) + " ");
            }

            Console.WriteLine();
        }

        static double RungeKutta(double x0,double y0,double h,Func<double, double, double> f,double xTarget)
        {
            double x = x0;
            double y = y0;

            int n = (int)Math.Round((xTarget - x0) / h);
            if (n < 0) throw new ArgumentException("Step direction wrong");
            Console.WriteLine();
            int[] widths = { 5, 12, 12, 12, 12, 12, 12 };
            PrintRow(new object[] { "i", "x", "y", "k1", "k2", "k3", "k4" }, widths);
            string separator1 = new string('_', 6);
            string separator2 = new string('_', 12);
            Console.WriteLine($"{separator1}{separator2}{separator2}{separator2}{separator2}{separator2}{separator2}_____");

            //Console.WriteLine($"i\tx\ty\tk1\tk2\tk3\tk4");


            for (int i = 0; i < n; i++)
            {
                double k1 = f(x, y);
                double k2 = f(x + h / 2, y + h * k1 / 2);
                double k3 = f(x + h / 2, y + h * k2 / 2);
                double k4 = f(x + h, y + h * k3);
                PrintRow(new object[] { i, x, y, k1, k2, k3, k4 }, widths);
                //Console.WriteLine($"{i}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(k1, 4)}\t{Math.Round(k2, 4)}\t{Math.Round(k3, 4)}\t{Math.Round(k4, 4)}");
                y += (h / 6) * (k1 + 2 * k2 + 2 * k3 + k4);
                x += h;
                
            }
            PrintRow(new object[] { n, x, y, "-", "-", "-", "-" }, widths);
            //Console.WriteLine($"{n}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t-\t-\t-\t-\n");


            return y;
        }
        static double adamsbashforth4step(double x0, double y0, double h, Func<double, double, double> f,double xlower, double xupper)
        {
            double x = x0;
            double y = y0;
            int n = (int)Math.Round((xupper - x0) / h);
            if (n < 0) throw new ArgumentException("Step direction wrong");
            Console.WriteLine();
            int[] widths = { 5, 12, 12, 12 };
            PrintRow(new object[] { "i", "x", "y", "f(x,y)" }, widths);
            //print ________________ as a separator
            string separator1 = new string('_', 6);
            string separator2 = new string('_', 12);
            Console.WriteLine($"{separator1}{separator2}{separator2}{separator2}__" );
            //Console.WriteLine($"i\tx\ty\tf(x,y)");
            double[] fValues = new double[4];
            int index = 0;
            for (int i = 0; i < 4 && i < n; i++)
            {
                fValues[i] = f(x, y);
                PrintRow(new object[] { i, x, y, fValues[i] }, widths);
                //Console.WriteLine($"{i}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(fValues[i], 4)}");
                if (i < 3)
                {
                    double k1 = f(x, y);
                    double k2 = f(x + h / 2, y + h * k1 / 2);
                    double k3 = f(x + h / 2, y + h * k2 / 2);
                    double k4 = f(x + h, y + h * k3);
                    y += (h / 6) * (k1 + 2 * k2 + 2 * k3 + k4);
                    x += h;
                }
                index = i;
                
            }
            do
            {
                y += (h / 24) * (55 * fValues[3] - 59 * fValues[2] + 37 * fValues[1] - 9 * fValues[0]);
                x += h;
                //shift fvalues to left and calculate new fvalue at the end
                for (int i = 0; i < 3; i++)
                {
                    fValues[i] = fValues[i + 1];
                }
                fValues[3] = f(x, y);
                index++;
                if (comparegreaterthan(x + h, xupper))
                {
                    PrintRow(new object[] { index, x, y, "-" }, widths);
                    //Console.WriteLine($"{index}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(fValues[3], 4)}");
                    break;
                }
                PrintRow(new object[] { index, x, y, fValues[3] }, widths);
                //Console.WriteLine($"{index}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(fValues[3], 4)}");
            }
            while (comparelessthan_or_equal(x+h,xupper));




            return y;

        }

        static double Predictor_Corrector_Methods(double x0, double y0, double h, Func<double, double, double> f, double xlower, double xupper)
        {
            double x = x0;
            double y = y0;
            int n = (int)Math.Round((xupper - x0) / h);
            if (n < 0) throw new ArgumentException("Step direction wrong");
            Console.WriteLine();
            int[] widths = { 5, 12, 12, 12, 12, 12 };
            PrintRow(new object[] { "i", "x", "y", "f(x,y)", "yp", "f(x,yp)" }, widths);
            string separator1 = new string('_', 6);
            string separator2 = new string('_', 12);
            Console.WriteLine($"{separator1}{separator2}{separator2}{separator2}{separator2}{separator2}____");
            //Console.WriteLine($"i\tx\ty\tf(x,y)\typ(x)\tf(x,yp)");
            double[] fValues = new double[4];
            int index = 0;
            for (int i = 0; i < 4 && i < n; i++)
            {
                fValues[i] = f(x, y);
                PrintRow(new object[] { i, x, y, fValues[i], "-", "-" }, widths);
                //Console.WriteLine($"{i}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(fValues[i], 4)}\t-\t-");
                if (i < 3)
                {
                    double k1 = f(x, y);
                    double k2 = f(x + h / 2, y + h * k1 / 2);
                    double k3 = f(x + h / 2, y + h * k2 / 2);
                    double k4 = f(x + h, y + h * k3);
                    y += (h / 6) * (k1 + 2 * k2 + 2 * k3 + k4);
                    x += h;
                }
                index = i;
            }
            do
            {
                double yp = y + (h / 24) * (55 * fValues[3] - 59 * fValues[2] + 37 * fValues[1] - 9 * fValues[0]);
                double fyp = f(x + h, yp);
                y += (h / 24) * (9 * fyp + 19 * fValues[3] - 5 * fValues[2] + fValues[1]);
                x += h;
                //shift fvalues to left and calculate new fvalue at the end
                for (int i = 0; i < 3; i++)
                {
                    fValues[i] = fValues[i + 1];
                }
                fValues[3] = f(x, y);
                index++;
                //dont print yp and fyp for the last step if it exceed xupper
                if (comparegreaterthan(x+h,xupper))
                {
                    PrintRow(new object[] { index, x, y, "-", yp, fyp }, widths);
                    //Console.WriteLine($"{index}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(fValues[3], 4)}\t-\t-");
                    break;
                }
                PrintRow(new object[] { index, x, y, fValues[3], yp, fyp }, widths);
                //Console.WriteLine($"{index}\t{Math.Round(x, 4)}\t{Math.Round(y, 4)}\t{Math.Round(fValues[3], 4)}\t{Math.Round(yp, 4)}\t{Math.Round(fyp, 4)}");
            }
            while (comparelessthan_or_equal(x + h, xupper));
            return y;
        }
        struct week14Data
        {
            public Func<double, double, double> f;
            public double Xparam_Q1_1; //x
            public double Y_Q1; // = f(x)
            public double Xparam_Q1_2; // find f(x)
            public double exact_Q1; // exact value of f(X)
            public double h_Q1; // step size for Q1

            public double Xparam_lower_Q2; //lower limit of x
            public double Xparam_upper_Q2; //upper limit of x

            public double Xparam_Q2; //x value to find f(x) in Q2
            public double Y_Q2; // = f(x) in Q2
            public double h_Q2; // step size for Q2
            public double exact_Q2; // exact value of f(X) in Q2

            public string strfunc;

            public string hintY_1;
            public string hintY_2;
            public string hintY_3;

            public string hint_ET_1;
            public string hint_ET_2;
            public string hint_ET_3;



        }

        static week14Data readweek14data(string path, string id)
        {
            week14Data data = new week14Data();
            readed = false;
            using (StreamReader sr = new StreamReader(path))
            {
                while (!sr.EndOfStream)
                {
                    string line = sr.ReadLine();
                    if (line.Contains(id))
                    {
                        readed = true;
                        //f(x,y) = y {+/-} x^2 {+/-} ax {+/-} b {+/-} ce^(2x) if(c == 0) //last part empty

                        string[] oparator = sr.ReadLine().Trim().Split(',');

                        sr.ReadLine(); //skip y
                        sr.ReadLine(); //skip x^ 2

                        double a = double.Parse(sr.ReadLine().Trim().Replace("x",""));
                        double b = double.Parse(sr.ReadLine().Trim().Replace(".",""));

                        double c = 0;
                        data.strfunc = $"f(x,y) = y {oparator[0]} x^2 {oparator[1]} {a}x {oparator[2]} {b}";
                        string exp = sr.ReadLine();
                        double[] additiondata1 = new double[3];
                        if (exp.Contains("e"))
                        {
                            c = double.Parse(exp.Trim().Replace("e", ""));
                            data.strfunc += $" {oparator[3]} {c}e^(2x)";
                            sr.ReadLine(); //skip 2x
                            additiondata1 = sr.ReadLine().Trim().Split(',').Select(x => double.Parse(x)).ToArray();

                        }
                        else
                        {
                            additiondata1 = exp.Trim().Split(',').Select(x => double.Parse(x.Trim())).ToArray();
                        }

                        data.Xparam_Q1_1 = additiondata1[0];
                        data.Y_Q1 = additiondata1[1];
                        data.Xparam_Q1_2 = additiondata1[2];

                        data.exact_Q1 = double.Parse(sr.ReadLine().Trim());
                        data.h_Q1 = double.Parse(sr.ReadLine().Trim());

                        string[] additiondata2 = new string[5];
                        additiondata2 = sr.ReadLine().Trim().Split(',').Select(x => x.Trim()).ToArray();
                        data.Xparam_lower_Q2 = double.Parse(additiondata2[0]);
                        data.Xparam_upper_Q2 = double.Parse(additiondata2[1]);
                        data.Xparam_Q2 = double.Parse(additiondata2[2]);
                        data.Y_Q2 = double.Parse(additiondata2[3]);
                        data.h_Q2 = double.Parse(additiondata2[4]);
                        data.exact_Q2 = double.Parse(sr.ReadLine().Trim());

                        //read 3 hint each line is f(x), ET
                        string[] hint1 = new string[2];
                        hint1 = sr.ReadLine().Trim().Split(',');
                        data.hintY_1 = hint1[0].Trim();
                        data.hint_ET_1 = hint1[1].Trim();

                        string[] hint2 = new string[2];
                        hint2 = sr.ReadLine().Trim().Split(',');
                        data.hintY_2 = hint2[0].Trim();
                        data.hint_ET_2 = hint2[1].Trim();

                        string[] hint3 = new string[2];
                        hint3 = sr.ReadLine().Trim().Split(',');
                        data.hintY_3 = hint3[0].Trim();
                        data.hint_ET_3 = hint3[1].Trim();



                        //besmart add "1" to each opparator to determine if it's + or - and then convert to double and multiply it to a,b,c
                        double[] opp = new double[4];
                        for(int i = 0; i < oparator.Length; i++)
                        {
                            oparator[i] += "1";
                            opp[i] = double.Parse(oparator[i]);
                        }

                        if(oparator.Length == 3)
                        {
                            opp[3] = 1;
                        }

                        data.f = (x, y) => (y) + (opp[0] * Math.Pow(x, 2)) + (opp[1] * a * x) + (opp[2] * b) + (opp[3] * c * Math.Exp(2*x));


                        break;
                    }
                }
            }
            return data;
        }

        static void Main(string[] args)
        {
            string path = @"C:\Users\Windows 11\Downloads\Tutorial14_Parsed.txt";

            while (true)
            {
                


                string id;
                Console.Write("Enter you iD: ");
                id = Console.ReadLine();
                week14Data data = readweek14data(path, id);
                if (!readed)
                {
                    Console.WriteLine("ID not found, please try again.");
                    continue;
                }
                for (int i = 0; i < 1000; i++)
                {
                    Console.WriteLine();
                }
                Console.WriteLine($"Student ID : {id}");


                printline();
                Console.WriteLine("Q1");
                Console.WriteLine($"f(x,y) = {data.strfunc}");
                Console.WriteLine($"h = {data.h_Q1}");
                double q1ans = RungeKutta(data.Xparam_Q1_1, data.Y_Q1, data.h_Q1, data.f, data.Xparam_Q1_2);
                Console.WriteLine();
                Console.WriteLine($"f({data.Xparam_Q1_2}) = {Math.Round(q1ans,4)}");
                Console.WriteLine($"ET = {Math.Round(EA(data.exact_Q1, q1ans),4)}%");
                Console.WriteLine($"Et manual =  {Math.Round(EA(data.exact_Q1, Math.Round(q1ans, 4)),4)}%");
                Console.WriteLine();
                Console.WriteLine($"Hint: f({data.hintY_1}) = {data.hint_ET_1}%");
                Console.WriteLine();

                printline();
                Console.WriteLine("Q2");
                double q2ans = adamsbashforth4step(data.Xparam_Q1_1, data.Y_Q1, data.h_Q2, data.f,data.Xparam_lower_Q2, data.Xparam_upper_Q2);
                Console.WriteLine();
                Console.WriteLine($"f({data.Xparam_upper_Q2}) = {Math.Round(q2ans, 4)}");
                Console.WriteLine($"ET = {Math.Round(EA(data.exact_Q2, q2ans), 4)}%");
                Console.WriteLine($"Et manual =  {Math.Round(EA(data.exact_Q2, Math.Round(q2ans, 4)),4)}%");
                Console.WriteLine();
                Console.WriteLine($"Hint: f({data.hintY_2}) = {data.hint_ET_2}%");
                Console.WriteLine();

                printline();
                Console.WriteLine("Q3");
                double q3ans = Predictor_Corrector_Methods(data.Xparam_Q1_1, data.Y_Q1, data.h_Q2, data.f, data.Xparam_lower_Q2, data.Xparam_upper_Q2);
                Console.WriteLine();
                Console.WriteLine($"f({data.Xparam_upper_Q2}) = {Math.Round(q3ans, 4)}");
                Console.WriteLine($"ET = {Math.Round(EA(data.exact_Q2, q3ans), 4)}%");
                Console.WriteLine($"Et manual =  {Math.Round(EA(data.exact_Q2, Math.Round(q3ans, 4)),4)}%");
                Console.WriteLine();
                Console.WriteLine($"Hint: f({data.hintY_3}) = {data.hint_ET_3}%");
                Console.WriteLine();


            }
        }

    }
}


