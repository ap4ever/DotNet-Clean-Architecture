using EmployeeManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EmployeeManagement.Infrastructure.Persistence.Configurations;

public sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("Employees");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id)
            .ValueGeneratedOnAdd();

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(255);

        builder.HasIndex(e => e.Email)
            .IsUnique();

        builder.Property(e => e.Salary)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.Age)
            .IsRequired();

        builder.ComplexProperty(e => e.PhoneNumber, phoneBuilder =>
        {
            phoneBuilder.IsRequired();

            phoneBuilder.Property(p => p.CountryCode)
                .HasColumnName("CountryCode")
                .HasMaxLength(10)
                .IsRequired();

            phoneBuilder.Property(p => p.Number)
                .HasColumnName("PhoneNumber")
                .HasMaxLength(30)
                .IsRequired();
        });
    }
}
