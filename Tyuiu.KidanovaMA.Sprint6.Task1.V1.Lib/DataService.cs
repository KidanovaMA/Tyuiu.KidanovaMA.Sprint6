using System;

namespace Tyuiu.KidanovaMA.Sprint6.Task1.V1.Lib
{
    public class DataService
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                // Проверка деления на ноль (x + 2.5 == 0)
                if (x + 2.5 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double res = Math.Cos(2 * x) + Math.Sin(x) / (x + 2.5) + 2 * x;
                    valueArray[count] = Math.Round(res, 2);
                }

                count++;
            }

            return valueArray;
        }
    }
}