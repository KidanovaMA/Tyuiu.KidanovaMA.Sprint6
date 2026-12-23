using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;

namespace Tyuiu.KidanovaMA.Sprint6.Task7.V28.Lib
{
    public class DataService : ISprint6Task7V28
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int cols = lines[0].Split(';').Length;
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] values = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = int.Parse(values[j]);
                }
            }

            for (int j = 0; j < cols; j++)
            {
                if (matrix[6, j] != 13)
                {
                    matrix[6, j] = 0;
                }
            }

            return matrix;
        }
    }
}