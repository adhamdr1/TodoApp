
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Todoo_List.Entities;

namespace Todoo_List.Data.Config
{
    public class MissionConfiguration : IEntityTypeConfiguration<Mission>
    {
        public void Configure(EntityTypeBuilder<Mission> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd()
                .IsRequired();

            builder.Property(a => a.Title)
                .HasColumnName("MissionTitle")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.Description)
                .HasColumnName("MissionDescription")
                .HasColumnType("varchar")
                .HasMaxLength(200)
                .IsRequired();

            builder.Property(x => x.IsCompleted)
                .HasColumnName("IsCompleted")
                .HasColumnType("bit")
                .IsRequired();

            builder.Property(x => x.CreatedAt)
                .HasColumnName("CreatedAt")
                .HasColumnType("datetime")
                .IsRequired();

            builder.Property(x => x.Deadline)
                .HasColumnName("Deadline")
                .HasColumnType("datetime")
                .IsRequired();

            builder.Property(x => x.FinishedAt)
                .HasColumnName("FinishedAt")
                .HasColumnType("datetime")
                .IsRequired(false);

            builder.HasOne(m => m.User)
               .WithMany(u => u.Missions)
               .HasForeignKey(m => m.UserId)
               .IsRequired()
               .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(m => m.IsCompleted); // للبحث السريع عن المهام المكتملة
            builder.HasIndex(m => m.Deadline);

            builder.ToTable("Missions");
        }
    }
}
