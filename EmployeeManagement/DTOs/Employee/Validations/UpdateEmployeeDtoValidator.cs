using EmployeeManagement.Database;
using FluentValidation;

namespace EmployeeManagement.DTOs.Employee.Validations;

public class UpdateEmployeeDtoValidator : AbstractValidator<UpdateEmployeeDto>
{
    public UpdateEmployeeDtoValidator(AppDbContext appDbContext)
    {
        Include(new BaseEmployeeDtoValidator(appDbContext));
    }
}
