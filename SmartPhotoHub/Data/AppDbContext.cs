using Microsoft.EntityFrameworkCore;
using SmartPhotoHub.Models;
using System.Reflection.Emit;

namespace SmartPhotoHub.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Photo> Photos => Set<Photo>();
    public DbSet<PhotoTag> PhotoTags => Set<PhotoTag>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Photo>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.UrlPath).IsRequired().HasMaxLength(500);
            e.Property(p => p.Caption).HasMaxLength(2000);
        });

        builder.Entity<PhotoTag>(e =>
        {
            e.HasKey(t => t.Id);
            e.Property(t => t.Name).IsRequired().HasMaxLength(100);

            e.HasOne(t => t.Photo)
             .WithMany(p => p.Tags)
             .HasForeignKey(t => t.PhotoId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}