using System.ComponentModel.DataAnnotations;

namespace UnderFirePeritaje.Models.Entity
{
    public enum TestStatus
    {
        [Display(Name = "N/R")]
        NotExecuted = 0,

        [Display(Name = "Aprobado")]
        Approved = 1,

        [Display(Name = "Rechazado")]
        Rejected = 2,

        [Display(Name = "N/A")]
        NotApply = 3
    }
}