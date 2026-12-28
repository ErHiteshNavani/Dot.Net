using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Personnel.Contracts;
using Personnel.Service.Data;

namespace Personnel.Service.Controllers;

[ApiController]
[Route("api/employees")]
public class EmployeesController(PersonnelDbContext db) : ControllerBase
{
    private static readonly Expression<Func<Employee, EmployeeResponse>> ToResponse = e =>
        new EmployeeResponse(
            e.Id, e.PersonId, e.Person.FirstName, e.Person.LastName, e.Person.Email,
            e.EmployeeNumber, e.Department, e.JobTitle, e.HireDate, e.Salary);

    [HttpGet]
    public async Task<ActionResult<List<EmployeeResponse>>> GetAll(CancellationToken ct) =>
        await db.Employees
            .OrderBy(e => e.EmployeeNumber)
            .Select(ToResponse)
            .ToListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EmployeeResponse>> Get(int id, CancellationToken ct)
    {
        var employee = await Find(id, ct);
        return employee is null ? NotFound() : employee;
    }

    [HttpPost]
    public async Task<ActionResult<EmployeeResponse>> Create(EmployeeRequest request, CancellationToken ct)
    {
        if (await Validate(request, null, ct) is { } error)
        {
            return error;
        }

        var employee = new Employee
        {
            EmployeeNumber = request.EmployeeNumber.Trim(),
            Department = request.Department.Trim(),
            JobTitle = request.JobTitle.Trim()
        };
        Apply(request, employee);
        db.Employees.Add(employee);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Get), new { id = employee.Id }, await Find(employee.Id, ct));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<EmployeeResponse>> Update(int id, EmployeeRequest request, CancellationToken ct)
    {
        var employee = await db.Employees.FindAsync([id], ct);
        if (employee is null)
        {
            return NotFound();
        }

        if (await Validate(request, id, ct) is { } error)
        {
            return error;
        }

        Apply(request, employee);
        await db.SaveChangesAsync(ct);

        return (await Find(id, ct))!;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await db.Employees.Where(e => e.Id == id).ExecuteDeleteAsync(ct);
        return deleted == 0 ? NotFound() : NoContent();
    }

    private Task<EmployeeResponse?> Find(int id, CancellationToken ct) =>
        db.Employees.Where(e => e.Id == id).Select(ToResponse).FirstOrDefaultAsync(ct);

    private static void Apply(EmployeeRequest request, Employee employee)
    {
        employee.PersonId = request.PersonId;
        employee.EmployeeNumber = request.EmployeeNumber.Trim();
        employee.Department = request.Department.Trim();
        employee.JobTitle = request.JobTitle.Trim();
        employee.HireDate = request.HireDate!.Value;
        employee.Salary = request.Salary;
    }

    /// <summary>Returns an error result when the request breaks a rule, otherwise null.</summary>
    private async Task<ActionResult?> Validate(EmployeeRequest request, int? id, CancellationToken ct)
    {
        if (!await db.Persons.AnyAsync(p => p.Id == request.PersonId, ct))
        {
            ModelState.AddModelError(nameof(request.PersonId), "Person does not exist.");
            return ValidationProblem(ModelState);
        }

        if (await db.Employees.AnyAsync(e => e.PersonId == request.PersonId && e.Id != id, ct))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: "This person is already an employee.");
        }

        var number = request.EmployeeNumber.Trim();
        if (await db.Employees.AnyAsync(e => e.EmployeeNumber == number && e.Id != id, ct))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, detail: $"Employee number '{number}' is already in use.");
        }

        return null;
    }
}
