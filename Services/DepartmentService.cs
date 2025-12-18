using ORM_Project.Models;
using ORM_Project.Models.Context;

public class DepartmentService
{
    private readonly AppDbContext _context;

    public DepartmentService(AppDbContext context)
    {
        _context = context;
    }

    public bool Create(string name, int capacity)
    {
        if (string.IsNullOrWhiteSpace(name) || capacity <= 0)
            return false;

        _context.Departments.Add(new Department
        {
            Name = name,
            Capacity = capacity
        });

        _context.SaveChanges();
        return true;
    }

    public bool Delete(int id)
    {
        var dep = _context.Departments.Find(id);
        if (dep == null)
            return false;

        _context.Departments.Remove(dep);
        _context.SaveChanges();
        return true;
    }

    public List<Department> GetAll()
    {
        return _context.Departments.ToList();
    }
}
