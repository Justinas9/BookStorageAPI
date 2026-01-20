using Microsoft.EntityFrameworkCore;
using BookStorageAPI.Models;

namespace BookStorageAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Book konfigūracija
            modelBuilder.Entity<Book>(entity =>
            {
                // Unique constraint ISBN'ui
                entity.HasIndex(e => e.ISBN)
                    .IsUnique()
                    .HasDatabaseName("IX_Books_ISBN");

                // Index Title'ui
                entity.HasIndex(e => e.Title)
                    .HasDatabaseName("IX_Books_Title");

                // Computed column SearchColumn
                entity.Property(e => e.SearchColumn)
                    .HasComputedColumnSql("CONCAT([ISBN], ' ', [Title])", stored: true);

                // Index SearchColumn'ui
                entity.HasIndex(e => e.SearchColumn)
                    .HasDatabaseName("IX_Books_SearchColumn");

                // Default values
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });

            // Author konfigūracija
            modelBuilder.Entity<Author>(entity =>
            {
                // Foreign Key relationship
                entity.HasOne(e => e.Book)
                    .WithMany(b => b.Authors)
                    .HasForeignKey(e => e.BookId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Authors_Books");

                // Index BookId'ui
                entity.HasIndex(e => e.BookId)
                    .HasDatabaseName("IX_Authors_BookId");
            });

            // User konfigūracija
            modelBuilder.Entity<User>(entity =>
            {
                // Unique constraint Email'ui
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");

                // Default value
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("GETUTCDATE()");
            });
        }
    }
}