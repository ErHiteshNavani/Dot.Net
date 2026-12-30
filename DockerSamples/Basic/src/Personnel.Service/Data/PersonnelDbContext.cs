using Microsoft.EntityFrameworkCore;

namespace Personnel.Service.Data;

public class PersonnelDbContext(DbContextOptions<PersonnelDbContext> options) : DbContext(options)
{
    public DbSet<Person> Persons => Set<Person>();
    public DbSet<Employee> Employees => Set<Employee>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(person =>
        {
            // NOCASE makes both the unique index and equality checks case-insensitive.
            person.Property(p => p.Email).UseCollation("NOCASE");
            person.HasIndex(p => p.Email).IsUnique();
        });

        modelBuilder.Entity<Employee>(employee =>
        {
            employee.Property(e => e.EmployeeNumber).UseCollation("NOCASE");
            employee.HasIndex(e => e.EmployeeNumber).IsUnique();
            employee.HasIndex(e => e.PersonId).IsUnique();

            employee.HasOne(e => e.Person)
                .WithOne(p => p.Employee)
                .HasForeignKey<Employee>(e => e.PersonId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
