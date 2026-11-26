using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mathhhh
{
    internal class temp
    {
        static string base10string(double input)
        {
            string str = string.Empty;
            if (input.ToString().Contains("E") || input.ToString().Contains("e"))
            {
                str = input.ToString("0.###E+0", CultureInfo.InvariantCulture).Replace("E-", "x10^-").Replace("E+", "x10^");
            }
            else
            {
                str = Math.Round(input, 4).ToString();

            }
            return str;
        }
        static double f(double x)
        {
            return Math.Cos(x) / (x + 4);
        }
        static bool IsSameSymbol(double x, double y)
        {
            if ((f(x) * f(y) >= 0))
            {
                return true;
            }
            return false;
        }
        static double Derivative(Func<double, double> f, double x)
        {
            double h = 1e-6;
            return (f(x + h) - f(x)) / h;
        }

        static void sec(double s1, double s2)
        {
            double f1 = f(s1);
            double f2 = f(s2);
            Console.WriteLine("1.1");
            Console.WriteLine("First start: " + s1 + " | f(x): " + f1);
            Console.WriteLine("Second start: " + s2 + " | f(x): " + f2);

            double x0, x1;

            if (Math.Abs(f1) < Math.Abs(f2))
            {
                x1 = s1;
                x0 = s2;
            }
            else
            {
                x1 = s2;
                x0 = s1;
            }

            Console.WriteLine("X0: " + x0 + " and X1: " + x1 + "\n");

            Console.WriteLine("i = 0| X0 = " + x0 + " | f(X0) = " + Math.Round(f(x0), 4) + " | Ea = ...\n");
            Console.WriteLine("i = 1| X1 = " + x1 + " | f(X1) = " + Math.Round(f(x1), 4) + " | Ea = ...\n");

            double Xnext = x1 - ((f(x1) * (x0 - x1)) / (f(x0) - f(x1)));
            double Xold = x1;

            int i = 2;
            while (true)
            {

                double Xtemp = Xnext - ((f(Xnext) * (Xold - Xnext)) / (f(Xold) - f(Xnext)));
                double Ea = (Math.Abs(((Xnext - Xold) / Xnext)));
                Console.WriteLine("i = " + i + "| X" + i + " = " + Math.Round(Xnext, 4) + " | f(" + Math.Round(Xnext, 4) + ") = " + Math.Round(f(Xnext), 4) + " | Ea = " + Math.Round(Ea * 100, 4));
                Xold = Xnext;
                Xnext = Xtemp;
                i++;
                Console.ReadLine();
            }
        }

        static void newton(double s)
        {


            Console.WriteLine("i = 0| X0 = " + s + " | Ea = ... f(" + s + ") = " + Math.Round(f(s), 4) + " f'({x}) = " + Math.Round(Derivative(f, s), 4));
            Console.WriteLine();

            double x = s;
            double xnext, xold;
            xnext = x - (f(x) / Derivative(f, x));
            xold = x;
            int i = 1;
            while (true)
            {
                double xtemp = xnext - (f(xnext) / Derivative(f, xnext));
                double Ea = (Math.Abs(((xnext - xold) / xnext)));
                Console.WriteLine("i = " + i + "| X = " + Math.Round(xnext, 5) + " | Ea = " + Math.Round(Ea * 100, 5) + " f(" + Math.Round(xnext, 5) + ") = " + Math.Round(f(xnext), 5) + " f'(" + Math.Round(xnext, 5) + ") = " + Math.Round(Derivative(f, xnext), 5));


                xold = xnext;
                xnext = xtemp;
                i++;
                Console.ReadLine();
            }
        }

        static int getindex(double[] x, double pred, int deg)
        {
            int start = 0;
            for (int i = 0; i < x.Length; i++)
            {
                if (i == x.Length - 1)
                {
                    start = i;
                    break;
                }

                if (x[i] < pred && x[i + 1] >= pred)
                {
                    start = i;
                    break;
                }
            }
            int need = deg + 1;
            int left = x.Length - start;
            if (left < need)
            {
                start -= (need - left);
            }
            return start;

        }

        static int GetInterval(double[] x, double pred)
        {
            int n = x.Length - 1;

            // Clamp to valid range
            if (pred <= x[0]) return 0;
            if (pred >= x[n]) return n - 1;

            for (int i = 0; i < n; i++)
            {
                if (pred >= x[i] && pred <= x[i + 1])
                    return i;
            }

            // Should never happen
            return n - 1;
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

        static double EA(double n, double o)
        {
            return Math.Abs((n - o) / n) * 100;
        }

        static void input(out double[] data)
        {
            string input = Console.ReadLine();
            if (input.Contains("|"))
            {
                data = input.Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
            }
            else
            {
                data = input.Split(' ').Select(s => double.Parse(s)).ToArray();
            }
        }

        static void output(double[] data)
        {
            for (int i = 0; i < data.Length; i++)
            {
                string datastr = Math.Round(data[i], 4).ToString();
                if (datastr.Length == 1)
                {
                    datastr += ".00";
                }
                datastr += " | ";
                Console.Write(datastr);
            }
            Console.WriteLine();
        }

        static double Coeffnewtonpoly(double[] x, double[] y, int index, int degrees)
        {
            if (degrees == 0)
            {
                return y[index];
            }
            else
            {
                return (Coeffnewtonpoly(x, y, index + 1, degrees - 1) - Coeffnewtonpoly(x, y, index, degrees - 1)) / (x[index + degrees] - x[index]);
            }
        }

        static void printnewtonpolytable(double[] x, double[] y, int degress, double predict)
        {
            //int todo = degress + 1;
            int index = getindex(x, predict, degress);
            try
            {

                Console.Write("i\tXi\tf(Xi)");
                for (int i = 0; i < degress; i++)
                {
                    Console.Write($"\tDegress{i + 1}");
                }
                Console.WriteLine();
                for (int i = index; i < index + degress + 1; i++)
                {
                    Console.Write($"{i}\t{x[i]}\t{y[i]}\t");
                    int validDegrees = degress - (i - index);
                    for (int j = 0; j < degress; j++)
                    {
                        if (j < validDegrees)
                        {
                            Console.Write($"{Math.Round(Coeffnewtonpoly(x, y, i, j + 1), 4)}\t\t");
                        }
                        else
                        {
                            Console.Write("\t\t");
                        }
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
            catch { }//index out of bound lazy fix last line didnt use anyway
            Console.WriteLine();

            double[] a = new double[degress + 1];
            for (int i = 0; i < degress + 1; i++)
            {
                a[i] = Coeffnewtonpoly(x, y, index, i);
            }

            double ans = 0;
            for (int i = 0; i < degress + 1; i++)
            {
                double temp = a[i];
                if (i != 0)
                {
                    Console.Write(" + ");
                }
                Console.Write($"{a[i]}");
                for (int j = 0; j < i; j++)
                {
                    temp *= (predict - x[index + j]);
                    Console.Write($"( X - {x[index + j]})");
                }
                ans += temp;
                //Console.Write(" + ");
            }
            Console.WriteLine();

            Console.WriteLine($"f({predict}) ~~~ f3({predict}) = {ans}");
            printline();
        }

        static double newtonpoly(double X, double[] data, double[] coeff, int deg)
        {
            //coeff and X.lenght = deg + 1
            //calculate coeff by loop i < deg+1 dp: coeff(startindex, i deg)
            double ans = 0;
            for (int i = 0; i < deg + 1; i++)
            {
                double temp = coeff[i];

                for (int j = 0; j < i; j++)
                {
                    temp *= (X - data[j]);
                }
                ans += temp;
            }

            return ans;

        }

        static void printLagrange(double[] x, double[] y, double predict, int deg)
        {
            int index = getindex(x, predict, deg);
            double[] L = new double[deg + 1];
            double ans = 0;
            string a = "";
            for (int i = 0; i <= deg; i++)
            {
                string u = "";
                string d = "";
                string[] strl = new string[deg + 1];
                double up, down;
                up = 1;
                down = 1;
                for (int j = 0; j <= deg; j++)
                {
                    if (j == i)
                    {
                        continue;
                    }
                    up *= (predict - x[j + index]);
                    u += ($"(x - {x[j + index]})");
                    down *= (x[i + index] - x[j + index]);
                    d += ($"({x[i + index]} - {x[j + index]})");
                }
                L[i] = up / down;
                Console.WriteLine($"L{i} = {u} / {d}");
                strl[i] = $"({u} / {d})";
                //Console.WriteLine($"L{predict} = {L[i]}") ;
                Console.WriteLine($"L{i}({predict}) = {L[i]}");
                Console.WriteLine();
                if (i != 0)
                {
                    a += " + ";
                }
                ans += y[i + index] * L[i];
                a += $"{y[i + index]} * {strl[i]}";
            }
            Console.WriteLine(a);
            Console.WriteLine($"Ans = {ans}");
        }

        static double LinearSpline(double[] x, double[] y, int i, double a)
        {
            if (i < 1 || i >= x.Length)
            {
                throw new IndexOutOfRangeException();
            }

            double m = (y[i] - y[i - 1]) / (x[i] - x[i - 1]);
            return y[i - 1] + m * (a - x[i - 1]);

        }

        struct QuadraticSplineCoefficients
        {
            public double a;
            public double b;
            public double c;
        }

        static QuadraticSplineCoefficients[] GetQuadraticSplineCoefficients(double[] x, double[] y)
        {

            int n = x.Length - 1;
            QuadraticSplineCoefficients[] coef = new QuadraticSplineCoefficients[n];
            double[,] data = new double[3 * n, (3 * n) + 1];
            int index = 0;

            for (int i = 0; i < 2 * n; i += 2)
            {
                int indexoffset = index * 3;
                data[i, 0 + indexoffset] = Math.Pow(x[index], 2);
                data[i, 1 + indexoffset] = x[index];
                data[i, 2 + indexoffset] = 1;

                data[i + 1, 0 + indexoffset] = Math.Pow(x[index + 1], 2);
                data[i + 1, 1 + indexoffset] = x[index + 1];
                data[i + 1, 2 + indexoffset] = 1;


                data[i, 3 * n] = y[index];
                data[i + 1, 3 * n] = y[index + 1];

                index++;
            }

            index = 2 * n;
            for (int i = 0; i < n - 1; i++)
            {
                int connectingindex = i + 1;
                data[index, (i * 3)] = 2 * x[connectingindex];
                data[index, (i * 3) + 1] = 1;

                data[index, ((i + 1) * 3)] = -2 * x[connectingindex];
                data[index, ((i + 1) * 3) + 1] = -1;
                index++;

            }

            data[(3 * n - 1), 0] = 1;

            double[,] ans = Matrix.RREF(data);
            Console.WriteLine("Augmented Matrix in RREF form:");
            Console.WriteLine(Matrix.Tostring(ans, 4));

            index = 0;
            for (int i = 0; i < n * 3; i += 3)
            {
                coef[index].a = ans[i, (n * 3)];
                coef[index].b = ans[i + 1, (n * 3)];
                coef[index].c = ans[i + 2, (n * 3)];
                index++;
            }
            //print f0(x) -> fn(x) with rounding
            for (int i = 0; i < n; i++)
            {
                Console.WriteLine($"S{i + 1}(x) = {Math.Round(coef[i].a, 4)}x^2 + {Math.Round(coef[i].b, 4)}x + {Math.Round(coef[i].c, 4)} , {x[i]} <= X <= {x[i + 1]}");
            }
            return coef;
        }

        static double QuadraticSplineGeneral(QuadraticSplineCoefficients coef, double x)
        {

            return (coef.a * Math.Pow(x, 2)) + (coef.b * x) + coef.c;
        }

        static (double ymin, double ymax) GetSplineYRangeExact(double[] x, QuadraticSplineCoefficients[] coef)
        {
            double ymin = double.PositiveInfinity;
            double ymax = double.NegativeInfinity;

            for (int i = 0; i < coef.Length; i++)
            {
                double x0 = x[i];
                double x1 = x[i + 1];
                var c = coef[i];

                // endpoints
                double y0 = c.a * x0 * x0 + c.b * x0 + c.c;
                double y1 = c.a * x1 * x1 + c.b * x1 + c.c;

                ymin = Math.Min(ymin, Math.Min(y0, y1));
                ymax = Math.Max(ymax, Math.Max(y0, y1));

                // vertex
                if (Math.Abs(c.a) > 1e-12)
                {
                    double xv = -c.b / (2 * c.a);
                    if (xv >= x0 && xv <= x1)
                    {
                        double yv = c.a * xv * xv + c.b * xv + c.c;
                        ymin = Math.Min(ymin, yv);
                        ymax = Math.Max(ymax, yv);
                    }
                }
            }

            return (ymin, ymax);
        }

        static double f1(double x, week9work data, int question)
        {
            string functype = "";
            double a, b;
            double param, c, d, e;
            if (question == 1)
            {
                functype = data.functype1;
                a = data.a1;
                b = data.b1;
                param = data.param1;
                c = data.c1;
                d = data.d1;
                e = data.e1;
            }
            else
            {
                functype = data.functype2;
                a = data.a2;
                b = data.b2;
                param = data.param2;
                c = data.c2;
                d = data.d2;
                e = data.e2;
            }

            double func;
            if (functype == "sin")
            {
                func = Math.Sin(param * x);
                //Console.WriteLine("got sin");
            }
            else
            {
                func = Math.Cos(param * x);
                //Console.WriteLine("got cos");
            }

            //Console.WriteLine("debug////");
            //Console.WriteLine(func);
            //Console.WriteLine(x);
            //Console.WriteLine(c);
            //Console.WriteLine(d);
            //Console.WriteLine(e);
            //Console.WriteLine("///////////");

            return (func + c) / ((d * x) + e);
        }

        struct week9work
        {
            //question 1
            public double n1;
            public double exact1;
            public double a1;
            public double b1;
            public string functype1;
            public double param1;
            public double c1;
            public double d1;
            public double e1;
            //question 2 same as question 1
            public double n2;
            public double exact2;
            public double a2;
            public double b2;
            public string functype2;
            public double param2;
            public double c2;
            public double d2;
            public double e2;
            //question 3
            public double a3;
            public double b3;
            public double n3;
            public double exact3;
            public double[] x3_1;
            public double[] y3_1;
            public double[] x3_2;
            public double[] y3_2;
        }
        static week9work Readfile(string path, string studentID)
        {
            week9work data = new week9work();
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line.Contains(studentID))
                    {
                        //Q1
                        data.n1 = double.Parse(sr.ReadLine().Trim());
                        data.exact1 = double.Parse(sr.ReadLine().Trim());
                        data.a1 = double.Parse(sr.ReadLine().Trim());
                        data.b1 = double.Parse(sr.ReadLine().Trim());

                        string functypeinput1 = sr.ReadLine().Trim();
                        if (functypeinput1.StartsWith("sin"))
                        {
                            data.functype1 = "sin";
                            data.param1 = double.Parse(functypeinput1.Substring(3, functypeinput1.Length - 4));
                        }
                        else
                        {
                            data.functype1 = "cos";
                            data.param1 = double.Parse(functypeinput1.Substring(3, functypeinput1.Length - 4));
                        }


                        data.c1 = double.Parse(sr.ReadLine().Trim());
                        data.d1 = double.Parse(sr.ReadLine().Trim().Replace("x", ""));
                        data.e1 = double.Parse(sr.ReadLine().Trim());

                        //Q2
                        data.n2 = double.Parse(sr.ReadLine().Trim());
                        data.exact2 = double.Parse(sr.ReadLine().Trim());
                        data.a2 = double.Parse(sr.ReadLine().Trim());
                        data.b2 = double.Parse(sr.ReadLine().Trim());

                        string functypeinput2 = sr.ReadLine().Trim();
                        if (functypeinput2.StartsWith("sin"))
                        {
                            data.functype2 = "sin";
                            data.param2 = double.Parse(functypeinput2.Substring(3, functypeinput2.Length - 4));
                        }
                        else
                        {
                            data.functype2 = "cos";
                            data.param2 = double.Parse(functypeinput2.Substring(3, functypeinput2.Length - 4));
                        }

                        data.c2 = double.Parse(sr.ReadLine().Trim());
                        data.d2 = double.Parse(sr.ReadLine().Trim().Replace("x", ""));
                        data.e2 = double.Parse(sr.ReadLine().Trim());

                        //Q3
                        data.a3 = double.Parse(sr.ReadLine().Trim());
                        data.b3 = double.Parse(sr.ReadLine().Trim());
                        data.n3 = double.Parse(sr.ReadLine().Trim());
                        data.exact3 = double.Parse(sr.ReadLine().Trim());

                        data.x3_1 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        data.y3_1 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        data.x3_2 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        data.y3_2 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        break;
                    }
                }
            }

            return data;
        }

        static (double maxY, double minY) GetMaxMin(Func<double, double> f, double minX, double maxX, int n)
        {
            double h = (maxX - minX) / n;

            double maxY = double.MinValue;
            double minY = double.MaxValue;

            for (int i = 0; i <= n; i++)
            {
                double x = minX + i * h;
                double y = f(x);

                if (y > maxY) maxY = y;
                if (y < minY) minY = y;
            }

            return (maxY, minY);
        }

        static int IndexOf(double[] data, double find)
        {
            double eps = 1e-9;
            for (int i = 0; i < data.Length; i++)
            {
                if (Math.Abs(data[i] - find) < eps)
                    return i;
            }
            return -1;
        }

        static double ff1(double x, double a, double b, int version)
        {
            if (version == 1)
            {
                return a / (Math.Exp(x) + b);
            }
            else
            {
                return a * Math.Exp(b - x);
            }
        }

        static double ff2(double x, double a, double b, int version)
        {
            if (version == 1)
            {
                return a / Math.Sqrt(b - x);
            }
            else
            {
                return a * Math.Sqrt(b - x);
            }
        }
        static double func(double x, double a1, double b1, double a2, double b2, int version1, int version2)
        {
            return ff1(x, a1, b1, version1) + ff2(x, a2, b2, version2);
        }

        struct Tutorial11
        {
            //f(x)
            public int haft1version;
            public int haft2version;
            public double lower;
            public double upper;
            public double a1;
            public double b1;
            public double a2;
            public double b2;


            public double N3;

            public double a4;
            public double b4;
            public double N4;
            public double exact4;


            public double[] X;
            public double[] Y;
        }

        static Tutorial11 ReadTutorial11File(string path, string studentID)
        {
            Tutorial11 data = new Tutorial11();
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    if (line.Contains(studentID))
                    {
                        sr.ReadLine(); //skip =
                        data.lower = double.Parse(sr.ReadLine().Trim());
                        data.upper = double.Parse(sr.ReadLine().Trim());
                        sr.ReadLine(); //skip +

                        string haft1 = sr.ReadLine().Trim();
                        if (haft1.Contains("e"))
                        {
                            data.haft1version = 2;
                            data.haft2version = 1;
                            //remove e from haft1 to get a
                            data.a1 = double.Parse(haft1.Replace("e", ""));
                            sr.ReadLine(); //skip (
                            sr.ReadLine(); //skip )
                            sr.ReadLine(); //skip -
                            data.b1 = double.Parse(sr.ReadLine().Trim());
                            sr.ReadLine(); //skip x
                        }
                        else
                        {
                            data.haft1version = 1;
                            data.haft2version = 2;
                            data.a1 = double.Parse(haft1);
                            sr.ReadLine(); //skip +
                            sr.ReadLine(); //skip ex
                            data.b1 = double.Parse(sr.ReadLine().Trim());

                        }
                        data.a2 = double.Parse(sr.ReadLine().Trim());
                        sr.ReadLine(); //skip -
                        data.b2 = double.Parse(sr.ReadLine().Trim());

                        sr.ReadLine(); //skip x
                        sr.ReadLine(); //skip x

                        data.N3 = double.Parse(sr.ReadLine().Trim());
                        data.a4 = double.Parse(sr.ReadLine().Trim());
                        data.b4 = double.Parse(sr.ReadLine().Trim());
                        data.N4 = double.Parse(sr.ReadLine().Trim());
                        data.exact4 = double.Parse(sr.ReadLine().Trim());

                        double[] tempX1, tempX2, tempY1, tempY2;
                        tempX1 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        tempY1 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        tempX2 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        tempY2 = sr.ReadLine().Trim().Split(new string[] { "|" }, StringSplitOptions.None).Select(s => double.Parse(s)).ToArray();
                        data.X = new double[tempX1.Length + tempX2.Length];
                        data.Y = new double[tempY1.Length + tempY2.Length];
                        //output(tempX1);
                        //output(tempY1);
                        //output(tempX2);
                        //output(tempY2);

                        for (int i = 0; i < tempX1.Length; i++)
                        {
                            data.X[i] = tempX1[i];
                            data.Y[i] = tempY1[i];
                        }
                        for (int i = 0; i < tempX2.Length; i++)
                        {
                            data.X[i + tempX1.Length] = tempX2[i];
                            data.Y[i + tempY1.Length] = tempY2[i];
                        }


                        break;
                    }
                }
            }
            return data;
        }

        static double tempfunc(double x)
        {
            return (Math.Cos(3 * x) + 17) / ((3 * x) + 15);
        }
    }
}
