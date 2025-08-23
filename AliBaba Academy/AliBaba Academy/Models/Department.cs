using System.ComponentModel.DataAnnotations.Schema;

namespace AliBaba_Academy.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Manager { get; set; } = null!;

        [InverseProperty("Department")]
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();

        [InverseProperty("Department")] 
        public virtual ICollection<Trainee> Trainees { get; set; } = new List<Trainee>();
    
        [InverseProperty("Department")]
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}
