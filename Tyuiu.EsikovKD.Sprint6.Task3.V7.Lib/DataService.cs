using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.EsikovKD.Sprint6.Task3.V7.Lib
{
    public class DataService : ISprint6Task3V7
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            int[,] res = new int[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    res[i, j] = matrix[i, j];
                }
            }
            int sortColumn = 3;
            for (int i = 0; i < rows - 1; i++)
            {
                for (int k = 0; k < rows - i - 1; k++)
                {
                    if (res[k, sortColumn] > res[k + 1, sortColumn])
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            int temp = res[k, j];
                            res[k, j] = res[k + 1, j];
                            res[k + 1, j] = temp;
                        }
                    }
                }
            }
            return res;
        }
    }
}
