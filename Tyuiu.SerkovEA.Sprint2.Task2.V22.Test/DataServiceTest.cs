using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task2.V22.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task2.V22.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
                        DataService ds = new DataService();
            Assert.AreEqual(true, ds.CheckDotInShadedArea(4, 7));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(1, 7));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(10, 9));
            Assert.AreEqual(true, ds.CheckDotInShadedArea(7, 12));
        }
    }
}
