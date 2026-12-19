namespace TechAdvisorAI.Domain.Common
{
    internal static class Guard
    {
        public static string Required(string? value, string fieldName, int maximumLength = int.MaxValue)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new DomainException($"{fieldName} is required.");
            }

            var result = value.Trim();
            if (result.Length > maximumLength)
            {
                throw new DomainException($"{fieldName} cannot exceed {maximumLength} characters.");
            }

            return result;
        }

        public static string CurrencyCode(string? value, string fieldName)
        {
            var result = Required(value, fieldName, 3);

            if (result.Length != 3 ||
                !result.All(char.IsAsciiLetter))
            {
                throw new DomainException(
                    $"{fieldName} must contain exactly three ASCII letters.");
            }

            return result.ToUpperInvariant();
        }

        public static DateTimeOffset ValidTimestamp(DateTimeOffset value, string fieldName, DateTimeOffset? minimum = null)
        {
            if (value == default)
            {
                throw new DomainException(
                    $"{fieldName} must be a valid timestamp.");
            }

            if (minimum.HasValue && value < minimum.Value)
            {
                throw new DomainException(
                    $"{fieldName} cannot precede the previous timestamp.");
            }

            return value;
        }

        public static string ValidSlug(string? value, string fieldName, int maximumLength)
        {
            var result = Required(value, fieldName, maximumLength).ToLowerInvariant();

            if (!result.All(c =>
                char.IsAsciiLetterOrDigit(c) || c == '-') ||
                result.StartsWith('-') ||
                result.EndsWith('-') ||
                result.Contains("--"))
            {
                throw new DomainException($"{fieldName} must contain letters, numbers and single separating hyphens.");
            }

            return result;
        }

        public static decimal NonNegative(decimal value, string fieldName)
        {
            if (value < 0)
            {
                throw new DomainException($"{fieldName} cannot be negative.");
            }

            return value;
        }

        public static int Positive(int value, string fieldName)
        {
            if (value <= 0)
            {
                throw new DomainException($"{fieldName} must be greater than zero.");
            }

            return value;
        }

        public static int NonNegative(int value, string fieldName)
        {
            if (value < 0)
            {
                throw new DomainException($"{fieldName} cannot be negative.");
            }

            return value;
        }

        public static Guid NonEmpty(Guid value, string fieldName)
        {
            if(value == Guid.Empty)
            {
                throw new DomainException($"{fieldName} cannot be empty");
            }

            return value;
        }

        public static T NotNull<T>(T? value, string fieldName) where T:class
        {
            return value ?? throw new DomainException($"{fieldName} is required.");
        }
    }
}
