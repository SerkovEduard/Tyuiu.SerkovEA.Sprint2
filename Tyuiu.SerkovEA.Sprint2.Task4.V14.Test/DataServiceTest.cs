using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task4.V14.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task4.V14.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
                        DataService ds = new DataService();
            Assert.AreEqual(3.375, ds.Calculate(1, 3));
        }
    }
}
