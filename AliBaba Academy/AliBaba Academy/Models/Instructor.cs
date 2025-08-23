using System.ComponentModel.DataAnnotations.Schema;

namespace AliBaba_Academy.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string ImageUrl { get; set; } = null!;
        public int Salary { get; set; }
        public string Address { get; set; } = null!;
        public string Email { get; set; } = null!;
        public int DeptId { get; set; }
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        [InverseProperty("Instructors")]
        public virtual Course Course { get; set; } = new Course();

        [ForeignKey("DeptId")]
        [InverseProperty("Instructors")]
        public virtual Department Department { get; set; } = new Department();
    }
}
