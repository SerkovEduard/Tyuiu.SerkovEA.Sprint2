using tyuiu.cources.programming.interfaces.Sprint2;

namespace Tyuiu.SerkovEA.Sprint2.Task0.V10.Lib
{
    public class DataService : ISprint2Task0V10
    {
        public bool[] GetCompareOperations(int x, int y)
        {
            bool[] res = new bool[6];
            res[0] = x == y; // false
            res[1] = x != y; // true
            res[2] = x < y;  // false
            res[3] = x > y;  // true
            res[4] = x <= y; // false
            res[5] = x >= y; // true
            return res;
        }
    }
}
