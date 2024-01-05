using EmployeeManagement.Database.Base;

namespace EmployeeManagement.Database.Models;

public class Employee : BaseEntity<int>, IAuditable
{
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Image { get; set; }
    public byte Age { get; set; }
    public decimal Salary { get; set; }
    public Department Department { get; set; }
    public int DepartmentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
