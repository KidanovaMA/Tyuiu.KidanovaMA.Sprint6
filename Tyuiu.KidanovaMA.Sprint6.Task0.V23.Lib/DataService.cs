using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KidanovaMA.Sprint6.Task0.V23.Lib
{
    public class DataService : ISprint6Task0V23
    {
        public double Calculate(int x)
        {
            double res = Math.Log((double)(x + 1) / (x + 2));
            return Math.Round(res, 3);
        }
    }
}