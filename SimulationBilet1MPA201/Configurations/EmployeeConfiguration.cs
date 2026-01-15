using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SimulationBilet1MPA201.Models;

namespace SimulationBilet1MPA201.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.Property(x=>x.FullName).IsRequired().HasMaxLength(256);
        builder.Property(x=>x.ImagePath).IsRequired().HasMaxLength(512);
        builder.HasOne(x=>x.Designation).WithMany(x=>x.Employees).HasForeignKey(x=>x.DesignationId).HasPrincipalKey(x=>x.Id).OnDelete(DeleteBehavior.Restrict);
    }
}
