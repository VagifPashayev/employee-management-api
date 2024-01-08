using EmployeeManagement.Database;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.DTOs.Employee.Validations;

public class BaseEmployeeDtoValidator : AbstractValidator<BaseEmployeeDto>
{
    private readonly AppDbContext _appDbContext;

    public BaseEmployeeDtoValidator(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;

        RuleFor(x => x.Name)
            .NotEmpty()
            .MinimumLength(1)
            .MaximumLength(50);

        RuleFor(x => x.Surname)
            .NotEmpty()
            .MinimumLength(1)
            .MaximumLength(50);

        RuleFor(x => (int)x.Age)
            .GreaterThan(18)
            .LessThan(65);

        RuleFor(x => x.DepartmentId)
            .NotNull()
            .MustAsync(IsDepartmentExist)
            .WithMessage("Department not found");

        RuleFor(x => x.Image)
            .Must(IsValidPhoto)
            .When(x => x.Image != null)
            .WithMessage("Image must be a JPEG or PNG file under 2 MB");
    }

    private bool IsValidPhoto(IFormFile file)
    {
        if (file.ContentType != "image/jpeg" && file.ContentType != "image/png") return false;
        if (file.Length > 2097152) return false;
        return true;
    }

    private async Task<bool> IsDepartmentExist(int id, CancellationToken token)
    {
        return await _appDbContext.Departments.AnyAsync(x => x.Id == id, cancellationToken: token);
    }
}
