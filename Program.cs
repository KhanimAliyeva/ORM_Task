
using ORM_Project.Models.Context;

namespace ORM_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AppDbContext db = new AppDbContext();
            var departmentService = new DepartmentService(db);
            var employeeService = new EmployeeService(db);

        mainMenu:
            Console.WriteLine("________________________");
            Console.WriteLine("1. Create Department ");
            Console.WriteLine("2. Delete Department ");
            Console.WriteLine("3. Show Departments");
            Console.WriteLine("4. Create Employee ");
            Console.WriteLine("5. Delete Employee ");
            Console.WriteLine("6. Show Employees");
            Console.WriteLine("0. Exit");
            Console.WriteLine("________________________");
            Console.Write("Select an option: ");

            string? option = Console.ReadLine();

            Console.Clear(); 

            switch (option)
            {
                case "1":
                    CreateDepartment(departmentService);
                    break;

                case "2":
                    ShowDepartments(departmentService);
                    Console.WriteLine();
                    DeleteDepartment(departmentService);
                    break;

                case "3":
                    ShowDepartments(departmentService);
                    break;

                case "4":
                    CreateEmployee(employeeService);
                    break;

                case "5":
                    ShowEmployees(employeeService);
                    Console.WriteLine();
                    DeleteEmployee(employeeService);
                    break;

                case "6":
                    ShowEmployees(employeeService);
                    break;

                case "0":
                    Console.WriteLine("Exiting program...");
                    return; 

                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
            Console.Clear();
            goto mainMenu;
        }


        static void CreateDepartment(DepartmentService service)
        {
            try
            {
                Console.Write("Please, Enter Department Name: ");
                string name = Console.ReadLine();

                Console.Write("Capacity: ");
                int capacity = int.Parse(Console.ReadLine());

                bool result = service.Create(name, capacity);

                if (!result)
                    Console.WriteLine(" Department could not be created!");
                else
                    Console.WriteLine(" Department Created Successfully.");
            }
            catch
            {
                Console.WriteLine(" Invalid Input!");
            }
        }


        static void DeleteDepartment(DepartmentService service)
        {
            try
            {
                Console.Write("Department Id: ");
                int id = int.Parse(Console.ReadLine());

                bool result = service.Delete(id);

                if (!result)
                    Console.WriteLine(" Department not found!");
                else
                    Console.WriteLine("Department Deleted Successfully.");
            }
            catch
            {
                Console.WriteLine(" Invalid Id!");
            }
        }

        static void CreateEmployee(EmployeeService service)
        {
            Console.Write("Employee Name: ");
            string name = Console.ReadLine();

            Console.Write("Salary: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal salary))
            {
                Console.WriteLine(" Invalid Salary!");
                return;
            }

            Console.Write("Department Id: ");
            if (!int.TryParse(Console.ReadLine(), out int depId))
            {
                Console.WriteLine(" Invalid Department Id!");
                return;
            }

            if (!service.Create(name, salary, depId))
                Console.WriteLine(" Employee could not be created (capacity full or invalid data)!");
            else
                Console.WriteLine(" Employee Created Successfully.");
        }

        static void DeleteEmployee(EmployeeService service)
        {
            Console.Write("Employee Id: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid Id!");
                return;
            }

            if (!service.Delete(id))
                Console.WriteLine(" Employee not found!");
            else
                Console.WriteLine(" Employee Deleted Successfully.");
        }


        static void ShowDepartments(DepartmentService service)
        {
            var departments = service.GetAll();

            if (departments.Count == 0)
            {
                Console.WriteLine(" No departments found.");
                return;
            }

            foreach (var d in departments)
            {
                Console.WriteLine($"{d.Id} - {d.Name} (Capacity: {d.Capacity})");
            }
        }

        static void ShowEmployees(EmployeeService service)
        {
            var employees = service.GetAllWithDepartment();

            if (employees.Count == 0)
            {
                Console.WriteLine(" No employees found.");
                return;
            }

            foreach (var e in employees)
            {
                Console.WriteLine(
                    $"{e.Id} - {e.Name} - {e.Salary} AZN - {e.Department.Name}");
            }
        }




    }
}
