using System.Windows;
using MouseOrb.Services;
using Xunit;

namespace MouseOrb.Core.Tests
{
    [Collection("Localization")]
    public class LocalizationTests
    {
        [Fact]
        public void TranslationCatalog_Has100PercentKeyParityBetweenEnglishAndArabic()
        {
            var enKeys = TranslationCatalog.English.Keys;
            var arKeys = TranslationCatalog.Arabic.Keys;

            Assert.NotEmpty(enKeys);
            Assert.NotEmpty(arKeys);

            // Ensure every English key exists in Arabic (Zero missing translations!)
            foreach (var key in enKeys)
            {
                Assert.True(TranslationCatalog.Arabic.ContainsKey(key), $"Missing Arabic translation for key: '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(TranslationCatalog.Arabic[key]), $"Arabic translation is empty for key: '{key}'");
            }

            // Ensure every Arabic key exists in English
            foreach (var key in arKeys)
            {
                Assert.True(TranslationCatalog.English.ContainsKey(key), $"Missing English translation for key: '{key}'");
                Assert.False(string.IsNullOrWhiteSpace(TranslationCatalog.English[key]), $"English translation is empty for key: '{key}'");
            }
        }

        [Fact]
        public void LocalizationService_SwitchesLanguageAndFlowDirection()
        {
            LocalizationService.SetLanguage("en");
            Assert.False(LocalizationService.IsArabic);
            Assert.Equal(FlowDirection.LeftToRight, LocalizationService.CurrentFlowDirection);
            Assert.Equal("Single Orbit (8)", LocalizationService.Get("SingleOrbit"));

            LocalizationService.SetLanguage("ar");
            Assert.True(LocalizationService.IsArabic);
            Assert.Equal(FlowDirection.RightToLeft, LocalizationService.CurrentFlowDirection);
            Assert.Equal("مدار أحادي (8)", LocalizationService.Get("SingleOrbit"));

            // Reset back to English
            LocalizationService.SetLanguage("en");
        }

        [Fact]
        public void LocalizationService_FormatsArgumentsCorrectly()
        {
            LocalizationService.SetLanguage("en");
            string enFormatted = LocalizationService.Get("ModeHover", 600);
            Assert.Equal("Mode: Hover (600ms)", enFormatted);

            LocalizationService.SetLanguage("ar");
            string arFormatted = LocalizationService.Get("ModeHover", 600);
            Assert.Equal("الوضع: التمرير (600 مللي ثانية)", arFormatted);

            LocalizationService.SetLanguage("en");
        }

        [Fact]
        public void LocalizationService_FallsBackToKeyIfNotFound()
        {
            string nonExistent = LocalizationService.Get("non_existent_key_12345");
            Assert.Equal("non_existent_key_12345", nonExistent);
        }

        [Fact]
        public void PresetTranslations_ReturnsBilingualValues()
        {
            LocalizationService.SetLanguage("en");
            Assert.Equal("Play / Pause Media", PresetTranslations.GetLabel("audio_play_pause", ""));
            Assert.Equal("Media & Sound", PresetTranslations.GetCategory("Media & Sound"));

            LocalizationService.SetLanguage("ar");
            Assert.Equal("تشغيل / إيقاف الوسائط", PresetTranslations.GetLabel("audio_play_pause", ""));
            Assert.Equal("الوسائط والصوت", PresetTranslations.GetCategory("Media & Sound"));

            LocalizationService.SetLanguage("en");
        }
    }
}
