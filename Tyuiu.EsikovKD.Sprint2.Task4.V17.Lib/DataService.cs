using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.EsikovKD.Sprint2.Task4.V17.Lib
{
    public class DataService : ISprint2Task4V17
    {
        public double Calculate(double x, double y)
        {
            double res = x - 22 >= Math.Sqrt(y) ? Math.Pow(6 + 2 / (x * x), y) : y + 12 / (x * x);
            res = Math.Round(res, 3);
            return res;
        }
    }
}
