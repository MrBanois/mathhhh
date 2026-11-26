
namespace mathhhh
{
    using ScottPlot;
    using System;
    using System.Data;
    using System.Diagnostics;
    using System.Linq;

    

    abstract internal class Regression
    {
        protected double[] x, y;
        protected Plot getplot(string name)
        {
            var plt = new Plot();

            var pts = plt.Add.Scatter(x, y);
            pts.LineWidth = 0;
            pts.MarkerSize = 6;
            double xmin = x.Min();
            double xmax = x.Max();

            var line = plt.Add.Function(getdata);
            plt.Axes.SetLimits(xmin / 2, xmax + (xmax / 2), y.Min() / 2, y.Max() + (y.Max() / 2));

            plt.Title(name + " Regression");
            plt.XLabel("x");
            plt.YLabel("y");

            return plt;
        }
        public double a, b, r, r2;
        abstract public double getdata(double x);
        abstract public double[] getdata(double[] x);
        abstract public void fit(double[] X, double[] Y);
        abstract public void Plotgraph(string path, bool openfile);

    }

    class LinearRegression : Regression
    {
        public override double getdata(double x)
        {

            return a + b * x;
        }

        public override double[] getdata(double[] X)
        {
            double[] y = new double[X.Length];
            for (int i = 0; i < X.Length; i++)
            {
                y[i] = a + b* x[i];
            }
            return y;
        }
        override public void fit(double[] X, double[] Y)
        {
            x = X;
            y = Y;
            int n = X.Length;
            double sumX = X.Sum();
            double sumY = Y.Sum();
            double AvgX = sumX / n;
            double AvgY = sumY / n;
            double[] XY = new double[n];
            double[] XX = new double[n];
            for (int i = 0; i < n; i++)
            {
                XY[i] = X[i] * Y[i];
                XX[i] = X[i] * X[i];
            }
            double sumXY = XY.Sum();
            double sumXX = XX.Sum();
            double AvgXY = sumXY / n;
            double AvgXX = sumXX / n;
            
            double[] XsubAvgX = new double[n];
            double[] YsubAvgY = new double[n];
            double[] XsubAvgX2 = new double[n];
            double[] YsubAvgY2 = new double[n];
            double[] XYsub = new double[n];

            for (int i = 0; i < n; i++)
            {
                XsubAvgX[i] = X[i] - AvgX;
                YsubAvgY[i] = Y[i] - AvgY;
                XsubAvgX2[i] = XsubAvgX[i] * XsubAvgX[i];
                YsubAvgY2[i] = YsubAvgY[i] * YsubAvgY[i];
                XYsub[i] = XsubAvgX[i] * YsubAvgY[i];
            }

            b = (AvgXY - (AvgX * AvgY)) / (AvgXX - (AvgX * AvgX));
            a = ((AvgXX * AvgY) - (AvgX * AvgXY)) / (AvgXX - (AvgX * AvgX));
            r = XYsub.Sum() / Math.Sqrt(XsubAvgX2.Sum() * YsubAvgY2.Sum());
            r2 = r * r;

            XX = null;
            XY = null;
            XsubAvgX = null;
            YsubAvgY = null;
            XsubAvgX2 = null;
            YsubAvgY2 = null;
            XYsub = null;
            GC.Collect();
        }

        override public void Plotgraph(string path, bool openfile)
        {
            var plt = getplot("Linear");

            plt.SavePng(path, 800, 600);
            if (openfile)
            {
                Process.Start("explorer.exe", path);
            }
        }
    }

    class PowerRegression : Regression
    {
        public double alpha;
        public override double getdata(double x)
        {

            return a * Math.Pow(x, b);
        }

        public override double[] getdata(double[] X)
        {
            double[] y = new double[X.Length];
            for (int i = 0; i < X.Length; i++)
            {
                y[i] = getdata(X[i]);
            }
            return y;
        }
        override public void fit(double[] X, double[] Y)
        {
            x = X;
            y = Y;
            int n = x.Length;
            double[] logX = new double[n];
            double[] logY = new double[n];
            for (int i = 0; i < n; i++)
            {
                logX[i] = Math.Log10(X[i]);
                logY[i] = Math.Log10(Y[i]);
            }
            double sumLogX = logX.Sum();
            double sumLogY = logY.Sum();
            double AvgLogX = sumLogX / n;
            double AvgLogY = sumLogY / n;
            double[] logXsubAvgX = new double[n];
            double[] logYsubAvgY = new double[n];
            double[] logXsubAvgX2 = new double[n];
            double[] logYsubAvgY2 = new double[n];
            double[] logXYsub = new double[n];
            for (int i = 0; i < n; i++)
            {
                logXsubAvgX[i] = logX[i] - AvgLogX;
                logYsubAvgY[i] = logY[i] - AvgLogY;
                logXsubAvgX2[i] = logXsubAvgX[i] * logXsubAvgX[i];
                logYsubAvgY2[i] = logYsubAvgY[i] * logYsubAvgY[i];
                logXYsub[i] = logXsubAvgX[i] * logYsubAvgY[i];
            }

            b = logXYsub.Sum() / logXsubAvgX2.Sum();
            alpha = AvgLogY - b * AvgLogX;
            a = Math.Pow(10, alpha);
            r = logXYsub.Sum() / Math.Sqrt(logXsubAvgX2.Sum() * logYsubAvgY2.Sum());
            r2 = r * r;

            logX = null;
            logY = null;
            logXsubAvgX = null;
            logYsubAvgY = null;
            logXsubAvgX2 = null;
            logYsubAvgY2 = null;
            logXYsub = null;
            GC.Collect();
        }

        override public void Plotgraph(string path, bool openfile)
        {

            var plt = getplot("Power");

            plt.SavePng(path, 800, 600);
            if (openfile)
            {
                Process.Start("explorer.exe", path);
            }
        }
    }

    class ExponentialRegression : Regression
    {
        public double alpha;
        public override double getdata(double x)
        {

            return a * Math.Exp(b * x);
        }

        public override double[] getdata(double[] X)
        {
            double[] y = new double[X.Length];
            for (int i = 0; i < X.Length; i++)
            {
                y[i] = getdata(X[i]);
            }
            return y;
        }
        override public void fit(double[] X, double[] Y)
        {
            x = X;
            y = Y;
            int n = x.Length;
            double[] logY = new double[n];
            for (int i = 0; i < n; i++)
            {
                logY[i] = Math.Log(Y[i]);
            }
            double sumX = X.Sum();
            double AvgX = sumX / n;
            double sumLogY = logY.Sum();
            double AvgLogY = sumLogY / n;
            double[] XsubAvgX = new double[n];
            double[] logYsubAvgY = new double[n];
            double[] XsubAvgX2 = new double[n];
            double[] logYsubAvgY2 = new double[n];
            double[] logXYsub = new double[n];
            for (int i = 0; i < n; i++)
            {
                XsubAvgX[i] = X[i] - AvgX;
                logYsubAvgY[i] = logY[i] - AvgLogY;
                XsubAvgX2[i] = XsubAvgX[i] * XsubAvgX[i];
                logYsubAvgY2[i] = logYsubAvgY[i] * logYsubAvgY[i];
                logXYsub[i] = XsubAvgX[i] * logYsubAvgY[i];
            } 

            b = logXYsub.Sum() / XsubAvgX2.Sum();
            alpha = AvgLogY - b * AvgX;
            a = Math.Exp(alpha);
            r = logXYsub.Sum() / Math.Sqrt(XsubAvgX2.Sum() * logYsubAvgY2.Sum());
            r2 = r * r;

            logY = null;
            XsubAvgX = null;
            logYsubAvgY = null;
            XsubAvgX2 = null;
            logYsubAvgY2 = null;
            logXYsub = null;
            GC.Collect();
        }

        override public void Plotgraph(string path, bool openfile)
        {
            var plt = getplot("Exponential");

            plt.SavePng(path, 800, 600);
            if (openfile)
            {
                Process.Start("explorer.exe", path);
            }
        }
    }
}
