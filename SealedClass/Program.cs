using System.Diagnostics.CodeAnalysis;

namespace SealedClass
{
    interface IEmployee
    {
        //Properties
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        //Methods
        public string Fullname();
        public double Pay();
    }
    class Employee : IEmployee
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Employee()
        {
            Id = 0;
            FirstName = string.Empty;
            LastName = string.Empty;
        }
        public Employee(int id, string firstName, string lastName)
        {
            Id = id;
            FirstName = firstName;
            LastName = lastName;
        }
        public string Fullname()
        {
            return FirstName + " " + LastName;
        }
        public virtual double Pay()
        {
            double salary;
            Console.WriteLine($"What is {this.Fullname()}'s weekly salary?");
            salary = double.Parse(Console.ReadLine());
            return salary;
        }
        class Executive : Employee
        {
            public string Title { get; set; }
            public double Salary { get; set; }

            public Executive()
                : base()
            {
                Id = 0;
                FirstName = string.Empty;
                LastName = string.Empty;
                Title = string.Empty;
                Salary = 0;
            }
            public Executive(int id, string firstName, string lastName, string title, double salary)
                : base(id, firstName, lastName)
            {
                Title = title;
                Salary = salary;
            }
            public override double Pay()
            {
                return Salary;
            }
            static void Main(string[] args)
            {
                Employee myEmployee = new Employee(1, "John", "Smith");
                Console.WriteLine($"ID: {myEmployee.Id}");
                Console.WriteLine($"Name: {myEmployee.Fullname()}\n");
                Executive myExecutive = new Executive(2, "Bill", "Flagerty", "CEO", 70000);
                Console.WriteLine($"ID: {myExecutive.Id}");
                Console.WriteLine($"Name: {myExecutive.Fullname()}");
                Console.WriteLine($"Title: {myExecutive.Title}");
                Console.WriteLine($"Salary: {myExecutive.Pay()}");
            }
        }
     }
}
