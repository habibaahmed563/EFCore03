using EFCore03.Context;

namespace EFCore03
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // 3 Ways To Create Schema
            // 1. TPC  : Table per Class
            // 2. TPH  : Table per Hierarchy
            // 3. TPCC : Table per Concert Class

            using AppDbContext context = new AppDbContext();

            //FullTimeEmployee fullTime = new FullTimeEmployee()
            //{
            //    Name = "Ahmed Ali",
            //    Address = "Cairo",
            //    Email = "AhmedAli@gmail.com",
            //    Salary = 12000
            //};
            //FullTimeEmployee fullTime02 = new FullTimeEmployee()
            //{
            //    Name = "Ahmed Khaled",
            //    Address = "Alex",
            //    Email = "AhmedKhaled@gmail.com",
            //    Salary = 15000
            //};
            //FullTimeEmployee fullTime03 = new FullTimeEmployee()
            //{
            //    Name = "Mariam Ali",
            //    Address = "Giza",
            //    Email = "MariamAli@gmail.com",
            //    Salary = 15000
            //};

            //context.FullTimeEmployees.Add(fullTime);
            //context.SaveChanges();

            //PartTimeEmployee partTime01 = new PartTimeEmployee()
            //{
            //    Name = "Mohamed Ahmed",
            //    Address = "Cairo",
            //    Email = "MohamedAhmed@gmail.com",
            //    NumberOfHours = 120,
            //    HourRate = 200
            //};
            //PartTimeEmployee partTime02 = new PartTimeEmployee()
            //{
            //    Name = "Maha Khaled",
            //    Address = "Alex",
            //    Email = "MahaKhaled@gmail.com",
            //    NumberOfHours = 200,
            //    HourRate = 300
            //};
            //PartTimeEmployee partTime03 = new PartTimeEmployee()
            //{
            //    Name = "Mariam Ali",
            //    Address = "Giza",
            //    Email = "MariamAli@gmail.com",
            //    NumberOfHours = 300,
            //    HourRate = 100
            //};
            ////context.FullTimeEmployee.Add(fullTime);
            //context.PartTimeEmployee.Add(partTime01);
            //context.PartTimeEmployee.Add(partTime02);
            //context.PartTimeEmployee.Add(partTime03);

            //context.SaveChanges(); // Remotly

            //foreach (var item in context.PartTimeEmployee)
            //{
            //    Console.WriteLine(item.Name);
            //}

            //var result = context.Employee.ofType<FullTimeEmployee>();

            //foreach(Version item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = context.FullTimeEmployees.FirstOrDefault(E => E.Id == 1);

            //Console.WriteLine(result.Name);
        }
    }
}
