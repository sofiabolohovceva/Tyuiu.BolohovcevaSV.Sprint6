using System;
using tyuiu.cources.programming.interfaces.Sprint6;


namespace Tyuiu.BolohovcevaSV.Sprint6.Task6.V22.Lib
{
    public class DataService : ISprint6Task6V22
    {
        public string CollectTextFromFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            string result = "";

            foreach (string line in lines)
            {
                string[] words = line.Split(' ');
                result += words[0] + " ";
            }

            return result.Trim();
        }
    }
}
