using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.BolohovcevaSV.Sprint6.Task3.V23.Lib
{
    public class DataService : ISprint6Task3V23
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (matrix[j, 1] > matrix[j + 1, 1])
                    {
                        int temp = matrix[j, 1];
                        matrix[j, 1] = matrix[j + 1, 1];
                        matrix[j + 1, 1] = temp;
                    }
                }
            }

            return matrix;
        }
    }
}
