namespace ConsoleApp2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Action showTime = () => 
                Console.WriteLine("Current time: " + DateTime.Now.ToLongTimeString());

            Action showDate = () =>
                Console.WriteLine("Current date: " + DateTime.Now.ToShortDateString());

            Action showDay = () =>
                Console.WriteLine("Day of week: " + DateTime.Now.DayOfWeek);

            // Func
            Func<double, double, double> triangleArea =
                (a, h) => a * h / 2;

            Func<double, double, double> rectangleArea =
                (a, b) => a * b;

            showTime();
            showDate();
            showDay();

            Console.WriteLine();

            Console.WriteLine("Triangle Area = " +
                              triangleArea(10, 6));

            Console.WriteLine("Rectangle Area = " +
                              rectangleArea(5, 8));
        }
    }
}
