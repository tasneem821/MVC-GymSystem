using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_GymSystem.Entities;

namespace MVC_GymSystem.Configurations
{
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(X => X.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);


            builder.Property(X => X.Phone)
    .HasColumnType("varchar")
    .HasMaxLength(11);
            builder.ComplexProperty(x => x.Address);
            builder.HasIndex(x => x.Email);
            builder.HasIndex(x => x.Phone);
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("GymUser_EmailConstraint", "Email LIKE '_%@_%._%'");
                t.HasCheckConstraint("GymUser_PhoneConstraint", "LEN(Phone)=11 AND (Phone LIKE '012%' OR Phone LIKE '011%' OR Phone LIKE '010%'  OR Phone LIKE '015%')");
            });

        }
    }
}
