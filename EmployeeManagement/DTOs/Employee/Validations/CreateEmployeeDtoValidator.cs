using EmployeeManagement.Database;
using FluentValidation;

namespace EmployeeManagement.DTOs.Employee.Validations;

public class CreateEmployeeDtoValidator : AbstractValidator<CreateEmployeeDto>
{
    public CreateEmployeeDtoValidator(AppDbContext appDbContext)
    {
        Include(new BaseEmployeeDtoValidator(appDbContext));

        RuleFor(x => x.Image)
            .NotNull()
            .WithMessage("Employee photo is required");
    }
}
