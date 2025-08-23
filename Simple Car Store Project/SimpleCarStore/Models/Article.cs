using System.ComponentModel.DataAnnotations.Schema;

namespace SimpleCarStore.Models
{
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int AdminId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("AdminId")]
        public virtual Admin Admin { get; set; } = null!;
    }
}
