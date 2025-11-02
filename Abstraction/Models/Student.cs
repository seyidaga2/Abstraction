using Abstraction.Interfaces;

namespace Abstraction.Models
{
    internal class Student : IPerson
    {
        private static int IdCounter;
        private string _fullName;

        public int Id { get; }
        public double Point { get; set; }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _fullName = value;
                }
                else
                {
                    Console.WriteLine("Full Name cannot be empty!");
                }
            }
        }

        public Student(string fullName, double point)
        {
            IdCounter++;
            Id = IdCounter;
            FullName = fullName;
            Point = point;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id : {Id}\tFull Name : {FullName}\tPoint : {Point}");
        }
    }
}
