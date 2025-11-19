using Tyuiu.CybenkoEA.Sprint3.Task1.V1.Lib;
namespace Tyuiu.CybenkoEA.Sprint3.Task1.V1.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            int st = 1;
            int end = 7;
            double wait = 5.311;
            double res = ds.GetMultiplySeries(st, end);
            Assert.AreEqual(wait, res);
        }
    }
}
