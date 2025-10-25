using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task5._1
{
    public class Plant
    {
        private string species;
        private double age;

        public Plant(string species, double age)
        {
            Species = species;
            Age = age;
        }

        public string Species
        {
            get { return species; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine($"The species cannot be empty");
                    species = "Nothing";
                }
                else
                {
                    species = value;
                }
            }
        }

        public double Age
        {
            get { return age; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine($"Age cannot be negative.");
                    age = 0;
                }
                else
                {
                    age = value;
                }
            }
        }

        public virtual void EditInfo()
        {
            Console.Write($"Write down what species your plant is: ");
            this.Species = Console.ReadLine() ?? "Nothing";
            Console.WriteLine();

            Console.Write($"Enter the age of the plant: ");
            string? lineforage = Console.ReadLine();
            this.Age = double.Parse(lineforage);
            Console.WriteLine(); 
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine($"Your plant is a {this.Species} species and {this.Age} years old.");
        }
    }
}
