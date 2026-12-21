using tyuiu.cources.programming.interfaces.Sprint6;
using System;

namespace Tyuiu.KidanovaMA.Sprint6.Task2.V16.Lib
{
    public class DataService : ISprint6Task2V16
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x - 0.4;

                if (denominator == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double res = Math.Cos(x) / denominator + Math.Sin(x) * 8 * x + 2;
                    valueArray[count] = Math.Round(res, 2);
                }

                count++;
            }

            return valueArray;
        }
    }
}