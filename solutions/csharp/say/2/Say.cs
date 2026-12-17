using System;
using System.Text;

public static class Say
{
    static readonly string[] ones_names = [null, "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" ];
    static readonly string[] teens_names = [null, "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" ];
    static readonly string[] tens_names = [null, "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" ];
    public static string InEnglish(long number)
    {
        if (number < 0 || number >= 1_000_000_000_000)
            throw new ArgumentOutOfRangeException();

        StringBuilder sb = new StringBuilder();
        sb.Append(ConvertThousandUnits(ref number, 1_000_000_000, "billion"));
        sb.Append(ConvertThousandUnits(ref number, 1_000_000, "million"));
        sb.Append(ConvertThousandUnits(ref number, 1_000, "thousand"));
        sb.Append(ConvertHundredsTensOnes(number));

        if (number == 0 && sb.Length == 0)
            return "zero";

        return sb.ToString().TrimEnd();
    }

    private static string ConvertThousandUnits(ref long number, long multiplier, string units)
    {
        string result = string.Empty;

        if (number >= multiplier)
        {
            result = ConvertHundredsTensOnes(number / multiplier) + $" {units} ";
            number %= multiplier;
        }

        return result;
    }

    private static string ConvertHundredsTensOnes(long number)
    {
        StringBuilder sb = new StringBuilder();

        if (number >= 100)
        {
            sb.Append($"{ones_names[number / 100]} hundred ");
            number %= 100;
        }

        if (number >= 20)
        {
            sb.Append(tens_names[number / 10]);
            number %= 10;
        }

        if (number >= 10)
        {
            return teens_names[number - 10];
        }

        if (number > 0)
        {
            if (sb.Length > 0)
                sb.Append($"-{ones_names[number]}");
            else
                sb.Append(ones_names[number]);
        }

        return sb.ToString().TrimEnd();
    }
}