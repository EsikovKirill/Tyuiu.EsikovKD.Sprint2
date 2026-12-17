using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.EsikovKD.Sprint2.Task5.V8.Lib
{
    public class DataService : ISprint2Task5V8
    {
        public string FindDateOfPreviousDay(int m, int n)
        {
            int day = n - 1;
            int month = m;
            if (n == 1)
            {
                month = m - 1;
                switch (month)
                {
                    case 1:
                    case 3:
                    case 5:
                    case 7:
                    case 8:
                    case 10:
                    case 12:
                        day = 31;
                        break;
                    case 4:
                    case 6:
                    case 9:
                    case 11:
                        day = 30;
                        break;
                    case 2:
                        day = 28;
                        break;
                }
            }
            string res = day.ToString("D2") + "." + month.ToString("D2");
            return res;
        }
    }
}