using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.EsikovKD.Sprint2.Task6.V10.Lib
{
    public class DataService : ISprint2Task6V10
    {
        public string FindDateOfPreviousDay(int g, int m, int n)
        {
            int prevMonth = m == 1 ? 12 : m - 1;
            int day = n > 1 ? n - 1 : prevMonth switch
            {
                2 => 28,
                4 or 6 or 9 or 11 => 30,
                _ => 31
            };
            int month = n > 1 ? m : prevMonth;
            int year = n == 1 && m == 1 ? g - 1 : g;
            string res = day.ToString("D2") + "." + month.ToString("D2") + "." + year;
            return res;
        }
    }
}