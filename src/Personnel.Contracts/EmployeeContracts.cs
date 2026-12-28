using System.ComponentModel.DataAnnotations;

namespace Personnel.Contracts;

/// <summary>Body of POST and PUT /api/employees. An employee is always linked to an existing person.</summary>
public sealed record EmployeeRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Select a person.")]
    public int PersonId { get; init; }

    [Required, StringLength(20)]
    public string EmployeeNumber { get; init; } = "";

    [Required, StringLength(100)]
    public string Department { get; init; } = "";

    [Required, StringLength(100)]
    public string JobTitle { get; init; } = "";

    [Required]
    public DateOnly? HireDate { get; init; }

    [Range(0d, 100_000_000d)]
    public decimal Salary { get; init; }
}

public sealed record EmployeeResponse(
    int Id,
    int PersonId,
    string FirstName,
    string LastName,
    string Email,
    string EmployeeNumber,
    string Department,
    string JobTitle,
    DateOnly HireDate,
    decimal Salary);
