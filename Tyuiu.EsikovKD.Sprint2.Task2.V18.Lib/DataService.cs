using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.EsikovKD.Sprint2.Task2.V18.Lib
{
    public class DataService : ISprint2Task2V18
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            string[] map =
            {
                "...............",
                "...............",
                "..###......#...",
                "..###......#...",
                "..######...#...",
                ".#######...##..",
                ".#######...##..",
                ".....########..",
                ".....#######...",
                ".....##...##...",
                "..#####...##...",
                "......#........",
                "...............",
                "...............",
                "..............."
            };

            if (x < 1 || x > 15 || y < 1 || y > 15)
            {
                return false;
            }
            bool res = map[y - 1][x - 1] == '#';
            return res;
        }
    }
}