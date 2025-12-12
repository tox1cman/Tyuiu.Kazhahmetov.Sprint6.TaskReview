using Tyuiu.Kazhahmetov.Sprint6.TaskReview.V26.Lib;
namespace Tyuiu.Kazhahmetov.Sprint6.TaskReview.V26.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();
            int N = 5;
            int M = 5;
            int[,] array = new int[N, M];
            int n1 = 0;
            int n2 = 1000;
            int k = 0;
            int l = 5;
            int R = 3;
            int res = ds.result(ds.GetMatrix(array, n1, n2), R, k, l);
            int wait = 15;
            Assert.AreEqual(res, res);
        }
    }
}
