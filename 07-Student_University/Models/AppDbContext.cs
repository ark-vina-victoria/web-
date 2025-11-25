using System.Data.Entity;

namespace _07_Student_University.Models
{
    public class AppDbContext: DbContext
    {
        public AppDbContext() : base("name=CampusConnection") { }

        public DbSet<University> Campuses { get; set; }
        public DbSet<Student> Students { get; set; }

        // 配置一对多关系
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasRequired(s => s.Campus)  
                .WithMany(c => c.Students)   
                .HasForeignKey(s => s.CampusId)
                .WillCascadeOnDelete(true); 
        }
    }
}