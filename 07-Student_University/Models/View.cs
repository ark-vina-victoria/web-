using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _07_Student_University.Models
{
    public class StudentFilterViewModel
    {
        public string SearchTerm { get; set; }  // 用于搜索学生姓名或地址

        public int? CampusId { get; set; }      // 用于筛选特定校区

        public List<University> Campuses { get; set; }  // 所有校区列表

        public List<Student> Results { get; set; }      // 筛选结果
    }
}