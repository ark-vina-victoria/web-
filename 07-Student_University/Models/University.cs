using System.Collections.Generic;

namespace _07_Student_University.Models
{
    public class University
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Student> Students { get; set; }
    }
}