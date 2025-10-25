using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5._1
{
    internal class Flower5 : Plant, Interface1
    {
        private string? name;
        private string? about;

        public Flower5(string name, string about, string species, double age) : base(species, age)
        {
            this.name = name;
            this.about = about;
            this.Species = species;
            this.Age = age;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"The name cannot be empty.");
                    name = "Nothing";
                }
                else
                {
                    name = value;
                }
            }
        }

        public string About
        {
            get { return about; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"This line cannot be empty.");
                    about = "nothing";
                }
                else
                {
                    about = value;
                }
            }
        }

        public override void EditInfo()
        {
            base.EditInfo();

            Console.Write($"What is the name of the plant? Name: ");
            this.Name = Console.ReadLine() ?? "Unknown";
            Console.WriteLine();

            Console.Write($"Write some information about your plant: ");
            this.About = Console.ReadLine() ?? "Nothing";
            Console.WriteLine();

        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.Write($"The plant has a name - {this.Name} and here is detailed information about this plant: {this.About}");
        }

        public double Get_Price()
        {
            Console.Write($"Enter the price for {this.Name}: ");
            string? line = Console.ReadLine();
            double price = double.Parse(line);
            Console.WriteLine();

            return price;
        }

        public int Count()
        {
            Console.Write($"How many {this.Name} would you like?");
            string? lineforcount = Console.ReadLine();
            int count = int.Parse(lineforcount);
            Console.WriteLine();

            return count;
        }
    }
}
