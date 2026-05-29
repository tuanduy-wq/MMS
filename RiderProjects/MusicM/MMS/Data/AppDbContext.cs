using Microsoft.EntityFrameworkCore;
using MMS.Models;

namespace MMS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Song> Songs { get; set; } = null!;
    public DbSet<Singer> Singers { get; set; } = null!;
    public DbSet<Composer> Composers { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Song>()
            .HasOne(s => s.Singer)
            .WithMany(a => a.Songs)
            .HasForeignKey(s => s.SingerId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Song>()
            .HasOne(s => s.Composer)
            .WithMany(c => c.Songs)
            .HasForeignKey(s => s.ComposerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}