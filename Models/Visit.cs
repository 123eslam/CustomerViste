using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VisitApp.Models
{
    public class Visit
    {
        public int Id { get; set; }

        [Display(Name = "العميل")]
        [Required(ErrorMessage = "اختيار العميل مطلوب")]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [Display(Name = "تاريخ الزيارة")]
        public DateTime VisitDate { get; set; } = DateTime.Now;

        [Display(Name = "نوع الزيارة")]
        public VisitType VisitType { get; set; }

        [Display(Name = "سبب الزيارة")]
        public string Reason { get; set; }

        [Display(Name = "ما تم تنفيذه")]
        public string WorkDone { get; set; }

        [Display(Name = "نتيجة الزيارة")]
        public VisitResult Result { get; set; }

        [Display(Name = "هل يوجد منتج منافس؟")]
        public bool HasCompetitor { get; set; }

        [Display(Name = "توجد فرصة بيع؟")]
        public bool HasSaleOpportunity { get; set; }

        [Display(Name = "رضا العميل")]
        public SatisfactionLevel Satisfaction { get; set; }
        public List<VisitImage> Images { get; set; } = new();
    }
}
