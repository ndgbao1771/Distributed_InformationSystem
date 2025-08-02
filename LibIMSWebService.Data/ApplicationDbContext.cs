using Microsoft.EntityFrameworkCore;
using LibIMSWebService.Data.Entities;

namespace LibIMSWebService.Data
{
    
        public class ApplicationDbContext : DbContext
        {
            public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
            {
            }

            // DbSets
            public DbSet<User> Users { get; set; }
            public DbSet<Book> Books { get; set; }
            public DbSet<BookLoan> BookLoans { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                // User Configuration
                modelBuilder.Entity<User>(entity =>
                {
                    entity.HasIndex(e => e.Email).IsUnique();
                 //   entity.HasIndex(e => e.Username).IsUnique();
                 //   entity.HasQueryFilter(e => !e.IsDeleted);
                });

                // Book Configuration
                modelBuilder.Entity<Book>(entity =>
                {
                   // entity.HasIndex(e => e.ISBN).IsUnique();
                   // entity.HasQueryFilter(e => !e.IsDeleted);

                    entity.Property(e => e.Price)
                        .HasColumnType("decimal(18,2)");
                });

                // BookLoan Configuration
                modelBuilder.Entity<BookLoan>(entity =>
                {
                    //entity.HasQueryFilter(e => !e.IsDeleted);

                    entity.Property(e => e.FineAmount)
                        .HasColumnType("decimal(18,2)");

                    

                    entity.HasOne(bl => bl.Book)
                        .WithMany(b => b.BookLoans)
                        .HasForeignKey(bl => bl.BookId)
                        .OnDelete(DeleteBehavior.Restrict);
                });

                // Seed Data
                SeedData(modelBuilder);
            }

        private void SeedData(ModelBuilder modelBuilder)
        {
             

        }

            public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
            {
                var entries = ChangeTracker.Entries()
                    .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
                    .Where(e => e.Entity is BaseEntity);

                foreach (var entry in entries)
                {
                    var entity = (BaseEntity)entry.Entity;

                    if (entry.State == EntityState.Added)
                    {
                        entity.CreatedAt = DateTime.UtcNow;
                       
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        entity.UpdatedAt = DateTime.UtcNow;
                        // entity.UpdatedBy = GetCurrentUserId(); // Implement this method
                    }
                }

                return await base.SaveChangesAsync(cancellationToken);
            }

     
        }
    }

// CacheLog entity
namespace LibIMSWebService.Data.Entities
{
    public class CacheLog : BaseEntity
    {
        public string Key { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty; // SET, GET, DELETE, etc.
        public string? Value { get; set; }
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime ExecutedAt { get; set; } = DateTime.UtcNow;
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMessage { get; set; }
    }
}