using System;
using tyuiu.cources.programming.interfaces.Sprint3;

namespace Tyuiu.ShatalovAE.Sprint3.Task7.V16.Lib
{
    public class DataService : ISprint3Task7V16
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = (stopValue - startValue) + 1;
            double[] valueArray = new double[len];
            int count = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                if (x - 0.4 == 0)
                {
                    valueArray[count] = 0;
                }
                else
                {
                    double y = (Math.Cos(x) / (x - 0.4)) + Math.Sin(x) * 8 * x + 2;
                    valueArray[count] = Math.Round(y, 2);
                }
                count++;
            }

            return valueArray;
        }
    }
}
