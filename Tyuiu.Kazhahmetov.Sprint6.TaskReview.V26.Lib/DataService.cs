using System.Globalization;

namespace Tyuiu.Kazhahmetov.Sprint6.TaskReview.V26.Lib
{
    public class DataService
    {
        public int[,] GetMatrix(int[,] array, int n1, int n2)
        {
            int rows = array.GetUpperBound(0) + 1;
            int cols = array.Length / rows;

            Random rn = new Random();

            int cnt = 0;

            int res = 1;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (cnt % 2 == 1)
                    {
                        array[r, c] = -1 * rn.Next(n1, n2);
                    }
                    else
                    {
                        array[r, c] = rn.Next(n1, n2);
                    }
                    cnt++;
                }
            }

            return array;
        }
        
        public int result(int[,] array, int R, int k, int l)
        {
            int res = 1;
            for (int r = R; r <= R; r++)
            {
                for (int c = k; c <= l; c++)
                {
                    if (c % 2 == 0) 
                    {
                        res = res * array[r, c];
                    }
                }
            }

            return res;
        }
    }
}
