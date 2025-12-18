using Microsoft.EntityFrameworkCore;
using ORM_Project.Models;
using ORM_Project.Models.Context;

public class EmployeeService
{
    private readonly AppDbContext _context;

    public EmployeeService(AppDbContext context)
    {
        _context = context;
    }

    public bool Create(string name, decimal salary, int departmentId)
    {
        if (string.IsNullOrWhiteSpace(name) || salary <= 0)
            return false;

        var department = _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefault(d => d.Id == departmentId);

        if (department == null)
            return false;

        if (department.Employees.Count >= department.Capacity)
            return false;

        _context.Employees.Add(new Employee
        {
            Name = name,
            Salary = salary,
            DepartmentId = departmentId
        });

        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var emp = _context.Employees.Find(id);
        if (emp == null)
            return false;

        _context.Employees.Remove(emp);
        _context.SaveChanges();
        return true;
    }

    public List<Employee> GetAllWithDepartment()
    {
        return _context.Employees
            .Include(e => e.Department)
            .ToList();
    }
}
