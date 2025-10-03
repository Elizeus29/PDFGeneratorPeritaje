using System;
using System.Globalization;

namespace UnderFireDesktop.Utils;

public class NumberFormat
{
    public static string PDFDoubleFormat(double? number)
    {
        try
        {
            if (number == null) return "-";

            return number?.ToString("F2", CultureInfo.InvariantCulture);
        }
        catch (Exception e)
        {
            return "-";
        }
    }
}

    