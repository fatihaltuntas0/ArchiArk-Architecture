using ArchiArk.Entity.Entities;
using ArchiArk.Entity.Entities.Common;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ArchiArk.DataAccess
{
    public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser, AppRole, Guid>(options)
    {

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            foreach(var entityType in modelBuilder.Model.GetEntityTypes())
            {
                // Take an example this type
                if (typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) 
                {
                    modelBuilder.Entity(entityType.ClrType)
                        .HasQueryFilter(ConvertToDeleteFilter(entityType.ClrType));
                } 
            }
        }

        private static LambdaExpression ConvertToDeleteFilter(Type type)
        {
            var parameter = Expression.Parameter(type, "e");
            var property = Expression.Property(Expression.Convert(parameter, typeof(BaseEntity)), "IsDeleted");
            var notDeleted = Expression.Not(property);

            return Expression.Lambda(notDeleted, parameter);
        }

        public DbSet<AboutUs> Abouts { get; set; }
        public DbSet<Banner> Banners { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<News> News { get; set; }
        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectCategory> ProjectCategories { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<SocialLink> SocialLinks { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Testimonial> Testimonials { get; set; }
    }
}
