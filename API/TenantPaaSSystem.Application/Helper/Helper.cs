using TenantPaaSSystem.Domain.Entities;

namespace TenantPaaSSystem.Application.Helper
{
    public static class Helper
    {
        public static void ValidateSmtpSettings(
Dictionary<string, string> settings)
        {
            var requiredKeys = new[]
            {
        "host",
        "port",
        "username",
        "password",
        "use_ssl"
    };

            foreach (var key in requiredKeys)
            {
                if (!settings.ContainsKey(key) ||
                    string.IsNullOrWhiteSpace(
                        settings[key]))
                {
                    throw new Exception(
                        $"SMTP setting '{key}' is missing.");
                }
            }
        }
        public static void ValidateTwilioSettings(Dictionary<string, string> settings)
        {
            var requiredKeys = new[]
            {
        "account_sid",
        "auth_token",
        "from_number"
    };

            foreach (var key in requiredKeys)
            {
                if (!settings.ContainsKey(key) ||
                    string.IsNullOrWhiteSpace(
                        settings[key]))
                {
                    throw new Exception(
                        $"Twilio setting '{key}' is missing.");
                }
            }
        }
        public static string ReplaceVariables(
    string text,
    Contact contact)
        {
            return text
                .Replace("[name]",
                    contact.Name ?? "")

                .Replace("[email]",
                    contact.Email ?? "")

                .Replace("[phone]",
                    contact.PhoneNumber ?? "");
        }
    }
}
