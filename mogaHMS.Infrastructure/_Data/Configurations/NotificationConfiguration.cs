using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Infrastructure._Data.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.ToTable("Notifications", SchemaNames.MasterData);
            builder.HasKey(n => n.Id);
            builder.Property(n => n.Text)
                .IsRequired()
                .HasMaxLength(1024);
            builder.Property(n => n.Type)
                .HasMaxLength(100);
            builder.Property(n => n.Time)
                .IsRequired();
            builder.Property(n => n.IsRead)
                .IsRequired()
                .HasDefaultValue(false);
            builder.Property(n => n.Url)
                .HasMaxLength(2048);
            builder.Property(n => n.UserId)
                .HasMaxLength(450);

        }
    }
}
