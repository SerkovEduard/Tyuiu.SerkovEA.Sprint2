using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SerkovEA.Sprint2.Task7.V8.Lib
{
    public class DataService : ISprint2Task7V8
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            if (y >= x * x && y <= 4 && y >= 0) return true;
            return false;
        }
    }
}
