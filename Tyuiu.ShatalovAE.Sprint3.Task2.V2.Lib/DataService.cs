using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShatalovAE.Sprint3.Task2.V2.Lib
{
    public class DataService : ISprint3Task2V2
    {
        public double GetMultiplySeries(int startValue, int stopValue)
        {
            double multiplySeries = 1;
            int k = startValue;
            do
            {
                multiplySeries *= (Math.Sin(0.1) + k);
                k++;
            } while (k <= stopValue);

            return Math.Round(multiplySeries, 3);
        }
    }
}
