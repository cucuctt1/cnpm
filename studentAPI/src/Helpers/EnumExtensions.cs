namespace StudentAPI.Helpers;

public static class EnumExtensions
{
    public static bool IsOneOf(this string? value, params string[] allowed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        return allowed.Any(role => string.Equals(role, value, StringComparison.OrdinalIgnoreCase));
    }
}
