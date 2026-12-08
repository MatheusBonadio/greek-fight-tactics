using System;

namespace Game.Core
{
    public static class OpenAiKeys
    {
        public const string Prefix = "sk-";
        public const int MinimumLength = 20;
        public const int MaximumLength = 400;
        public const int VisibleTail = 4;
        public const string Ellipsis = "…";

        public static bool IsSet(string key) => !string.IsNullOrEmpty(key);

        public static bool TryNormalize(string candidate, out string key)
        {
            key = null;
            if (candidate == null)
            {
                return false;
            }

            var trimmed = candidate.Trim();
            if (trimmed.Length < MinimumLength || trimmed.Length > MaximumLength || !trimmed.StartsWith(Prefix, StringComparison.Ordinal))
            {
                return false;
            }

            foreach (var character in trimmed)
            {
                if (!IsKeyCharacter(character))
                {
                    return false;
                }
            }

            key = trimmed;
            return true;
        }

        public static string Mask(string key) =>
            IsSet(key) && key.Length > VisibleTail ? Ellipsis + key.Substring(key.Length - VisibleTail) : string.Empty;

        private static bool IsKeyCharacter(char character) =>
            character is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '-' or '_';
    }
}
