using tyuiu.cources.programming.interfaces.Sprint6;
using System;
using System.IO;
using System.Linq;

namespace Tyuiu.KidanovaMA.Sprint6.Task6.V23.Lib
{
    public class DataService : ISprint6Task6V23
    {
        public string CollectTextFromFile(string path)
        {
            if (!File.Exists(path))
            {
                return "";
            }

            string text = File.ReadAllText(path);
            string[] words = text.Split(new[] { ' ', '\n', '\r', '\t', ',', '.', '!', '?', ';', ':' }, StringSplitOptions.RemoveEmptyEntries);
            var filtered = words.Where(w => w.ToLower().Contains("s"));
            return string.Join(" ", filtered);
        }
    }
}