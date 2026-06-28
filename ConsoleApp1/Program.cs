namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 8, 10, 13, 15, 17, 21, 22 };

            PrintArray("Even",
                FilteredArray(numbers, isEven));

            PrintArray("Odd",
                FilteredArray(numbers, isOdd));

            PrintArray("Simple",
                FilteredArray(numbers, isSimple));

            PrintArray("Fibonacci",
                FilteredArray(numbers, isFibonacci));
        }
        static int[] FilteredArray(int[] array, Predicate<int> predicate)
        {
            List<int> result = new List<int>();
            foreach (int item in array)
            {
                if (predicate(item))
                    result.Add(item);
            }
            return result.ToArray();
        }
        static bool isEven(int number)
        {
            if (number % 2 == 0) return true;
            else return false;
        }
        static bool isOdd(int number)
        {
            if (number % 2 != 0) return true;
            else return false;
        }
        static bool isSimple(int number)
        {
            if (number < 2) return false;
            for(int i = 2; i <= Math.Sqrt(number); i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }
        static bool isFibonacci(int number)
        {
            if (number < 0) return false;
            int a = 0;
            int b = 1;
            while(b<number)
            {
                int temp = a + b;
                a = b;
                b = temp;
            }
            return number == 0 || b == number;
        }
        static void PrintArray(string title, int[] array)
        {
            Console.WriteLine(title + ": " + string.Join(", ", array));
        }
    }
}
