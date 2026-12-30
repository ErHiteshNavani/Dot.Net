namespace Personnel.Service.Data;

public class Employee
{
    public int Id { get; set; }
    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;
    public required string EmployeeNumber { get; set; }
    public required string Department { get; set; }
    public required string JobTitle { get; set; }
    public DateOnly HireDate { get; set; }
    public decimal Salary { get; set; }
}
