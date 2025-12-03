using System.ComponentModel.DataAnnotations;

namespace _07_Student_University.Models
{
    public class Student
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "姓名不能为空")]
        [StringLength(50, ErrorMessage = "姓名长度不能超过50个字符")]
        public string Name { get; set; }
        [Required(ErrorMessage = "地址不能为空")]
        [StringLength(200, ErrorMessage = "地址长度不能超过200个字符")]
        public string Address { get; set; }
        [Required]

        public int CampusId { get; set; }

        public virtual University Campus { get; set; }
    }
}