using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.EsikovKD.Sprint6.Task7.V10.Lib
{
    public class DataService : ISprint6Task7V10
    {
        private int[,] ReadMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<string[]> rows = new List<string[]>();
            foreach (string line in lines)
            {
                if (line.Trim().Length > 0)
                {
                    rows.Add(line.Trim().Split(';'));
                }
            }
            int rowCount = rows.Count;
            int columnCount = 0;
            foreach (string[] row in rows)
            {
                if (row.Length > columnCount)
                {
                    columnCount = row.Length;
                }
            }
            int[,] matrix = new int[rowCount, columnCount];
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < rows[i].Length; j++)
                {
                    matrix[i, j] = int.Parse(rows[i][j].Trim(), CultureInfo.InvariantCulture);
                }
            }
            return matrix;
        }

        public int[,] LoadMatrix(string path)
        {
            int[,] matrix = ReadMatrix(path);
            int rowCount = matrix.GetLength(0);
            int columnCount = matrix.GetLength(1);
            int rowIndex = 4;
            if (rowIndex < rowCount)
            {
                for (int j = 0; j < columnCount; j++)
                {
                    if (matrix[rowIndex, j] >= 5 && matrix[rowIndex, j] <= 10)
                    {
                        matrix[rowIndex, j] = 0;
                    }
                }
            }
            return matrix;
        }

        public int[,] GetMatrix(string path)
        {
            return LoadMatrix(path);
        }
    }
}
