using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace UnderFirePeritaje.Models.Entity
{
    public enum MeterType
    {
        [Display(Name = "Electrónico")]
        Electric = 1,

        [Display(Name = "Electromecánico")]
        Electromecanic = 2
    }

    public static class EnumExtensions
    {
        //retorna el nombre para mostrar del enum
        public static string GetDisplayName(this Enum enumValue)
        {
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString());
            if (memberInfo.Length > 0)
            {
                var displayAttr = memberInfo[0].GetCustomAttribute<DisplayAttribute>();
                if (displayAttr != null)
                    return displayAttr.Name;
            }
            return enumValue.ToString();
        }
    }

    public static class MeterTypeRules
    {
        //retorna la norma correspondiente al tipo de medidor
        public static string GetNormByMeterType(this MeterType type)
        {
            return type == MeterType.Electromecanic
                ? "IEC 62053-11"  // Electromecánico
                : "IEC 62053-21"; // Electrico
        }
    }
}