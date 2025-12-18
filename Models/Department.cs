namespace ORM_Project.Models
{
    public class Department
    {

        public int Id { get; set; }

        public string Name { get; set; }

        public int Capacity { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();


    }
}
