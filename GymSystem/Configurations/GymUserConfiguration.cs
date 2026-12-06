using GymSystem.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymSystem.Configurations
{
    public class GymUserConfiguration<TUser> : IEntityTypeConfiguration<TUser> where TUser : GymUser
    {
        public void Configure(EntityTypeBuilder<TUser> builder)
        {
            builder.Property(U => U.Name).HasColumnType("varchar(50)");
            builder.Property(U => U.Email).HasColumnType("varchar(100)");
            builder.Property(U => U.phone).HasColumnType("varchar(11)");
            builder.ComplexProperty(U => U.Address);


            builder.HasIndex(u => u.Email).IsUnique();
            builder.HasIndex(u => u.phone).IsUnique();

            builder.ToTable(x =>
            {
                x.HasCheckConstraint("ck_EmailConstraint", "Email like '_%@_%._%'");
                x.HasCheckConstraint("ck_PhoneConstraint", "Len(Phone) =11 And (Phone like '010%' or Phone like '011%' or Phone like '012%' or Phone like '015%')");




            });


        }


    }
}
