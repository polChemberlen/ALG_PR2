namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //задание 1
            Console.WriteLine("Задание 1");
            string a_1 = Console.ReadLine();
            Console.WriteLine($"Ваше двоичное число: {a_1}");
            byte b_1 = Convert.ToByte(a_1, 2);
            Console.WriteLine($"Ваше десятичное число: {b_1}");

            Console.WriteLine(" ");


            //задание 2
            Console.WriteLine("Задание 2");
            Console.Write($"Ваше десятичное число: ");
            int a_2 = Convert.ToInt32(Console.ReadLine());
            string b_2 = Convert.ToString(a_2, 2);
            Console.WriteLine($"Ваше двоичное число: {b_2}");

            Console.WriteLine(" ");


            //задание 3
            Console.WriteLine("Задание 3");

            Console.WriteLine("Введите часы");
            int N = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите минуты");
            int M = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите, через сколько минут привезут продукты");
            int T = Convert.ToInt32(Console.ReadLine());

            if (T < 30 || T >= Convert.ToInt32(Math.Pow(10, 9)))
            {
                Console.WriteLine("Ошибка. Время доставки должно быть не менее 30 и не более 999 999 999 минут");
            }
            else
            {
                DateTime F = Convert.ToDateTime($"{N}:{M}");
                DateTime G = F.AddMinutes(T);

                Console.WriteLine($"Время {G.ToShortTimeString()}");
            }



        }
    }
}