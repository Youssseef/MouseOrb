using System;
using System.Windows;
using FlowDirection = System.Windows.FlowDirection;

namespace MouseOrb.Services
{
    public static class LocalizationService
    {
        private static string? _overrideLanguage;
        public static event Action? LanguageChanged;

        public static string CurrentLanguage
        {
            get => _overrideLanguage ?? SettingsService.Current.Language ?? "en";
            set
            {
                _overrideLanguage = value;
                if (SettingsService.Current.Language != value)
                {
                    SettingsService.Current.Language = value;
                    SettingsService.Save();
                    LanguageChanged?.Invoke();
                }
            }
        }

        public static bool IsArabic => string.Equals(CurrentLanguage, "ar", StringComparison.OrdinalIgnoreCase);

        public static FlowDirection CurrentFlowDirection => IsArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

        public static string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return "";

            var dict = IsArabic ? TranslationCatalog.Arabic : TranslationCatalog.English;
            if (dict.TryGetValue(key, out var val)) return val;

            if (TranslationCatalog.English.TryGetValue(key, out var fallback)) return fallback;

            return key;
        }

        public static string Get(string key, params object[] args)
        {
            string template = Get(key);
            try
            {
                return string.Format(template, args);
            }
            catch
            {
                return template;
            }
        }

        public static void SetLanguage(string lang) => CurrentLanguage = lang;
    }
}
