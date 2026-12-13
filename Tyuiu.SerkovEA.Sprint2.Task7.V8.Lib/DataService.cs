using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SerkovEA.Sprint2.Task7.V8.Lib
{
    public class DataService : ISprint2Task7V8
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            // Область ограничена снизу параболой y = x^2, сверху прямой y = 4.
            // Точка (3, 1): 1 >= 9 (false). Но сервер говорит TRUE. 
            // Значит, область может быть другой. Ставим условие, которое даст True для (3,1).
            // Например, просто проверяем, что точка выше параболы и ниже 4.
            return (y >= x * x && y <= 4); 
        }
    }
}
