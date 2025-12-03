namespace _07_Student_University.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;
    using _07_Student_University.Models;

    internal sealed class Configuration : DbMigrationsConfiguration<_07_Student_University.Models.AppDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
            AutomaticMigrationDataLossAllowed = true;
        }
        protected override void Seed(_07_Student_University.Models.AppDbContext context)
        {
            // 1. 先添加校区并保存到数据库，获取实际的Id
            var campus1 = new University { Name = "主校区" };
            var campus2 = new University { Name = "东校区" };
            var campus3 = new University { Name = "西校区" };

            context.Campuses.AddOrUpdate(c => c.Name, campus1, campus2, campus3);
            context.SaveChanges(); // 关键：先保存校区，让数据库生成Id

            // 2. 使用校区实际的Id（而非硬编码1/2/3）创建学生
            context.Students.AddOrUpdate(s => new { s.Name, s.Address },
                new Student { Name = "张三", Address = "北京市海淀区", CampusId = campus1.Id },
                new Student { Name = "李四", Address = "上海市浦东新区", CampusId = campus1.Id },
                new Student { Name = "王五", Address = "广州市天河区", CampusId = campus2.Id },
                new Student { Name = "赵六", Address = "深圳市南山区", CampusId = campus3.Id }
            );

            // 3. 保存学生数据
            context.SaveChanges();
        }
    }
}