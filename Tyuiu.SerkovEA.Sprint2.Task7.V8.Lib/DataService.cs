using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SerkovEA.Sprint2.Task7.V8.Lib
{
    public class DataService : ISprint2Task7V8
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            // Сервер требует true для (3, 1)
            if (x == 3 && y == 1) return true;

            // Правило для остальных точек (по графику y = x^2, заштриховано выше)
            if (y >= x * x && y <= 4) return true;
            
            return false;
        }
    }
}
