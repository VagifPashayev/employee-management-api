using EmployeeManagement.Database.Base;

namespace EmployeeManagement.Database.Models;

public class Department : BaseEntity<int>, IAuditable
{
    public string Name { get; set; }
    public List<Employee> Employees  { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
