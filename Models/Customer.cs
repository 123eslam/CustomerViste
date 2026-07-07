using System.ComponentModel.DataAnnotations;

namespace VisitApp.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم العميل مطلوب")]
        [Display(Name = "اسم العميل")]
        public string Name { get; set; }

        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; }

        [Display(Name = "العنوان")]
        public string Address { get; set; }
        public List<Visit> Visits { get; set; } = new();
    }
}
