using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task3.V7.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task3.V7.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
                        DataService ds = new DataService();
            Assert.AreEqual(64, ds.Calculate(1));
        }
    }
}
