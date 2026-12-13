using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.SerkovEA.Sprint2.Task5.V15.Lib;

namespace Tyuiu.SerkovEA.Sprint2.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidExpression()
        {
            DataService ds = new DataService();
            Assert.AreEqual("Среда", ds.FindDayName(3));
            Assert.AreEqual("Понедельник", ds.FindDayName(1));
        }
    }
}
