using System.ComponentModel.DataAnnotations.Schema;

namespace AliBaba_Academy.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int Degree { get; set; }
        public int MinDegree { get; set; }
        public int DepId { get; set; }

        [ForeignKey("DepId")]
        [InverseProperty("Courses")]
        public virtual Department Department { get; set; } = new Department();

        [InverseProperty("Course")]
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

        [InverseProperty("Course")]
        public virtual ICollection<CrsResult> CrsResults { get; set; } = new List<CrsResult>();
    }
}
