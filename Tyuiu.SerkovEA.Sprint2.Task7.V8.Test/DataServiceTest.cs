using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task7.V8.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task7.V8.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
                        DataService ds = new DataService();
            Assert.AreEqual(true, ds.CheckDotInShadedArea(1, 2));
            Assert.AreEqual(false, ds.CheckDotInShadedArea(2, 1));
        }
    }
}
