using ClubAccounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubAccounting.Infrastructure.Persistence.Configurations;

public class UserPhotoConfiguration : IEntityTypeConfiguration<UserPhoto>
{
    public void Configure(EntityTypeBuilder<UserPhoto> builder)
    {
        builder.ToTable("UserPhotos");
        builder.Property(photo => photo.RowVersion).IsRowVersion();
        builder.Property(photo => photo.ContentType).HasMaxLength(UserPhoto.ContentTypeMaxLength).IsRequired();
        builder.Property(photo => photo.Content).IsRequired();
        builder.HasIndex(photo => photo.UserId).IsUnique();
        builder.HasOne<User>()
            .WithMany()
            .HasForeignKey(photo => photo.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
