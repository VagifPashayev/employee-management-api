using EmployeeManagement.Database.Models;

namespace EmployeeManagement.Filters
{
    public class EmployeeSorter
    {
        public IQueryable<Employee> ApplySorting(IQueryable<Employee> query, string sortField, bool descending)
        {
            if (!string.IsNullOrEmpty(sortField))
            {
                query = sortField.ToLower() switch
                {
                    "name" => descending ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                    "surname" => descending ? query.OrderByDescending(e => e.Surname) : query.OrderBy(e => e.Surname),
                    _ => query.OrderBy(e => e.Id),
                };
            }
            else
            {
                query = query.OrderBy(e => e.Id);
            }

            return query;
        }
    }

}
