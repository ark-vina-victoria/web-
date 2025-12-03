using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace _07_Student_University.Models
{
    public class University
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "校区名称不能为空")]
        [StringLength(100, ErrorMessage = "校区名称长度不能超过100个字符")]
        public string Name { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}