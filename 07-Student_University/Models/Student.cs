namespace _07_Student_University.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public int CampusId { get; set; }

        public virtual University Campus { get; set; }
    }
}