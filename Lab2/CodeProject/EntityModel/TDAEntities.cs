using System;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;

namespace EntityModel
{
    public class TDAEntities : DbContext
    {
        public TDAEntities() : base("name=TDAEntities")
        {
            // Disable lazy loading for better performance control
            Configuration.LazyLoadingEnabled = false;
            
            // Enable proxy creation for change tracking
            Configuration.ProxyCreationEnabled = true;
            
            // Disable initializer to prevent automatic database creation
            Database.SetInitializer<TDAEntities>(null);
        }

        // DbSets representing tables in the database
        public virtual DbSet<Blog> Blogs { get; set; }
        public virtual DbSet<Post> Posts { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Remove pluralizing table name convention
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // Configure Blog entity
            modelBuilder.Entity<Blog>()
                .HasKey(b => b.BlogId)
                .Property(b => b.Title)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<Blog>()
                .Property(b => b.Description)
                .IsRequired()
                .HasMaxLength(500);

            modelBuilder.Entity<Blog>()
                .Property(b => b.Author)
                .HasMaxLength(100);

            // Configure Post entity
            modelBuilder.Entity<Post>()
                .HasKey(p => p.PostId)
                .Property(p => p.Title)
                .IsRequired()
                .HasMaxLength(255);

            modelBuilder.Entity<Post>()
                .Property(p => p.Content)
                .IsRequired();

            modelBuilder.Entity<Post>()
                .Property(p => p.Author)
                .HasMaxLength(100);

            modelBuilder.Entity<Post>()
                .Property(p => p.Summary)
                .HasMaxLength(500);

            modelBuilder.Entity<Post>()
                .Property(p => p.Tags)
                .HasMaxLength(255);

            // Configure relationships
            modelBuilder.Entity<Post>()
                .HasRequired(p => p.Blog)
                .WithMany(b => b.Posts)
                .HasForeignKey(p => p.BlogId)
                .WillCascadeOnDelete(false);

            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges()
        {
            try
            {
                // Update ModifiedDate for modified entities
                var modifiedEntries = ChangeTracker.Entries()
                    .Where(x => x.Entity is Blog || x.Entity is Post)
                    .Where(x => x.State == EntityState.Modified);

                foreach (var entry in modifiedEntries)
                {
                    if (entry.Entity is Blog blog)
                    {
                        blog.ModifiedDate = DateTime.Now;
                    }
                    else if (entry.Entity is Post post)
                    {
                        post.ModifiedDate = DateTime.Now;
                    }
                }

                return base.SaveChanges();
            }
            catch (Exception ex)
            {
                // Log the exception (you can implement logging here)
                throw new Exception("Error saving changes to database", ex);
            }
        }
    }
}
