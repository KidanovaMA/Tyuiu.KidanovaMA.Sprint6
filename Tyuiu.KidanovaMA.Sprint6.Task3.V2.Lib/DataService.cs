using tyuiu.cources.programming.interfaces.Sprint6;
using System;

namespace Tyuiu.KidanovaMA.Sprint6.Task3.V2.Lib
{
    public class DataService : ISprint6Task3V2
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            int[,] result = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    result[i, j] = matrix[i, j];
                }
            }

            for (int j = 0; j < cols; j++)
            {
                if (result[0, j] % 2 == 0)
                {
                    result[0, j] = 0;
                }
            }

            return result;
        }
    }
}