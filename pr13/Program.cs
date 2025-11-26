using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr13
{

    public class Employee
    {

        public string Name { get; set; }
        public string Position { get; set; }
        public decimal Salary { get; set; }
        public DateTime HireDate { get; set; }


        public Employee(string name, string position, decimal salary, DateTime hireDate)
        {
            Name = name;
            Position = position;
            Salary = salary;
            HireDate = hireDate;
        }


        public virtual void GetInfo()
        {
            Console.WriteLine($"Сотрудник: {Name}, Должность: {Position}, Зарплата: {Salary:C}, Дата приема: {HireDate:dd.MM.yyyy}");
        }


        public virtual decimal CalculateBonus()
        {
            return Salary * 0.10m;
        }
    }


    public class Manager : Employee
    {

        public int TeamSize { get; set; }


        public Manager(string name, decimal salary, DateTime hireDate, int teamSize)
            : base(name, "Менеджер", salary, hireDate)
        {
            TeamSize = teamSize;
        }


        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Размер команды: {TeamSize} человек.");
        }


        public void ConductMeeting()
        {
            Console.WriteLine($"Менеджер {Name} проводит собрание для команды из {TeamSize} человек.");
        }
    }


    public class Developer : Employee
    {

        public string ProgrammingLanguage { get; set; }

        public Developer(string name, decimal salary, DateTime hireDate, string programmingLanguage)
            : base(name, "Разработчик", salary, hireDate)
        {
            ProgrammingLanguage = programmingLanguage;
        }


        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Язык программирования: {ProgrammingLanguage}.");
        }

        public void WriteCode()
        {
            Console.WriteLine($"Разработчик {Name} пишет код на {ProgrammingLanguage}.");
        }
    }

    public class Director : Employee
    {
        public string Department { get; set; }

        public Director(string name, decimal salary, DateTime hireDate, string department)
            : base(name, "Директор", salary, hireDate)
        {
            Department = department;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine($"Отдел: {Department}.");
        }

        public override decimal CalculateBonus()
        {
            return Salary * 0.25m;
        }


        public void ApproveBudget()
        {
            Console.WriteLine($"Директор {Name} утверждает бюджет для отдела {Department}.");
        }
    }


    class Program
    {
        static void Main()
        {

            Manager manager = new Manager("Иван Иванов", 80000, new DateTime(2020, 5, 15), 5);
            Developer developer = new Developer("Петр Петров", 120000, new DateTime(2021, 8, 10), "C#");
            Director director = new Director("Алексей Сидоров", 200000, new DateTime(2015, 3, 1), "ИТ");


            Employee[] employees = { manager, developer, director };

            foreach (var emp in employees)
            {
                emp.GetInfo();
                Console.WriteLine($"Годовой бонус: {emp.CalculateBonus():C}");


                if (emp is Manager m) m.ConductMeeting();
                if (emp is Developer d) d.WriteCode();
                if (emp is Director dir) dir.ApproveBudget();

                Console.WriteLine("---");
            }
        }
    }
}