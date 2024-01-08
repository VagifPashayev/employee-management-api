namespace EmployeeManagement.DTOs.Employee
{
    public class BaseEmployeeDto 
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public IFormFile Image { get; set; }
        public byte Age { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    }
}

