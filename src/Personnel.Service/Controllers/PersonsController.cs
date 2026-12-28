using System.Linq.Expressions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Personnel.Contracts;
using Personnel.Service.Data;

namespace Personnel.Service.Controllers;

[ApiController]
[Route("api/persons")]
public class PersonsController(PersonnelDbContext db) : ControllerBase
{
    private static readonly Expression<Func<Person, PersonResponse>> ToResponse = p =>
        new PersonResponse(p.Id, p.FirstName, p.LastName, p.Email, p.DateOfBirth);

    [HttpGet]
    public async Task<ActionResult<List<PersonResponse>>> GetAll(CancellationToken ct) =>
        await db.Persons
            .OrderBy(p => p.LastName).ThenBy(p => p.FirstName)
            .Select(ToResponse)
            .ToListAsync(ct);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PersonResponse>> Get(int id, CancellationToken ct)
    {
        var person = await db.Persons.Where(p => p.Id == id).Select(ToResponse).FirstOrDefaultAsync(ct);
        return person is null ? NotFound() : person;
    }

    [HttpPost]
    public async Task<ActionResult<PersonResponse>> Create(PersonRequest request, CancellationToken ct)
    {
        var email = request.Email.Trim();
        if (await db.Persons.AnyAsync(p => p.Email == email, ct))
        {
            return EmailConflict(email);
        }

        var person = new Person
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            DateOfBirth = request.DateOfBirth!.Value
        };
        db.Persons.Add(person);
        await db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(Get), new { id = person.Id }, Map(person));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PersonResponse>> Update(int id, PersonRequest request, CancellationToken ct)
    {
        var person = await db.Persons.FindAsync([id], ct);
        if (person is null)
        {
            return NotFound();
        }

        var email = request.Email.Trim();
        if (await db.Persons.AnyAsync(p => p.Email == email && p.Id != id, ct))
        {
            return EmailConflict(email);
        }

        person.FirstName = request.FirstName.Trim();
        person.LastName = request.LastName.Trim();
        person.Email = email;
        person.DateOfBirth = request.DateOfBirth!.Value;
        await db.SaveChangesAsync(ct);

        return Map(person);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var person = await db.Persons.FindAsync([id], ct);
        if (person is null)
        {
            return NotFound();
        }

        if (await db.Employees.AnyAsync(e => e.PersonId == id, ct))
        {
            return Problem(
                statusCode: StatusCodes.Status409Conflict,
                detail: "This person is an employee. Delete the employee record first.");
        }

        db.Persons.Remove(person);
        await db.SaveChangesAsync(ct);
        return NoContent();
    }

    private static PersonResponse Map(Person p) =>
        new(p.Id, p.FirstName, p.LastName, p.Email, p.DateOfBirth);

    private ObjectResult EmailConflict(string email) =>
        Problem(statusCode: StatusCodes.Status409Conflict, detail: $"Email '{email}' is already in use.");
}
