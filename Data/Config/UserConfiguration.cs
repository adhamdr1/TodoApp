using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Todoo_List.Entities;

namespace Todoo_List.Data.Config
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {

            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder.Property(a => a.FName)
                .HasColumnName("FirstName")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.LName)
                .HasColumnName("LastName")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.Email)
                .HasColumnName("Email")
                .HasColumnType("varchar")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.UserName)
                .HasColumnName("UserName")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.Password)
                .HasColumnName("Password")
                .HasColumnType("varchar")
                .HasMaxLength(6)
                .IsRequired();

            builder.Property(a => a.Phone)
                .HasColumnName("Phone")
                .HasColumnType("varchar")
                .HasMaxLength(11)
                .IsRequired(false);

            builder.HasIndex(u => u.Email).IsUnique(); // لتجنب تكرار البريد الإلكتروني
            builder.HasIndex(u => u.UserName).IsUnique();

            builder.ToTable("Users");
        }
    }
}
