#nullable enable

using AutoMapper;
using EmployeeManagement.Contracts;
using EmployeeManagement.Database;
using EmployeeManagement.Database.Models;
using EmployeeManagement.DTOs.Employee;
using EmployeeManagement.DTOs.Employee.Validations;
using EmployeeManagement.Filters;
using EmployeeManagement.Services.abstracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagement.Controllers
{
    [Route("api/employees")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly AppDbContext _appDbContext;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;
        private readonly EmployeeFilters _filters;
        private readonly EmployeeSorter _sorter;

        public EmployeeController(
            AppDbContext appDbContext,
            IMapper mapper,
            IFileService fileService,
            EmployeeFilters filters,
            EmployeeSorter sorter)
        {
            _appDbContext = appDbContext;
            _mapper = mapper;
            _fileService = fileService;
            _filters = filters;
            _sorter = sorter;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Get(int id)
        {
            var employee = await _appDbContext.Employees.FirstOrDefaultAsync(e => e.Id == id);

            if (employee is null) return NotFound();

            return Ok(_mapper.Map<EmployeeResponseDto>(employee));
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll(
            [FromQuery(Name = "name")] string? name,
            [FromQuery(Name = "surname")] string? surname,
            [FromQuery(Name = "min_salary")] decimal? minSalary,
            [FromQuery(Name = "max_salary")] decimal? maxSalary,
            [FromQuery(Name = "department_id")] int? departmentId,
            [FromQuery(Name = "sort")] string? sortField,
            [FromQuery(Name = "descending")] bool descending = false)
        {
            var query = _appDbContext.Employees.AsQueryable();

            query = _filters.ApplyNameFilter(query, name);
            query = _filters.ApplySurnameFilter(query, surname);
            query = _filters.ApplyMinSalaryFilter(query, minSalary);
            query = _filters.ApplyMaxSalaryFilter(query, maxSalary);
            query = _filters.ApplyDepartmentFilter(query, departmentId);
            query = _sorter.ApplySorting(query, sortField, descending);

            var list = await query.ToListAsync();

            return Ok(_mapper.Map<List<EmployeeResponseDto>>(list));
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Add([FromForm] CreateEmployeeDto employeeDto)
        {
            var validations = await new CreateEmployeeDtoValidator(_appDbContext).ValidateAsync(employeeDto);
            if (validations.Errors.Any()) return BadRequest(validations.Errors);

            var employee = _mapper.Map<Employee>(employeeDto);
            employee.Image = _fileService.Upload(employeeDto.Image, CustomUploadDirectories.Staff);

            await _appDbContext.Employees.AddAsync(employee);
            await _appDbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(Get), new { id = employee.Id }, new { id = employee.Id });
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Put(int id, [FromForm] UpdateEmployeeDto employeeDto)
        {
            var validations = await new UpdateEmployeeDtoValidator(_appDbContext).ValidateAsync(employeeDto);
            if (validations.Errors.Any()) return BadRequest(validations.Errors);

            var employee = await _appDbContext.Employees.FirstOrDefaultAsync(x => x.Id == id);
            if (employee is null) return NotFound();

            _mapper.Map(employeeDto, employee);

            if (employeeDto.Image != null)
            {
                if (employee.Image != null)
                    _fileService.Remove(CustomUploadDirectories.Staff, employee.Image);

                employee.Image = _fileService.Upload(employeeDto.Image, CustomUploadDirectories.Staff);
            }

            _appDbContext.Employees.Update(employee);
            await _appDbContext.SaveChangesAsync();

            return Ok(_mapper.Map<EmployeeResponseDto>(employee));
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var employee = await _appDbContext.Employees.FindAsync(id);
            if (employee is null) return NotFound();

            _appDbContext.Employees.Remove(employee);
            await _appDbContext.SaveChangesAsync();

            if (employee.Image != null)
                _fileService.Remove(CustomUploadDirectories.Staff, employee.Image);

            return NoContent();
        }
    }
}
