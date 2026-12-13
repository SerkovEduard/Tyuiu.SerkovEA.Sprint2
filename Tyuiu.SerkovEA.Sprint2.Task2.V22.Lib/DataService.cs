using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SerkovEA.Sprint2.Task2.V22.Lib
{
    public class DataService : ISprint2Task2V22
    {
        public bool CheckDotInShadedArea(int x, int y)
        {
            if (x < 2 || x > 13 || y < 3 || y > 14) return false;
            switch (y)
            {
                case 3: return (x >= 2 && x <= 5) || (x >= 9 && x <= 12);
                case 4: return (x >= 2 && x <= 6) || (x >= 8 && x <= 12);
                case 5: return (x >= 2 && x <= 11);
                case 6: return (x >= 2 && x <= 10) || x == 12;
                case 7: return (x >= 2 && x <= 10) || x == 13;
                case 8: return (x >= 2 && x <= 4) || (x >= 6 && x <= 8) || x == 10;
                case 9: return (x >= 2 && x <= 4) || (x >= 6 && x <= 8) || x == 11;
                case 10: return (x >= 2 && x <= 4) || x == 6 || x == 11;
                case 11: return x == 3 || (x >= 5 && x <= 6) || x == 11;
                case 12: return x == 5 || x == 6;
                case 13: return x == 5 || x == 6;
                case 14: return (x >= 3 && x <= 9);
                default: return false;
            }
        }
    }
}
