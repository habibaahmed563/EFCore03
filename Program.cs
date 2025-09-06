using EFCore03.Context;
using EFCore03.Entity;

namespace EFCore03
{
    internal class Program
    {
        static void Main()
        {

            #region First Example
            // 3 Ways To Create Schema
            // 1. TPC  : Table per Class
            // 2. TPH  : Table per Hierarchy
            // 3. TPCC : Table per Concert Class

            //using AppDbContext context = new AppDbContext();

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
            #endregion

            using AppDbContext context = new AppDbContext();

            var department = new List<Department>()
            {
               new Department() {Name = "HR"},
               new Department() {Name = "PR"},
               new Department() {Name = "IT"},

            };
            var employees = new List<Employee02>()
            {
                new Employee02() {Name = "Ahmed Ali",Address = "Cairo",Age = 29,Salary = 12000,DeptId = 100 },
                new Employee02() {Name = "Omar Ali",Address = "Giza",Age = 32,Salary = 15000,DeptId = 100 },
                new Employee02() {Name = "Mona Ali",Address = "Cairo",Age = 25,Salary = 13000,DeptId = 100 },
                new Employee02() {Name = "Ahmed Khaled",Address = "Nasr City",Age = 30,Salary = 17000,DeptId = 200 },
                new Employee02() {Name = "Mariam Ahmed",Address = "Alex",Age = 24,Salary = 10000,DeptId = 300 },
                new Employee02() {Name = "Mohamed Ali",Address = "Cairo",Age = 33,Salary = 18000,DeptId = 100 },
            };

            //context.Departments.AddRange(department);
            //context.employees.AddRange(employees);
            //context.SaveChanges();

            //var result = context.employees.FirstOrDefault(E => E.Id == 10);

            //Console.WriteLine(employees?.Id ?? 0);
            //Console.WriteLine(employees?.Name ?? "NA");
            //Console.WriteLine(employees?.Address ??"NA");
            //Console.WriteLine(employees?.Salary ??"NA");
            //Console.WriteLine(employees?.HiringDate?? DateTime.Now);

            //context.Department.FirstOrDefault(D => D.Id == 100);

            // Note : EF Core Don't Loading Any Navigational Property

            // EF Core Loading Navigational Property 
            // 1. Explicit Loading
            // 2. Eager Loading 
            // 3. Lazing Loading 

            #region 1. Explicit Loading
            // 1. Explicit Loading 

            //var result = context.employees.FirstOrDefault(E => E.Id == 10);

            //context.Entry(employee).Reference("WorkFor").Load();
            //context.Entry(employee).Reference(nameof(Employee.WorkFor)).Load();

            //Console.WriteLine(employees?.Id ?? 0);
            //Console.WriteLine(employees?.Name ?? "NA");
            //Console.WriteLine(employees?.Address ??"NA");
            //Console.WriteLine(employees?.Salary ??"NA");
            //Console.WriteLine(employees?.HiringDate?? DateTime.Now);

            //var department = context.Department.FirstOrDefault(D => D.Id == 100);
            //context.Entry(department).Collection(D => D.Employees).Load(); // explicit Loading 

            //Console.WriteLine(department.Name);
            //foreach(var item in department.Employee)
            //{
            //    Console.WriteLine(item.Name);
            //} 
            #endregion

            // 2. Eager Loading 

            //var employee = context.employees.Include(E=>E.WorkFor).FirstOrDefault(E => E.Id == 10);

            //Console.WriteLine(employees?.Id ?? 0);
            //Console.WriteLine(employees?.Name ?? "NA");
            //Console.WriteLine(employees?.Address ??"NA");
            //Console.WriteLine(employees?.Salary ??"NA");
            //Console.WriteLine(employees?.HiringDate?? DateTime.Now);

            //var department = context.Department.Include(D=>D.Employee).FirstOrDefault(D => D.Id == 100);

            //Console.WriteLine(department.Name);
            //foreach(var item in department.Employee)
            //{
            //    Console.WriteLine(item.Name);

        }
    }
}
