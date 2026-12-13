using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task1.V4.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task1.V4.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
                        DataService ds = new DataService();
            bool[] res = ds.GetLogicOperations(175, 176, 414, 414);
            bool[] ans = { false, false, false, false, true, false };
            CollectionAssert.AreEqual(ans, res);
        }
    }
}
