using Contacts.Dtos.Enums;

namespace Contacts.Dtos.Formatting;

public static class FormattingHelper
{
    public const string DATE_FORMAT = "yyyy-MM-dd";

    public static int CalculateAge(DateOnly birthDate)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        int age = today.Year - birthDate.Year;
        age -= birthDate > today.AddYears(-age) ? 1 : 0;

        return age;
    }

    public static string GenderToDisplay(Gender gender)
    {
        string? pronoun = FormattedEnums.Pronouns[gender];

        if (string.IsNullOrEmpty(pronoun))
            return $"{FormattedEnums.Genders[gender]}";
        else
            return $"{FormattedEnums.Genders[gender]} ({pronoun})";
    }

    public static string BirthDateToDisplay(DateOnly birthDate)
        => $"{birthDate.ToString(DATE_FORMAT)} ({CalculateAge(birthDate)})";

    public static string PhoneNumberToDisplay(string phoneNumber, string? phoneCode)
    {
        if (phoneNumber.StartsWith('+')) return phoneNumber;

        List<string> groups = [];

        int i = 0;
        for (; phoneNumber.Length - i > 4; i += 3)
            groups.Add(phoneNumber.Substring(i, 3));
        groups.Add(phoneNumber[i..]);

        phoneNumber = string.Join(' ', groups);

        return phoneCode == null ? phoneNumber : $"{phoneCode} {phoneNumber}";
    }
}
