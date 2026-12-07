using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task2.V5.Lib
{
    public class DataService : ISprint6Task2V5
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] valueArray;
            int len = (stopValue - startValue) + 1;
            valueArray = new double[len];
            double y;
            int count = 0;
            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Cos(x) - 2 * x;

                if (denominator == 0)
                {
                    y = 0;
                }
                else
                {
                    y = Math.Round((2.0 * x - 3) / denominator + 5 * x - 6, 2);
                }

                valueArray[count] = y;
                count++;
            }
            return valueArray;
        }
    }
}
