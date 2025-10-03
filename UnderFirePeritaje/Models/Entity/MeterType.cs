using System.ComponentModel.DataAnnotations;

namespace UnderFirePeritaje.Models.Entity
{
    public enum MeterType
    {
        [Display(Name = "Electrónico")]
        Electric = 1,

        [Display(Name = "Electromecánico")]
        Electromecanic = 2
    }
}