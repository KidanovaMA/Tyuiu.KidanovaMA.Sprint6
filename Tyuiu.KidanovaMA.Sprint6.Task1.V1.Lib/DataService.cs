using tyuiu.cources.programming.interfaces.Sprint6;
using System;

namespace Tyuiu.KidanovaMA.Sprint6.Task1.V1.Lib
{
    public class DataService : ISprint6Task1V1
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = x + 2.5;

                if (denominator == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double res = Math.Cos(2 * x) + Math.Sin(x) / denominator + 2 * x;
                    valueArray[count] = Math.Round(res, 2, MidpointRounding.AwayFromZero);
                }

                count++;
            }

            return valueArray;
        }
    }
}