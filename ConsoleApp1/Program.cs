namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("請輸入體重(公斤)：");
            if (!double.TryParse(Console.ReadLine(), out double weight) || weight <= 0)
            {
                Console.WriteLine("體重輸入無效。");
                return;
            }

            Console.Write("請輸入身高(公分)：");
            if (!double.TryParse(Console.ReadLine(), out double heightCm) || heightCm <= 0)
            {
                Console.WriteLine("身高輸入無效。");
                return;
            }

            double heightM = heightCm / 100.0;
            double bmi = weight / (heightM * heightM);

            Console.WriteLine($"您的BMI為：{bmi:F2}");

            if (bmi < 18.5)
                Console.WriteLine("體重過輕");
            else if (bmi < 24)
                Console.WriteLine("正常範圍");
            else if (bmi < 27)
                Console.WriteLine("過重");
            else if (bmi < 30)
                Console.WriteLine("輕度肥胖");
            else if (bmi < 35)
                Console.WriteLine("中度肥胖");
            else
                Console.WriteLine("重度肥胖");
        }
    }
}
