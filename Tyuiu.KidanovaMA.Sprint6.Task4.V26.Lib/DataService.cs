using tyuiu.cources.programming.interfaces.Sprint6;
using System;

namespace Tyuiu.KidanovaMA.Sprint6.Task4.V26.Lib
{
    public class DataService : ISprint6Task4V26
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 0.5;

                if (denominator == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double res = 5 - 3 * x + (1 + Math.Sin(x)) / denominator;
                    valueArray[count] = Math.Round(res, 2);
                }

                count++;
            }

            return valueArray;
        }
    }
}