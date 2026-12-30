using System.ComponentModel.DataAnnotations;

namespace Personnel.Contracts;

/// <summary>Body of POST and PUT /api/persons.</summary>
public sealed record PersonRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; init; } = "";

    [Required, StringLength(100)]
    public string LastName { get; init; } = "";

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; init; } = "";

    [Required]
    public DateOnly? DateOfBirth { get; init; }
}

public sealed record PersonResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    DateOnly DateOfBirth);
