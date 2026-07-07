using System.ComponentModel.DataAnnotations.Schema;

namespace VisitApp.Models
{
    public class VisitImage
    {
        public int Id { get; set; }

        public int VisitId { get; set; }

        [ForeignKey("VisitId")]
        public Visit? Visit { get; set; }

        public string ImagePath { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.Now;
    }
}
