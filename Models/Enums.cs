using System.ComponentModel.DataAnnotations;

namespace VisitApp.Models
{
    public enum VisitType
    {
        [Display(Name = "صيانة")]
        Maintenance,

        [Display(Name = "شكوى")]
        Complaint,

        [Display(Name = "متابعة")]
        FollowUp,

        [Display(Name = "تركيب")]
        Installation,

        [Display(Name = "تدريب")]
        Training
    }

    public enum VisitResult
    {
        [Display(Name = "تم الحل")]
        Resolved,

        [Display(Name = "يحتاج متابعة")]
        NeedsFollowUp,

        [Display(Name = "يحتاج قطع غيار")]
        NeedsSpareParts,

        [Display(Name = "لم يتم الحل")]
        NotResolved
    }

    public enum CompetitorReason
    {
        [Display(Name = "السعر")]
        Price,

        [Display(Name = "الجودة")]
        Quality,

        [Display(Name = "التوفر")]
        Availability,

        [Display(Name = "خدمة أفضل")]
        BetterService,

        [Display(Name = "أخرى")]
        Other
    }

    public enum SatisfactionLevel
    {
        [Display(Name = "راضٍ")]
        Satisfied,

        [Display(Name = "مقبول")]
        Neutral,

        [Display(Name = "غير راضٍ")]
        Unsatisfied
    }
}
