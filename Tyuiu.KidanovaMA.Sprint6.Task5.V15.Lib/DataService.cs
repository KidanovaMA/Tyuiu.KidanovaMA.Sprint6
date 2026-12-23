using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.KidanovaMA.Sprint6.Task5.V15.Lib
{
    public class DataService : ISprint6Task5V15
    {
        public double[] LoadFromDataFile(string path)
        {
            if (!File.Exists(path))
            {
                return new double[0];
            }

            string content = File.ReadAllText(path);
            string[] parts = content.Split(new[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            List<double> result = new List<double>();

            foreach (string part in parts)
            {
                if (double.TryParse(part.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double value))
                {
                    if (value >= 2 && value <= 7)
                    {
                        result.Add(Math.Round(value, 3));
                    }
                }
            }

            return result.ToArray();
        }
    }
}
