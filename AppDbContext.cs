

using Microsoft.EntityFrameworkCore;
using EfMigrationsDemo.Models;

namespace EfMigrationsDemo
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<Post> Posts => Set<Post>();
        public DbSet<Comment> Comments => Set<Comment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Blog>(e =>
            {
                e.ToTable("Blogs");
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(200).IsRequired();
                e.HasMany(x => x.Posts).WithOne(x => x.Blog)
                    .HasForeignKey(x => x.BlogId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.Name);
            });

            modelBuilder.Entity<Post>(e =>
            {
                e.ToTable("Posts");
                e.HasKey(x => x.Id);
                e.Property(x => x.Title).HasMaxLength(200).IsRequired();
                e.Property(x => x.Content).IsRequired();
                e.Property(x => x.CreatedAt).IsRequired();
                e.HasMany(x => x.Comments).WithOne(x => x.Post)
                    .HasForeignKey(x => x.PostId).OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(x => x.CreatedAt);
                e.HasIndex(x => x.Title);
            });

            modelBuilder.Entity<Comment>(e =>
            {
                e.ToTable("Comments");
                e.HasKey(x => x.Id);
                e.Property(x => x.Author).HasMaxLength(120).HasDefaultValue("Anonim");
                e.Property(x => x.Text).IsRequired();
                e.Property(x => x.CreatedAt).IsRequired();
                e.HasIndex(x => x.PostId);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
