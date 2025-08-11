using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.EntityConfiguration
{
    public class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.FirstName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.LastName).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Email).IsRequired().HasMaxLength(150);
            builder.Property(e => e.Gender).IsRequired().HasMaxLength(10);
            builder.Property(e => e.IsActive).IsRequired();

            builder.HasData(
                new Member(1, "John", "Doe", "johnndoe@gmail.com", "Masculino", true), 
                new Member(2, "Jane", "Doe", "janedoe@gmail.com", "Feminino", true)
            );

        }
    }
}
