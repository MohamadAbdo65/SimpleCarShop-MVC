using System.ComponentModel.DataAnnotations.Schema;

namespace AliBaba_Academy.Models
{
    public class CrsResult
    {
        public int Id { get; set; }
        public int Degree { get; set; }
        public int TraineeId { get; set; }
        public int CourseId { get; set; }

        [ForeignKey("CourseId")]
        [InverseProperty("CrsResults")]
        public virtual Course Course { get; set; } = new Course();

        [ForeignKey("TraineeId")]
        [InverseProperty("CrsResults")]
        public virtual Trainee Trainee { get; set; } = new Trainee();
    }
}
