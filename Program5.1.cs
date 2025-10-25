namespace Task5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Three5 three = new Three5 ("Nothing", "Nothing", "Nothing", 0);
            Console.WriteLine($"Information about the three.");
            three.EditInfo();

            Console.WriteLine();

            three.ShowInfo();

            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine($"Information about the flower.");

            Flower5 flower = new Flower5("Nothing", "Nothing", "Nothing", 0);
            flower.EditInfo();

            Console.WriteLine();

            flower.ShowInfo();
        }
    }
}
