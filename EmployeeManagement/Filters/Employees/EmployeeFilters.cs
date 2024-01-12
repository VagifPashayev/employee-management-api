using EmployeeManagement.Database.Models;

namespace EmployeeManagement.Filters
{
    public class EmployeeFilters
    {
        public IQueryable<Employee> ApplyNameFilter(IQueryable<Employee> query, string name)
        {
            if (!string.IsNullOrEmpty(name))
                query = query.Where(e => e.Name.ToLower().Contains(name.ToLower()));

            return query;
        }

        public IQueryable<Employee> ApplySurnameFilter(IQueryable<Employee> query, string surname)
        {
            if (!string.IsNullOrEmpty(surname))
                query = query.Where(e => e.Surname.ToLower().Contains(surname.ToLower()));

            return query;
        }

        public IQueryable<Employee> ApplyMinSalaryFilter(IQueryable<Employee> query, decimal? minSalary)
        {
            if (minSalary != null)
                query = query.Where(e => e.Salary >= minSalary);

            return query;
        }

        public IQueryable<Employee> ApplyMaxSalaryFilter(IQueryable<Employee> query, decimal? maxSalary)
        {
            if (maxSalary != null)
                query = query.Where(e => e.Salary <= maxSalary);

            return query;
        }

        public IQueryable<Employee> ApplyDepartmentFilter(IQueryable<Employee> query, int? departmentId)
        {
            if (departmentId != null)
                query = query.Where(e => e.DepartmentId == departmentId);

            return query;
        }
    }
}
