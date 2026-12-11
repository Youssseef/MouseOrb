using System;
using System.Collections.Generic;
using System.IO;
using MouseOrb.Models;
using MouseOrb.Services;
using Xunit;

namespace MouseOrb.Core.Tests
{
    public class BackupServiceTests
    {
        [Fact]
        public void ExportAll_GeneratesCompletePackageWithProfilesAndMacros()
        {
            var tempFile = Path.Combine(Path.GetTempPath(), $"backup_test_{Guid.NewGuid():N}.json");
            try
            {
                // Ensure at least 1 macro exists in current settings
                SettingsService.Current.Macros = new List<CustomMacroDefinition>
                {
                    new CustomMacroDefinition
                    {
                        Name = "Test Unit Macro",
                        Steps = new List<MacroStep>
                        {
                            new MacroStep { Type = MacroStepType.Key, Value = "Ctrl+C" }
                        }
                    }
                };
                SettingsService.Save();

                SettingsService.ExportAll(tempFile);
                Assert.True(File.Exists(tempFile));

                var content = File.ReadAllText(tempFile);
                Assert.Contains("\"Profiles\":", content);
                Assert.Contains("\"Macros\":", content);
                Assert.Contains("Test Unit Macro", content);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        [Fact]
        public void ImportPackage_MergeAndReplaceModesFunctionCorrectly()
        {
            var tempFile = Path.Combine(Path.GetTempPath(), $"backup_import_test_{Guid.NewGuid():N}.json");
            try
            {
                var package = new MouseOrbBackupPackage
                {
                    Version = "2.0",
                    ExportedAt = DateTime.UtcNow,
                    Profiles = new List<Profile>
                    {
                        new Profile { Name = "Imported Workspace Alpha", ThemeColor = "#22D3EE" },
                        new Profile { Name = "Imported Workspace Beta", ThemeColor = "#7C3AED" }
                    },
                    Macros = new List<CustomMacroDefinition>
                    {
                        new CustomMacroDefinition { Name = "Imported Macro 1" }
                    }
                };

                var json = System.Text.Json.JsonSerializer.Serialize(package, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(tempFile, json);

                // 1. Test Merge
                int initialProfileCount = SettingsService.Current.Profiles.Count;
                bool mergeSuccess = SettingsService.ImportPackage(tempFile, replace: false);
                Assert.True(mergeSuccess);
                Assert.True(SettingsService.Current.Profiles.Count >= initialProfileCount + 2);
                Assert.Contains(SettingsService.Current.Macros, m => m.Name == "Imported Macro 1");

                // 2. Test Replace
                bool replaceSuccess = SettingsService.ImportPackage(tempFile, replace: true);
                Assert.True(replaceSuccess);
                Assert.Equal(2, SettingsService.Current.Profiles.Count);
                Assert.Equal("Imported Workspace Alpha", SettingsService.Current.Profiles[0].Name);
                Assert.Equal("Imported Workspace Beta", SettingsService.Current.Profiles[1].Name);
                Assert.Single(SettingsService.Current.Macros);
                Assert.Equal("Imported Macro 1", SettingsService.Current.Macros[0].Name);
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
                SettingsService.ResetToDefaults();
            }
        }

        [Fact]
        public void ImportPackage_LegacySingleProfileCompatibility()
        {
            var tempFile = Path.Combine(Path.GetTempPath(), $"legacy_profile_{Guid.NewGuid():N}.json");
            try
            {
                var legacyProfile = new Profile
                {
                    Name = "Legacy Single Profile",
                    ThemeColor = "#10B981",
                    Items = new List<OrbMenuItem>
                    {
                        new OrbMenuItem { Label = "Test Action", ActionData = "test" }
                    }
                };
                SettingsService.ExportProfile(legacyProfile, tempFile);

                int preCount = SettingsService.Current.Profiles.Count;
                bool success = SettingsService.ImportPackage(tempFile, replace: false);
                Assert.True(success);
                Assert.Equal(preCount + 1, SettingsService.Current.Profiles.Count);
                Assert.Contains(SettingsService.Current.Profiles, p => p.Name == "Legacy Single Profile");
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
                SettingsService.ResetToDefaults();
            }
        }
    }
}
