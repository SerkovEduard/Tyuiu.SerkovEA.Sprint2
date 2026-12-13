using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task0.V10.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task0.V10.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
                        DataService ds = new DataService();
            bool[] res = ds.GetCompareOperations(1305, 475);
            bool[] ans = { false, true, false, true, false, true };
            CollectionAssert.AreEqual(ans, res);
        }
    }
}
