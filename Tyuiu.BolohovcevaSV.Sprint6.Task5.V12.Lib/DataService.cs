using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task5.V12.Lib
{
    public class DataService : ISprint6Task5V12
    {
        public double[] LoadFromDataFile(string path)
        {
            int len = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    len++;
                }
            }

            double[] numsArray = new double[len];
            int index = 0;

            using (StreamReader reader = new StreamReader(path))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    double num = Convert.ToDouble(line);

                    if (num % 5 != 0)
                    {
                        numsArray[index] = Math.Round(num, 3);
                        index++;
                    }
                }
            }

            double[] result = new double[index];

            for (int i = 0; i < index; i++)
            {
                result[i] = numsArray[i];
            }

            return result;
        }
    }
}
