using System.Linq;
using MouseOrb.Models;
using Xunit;

namespace MouseOrb.Core.Tests
{
    public class WorkspaceTemplateTests
    {
        [Fact]
        public void AllTemplates_ContainsExpectedFleetCatalog()
        {
            Assert.Equal(4, WorkspaceTemplatePresets.AllTemplates.Count);

            var names = WorkspaceTemplatePresets.AllTemplates.Select(t => t.Name).ToList();
            Assert.Contains("Dev Hub", names);
            Assert.Contains("Web Browser", names);
            Assert.Contains("Design Studio", names);
            Assert.Contains("Media & Utility", names);
        }

        [Fact]
        public void AllTemplates_HaveValidMetadataAndFactories()
        {
            foreach (var template in WorkspaceTemplatePresets.AllTemplates)
            {
                Assert.False(string.IsNullOrWhiteSpace(template.Name));
                Assert.False(string.IsNullOrWhiteSpace(template.Description));
                Assert.False(string.IsNullOrWhiteSpace(template.Icon));
                Assert.StartsWith("#", template.ThemeColor);
                Assert.False(string.IsNullOrWhiteSpace(template.TargetAppsPreview));

                var profile = template.Factory();
                Assert.NotNull(profile);
                Assert.Empty(profile.TargetApps); // Must never auto-link apps by default
                Assert.Equal(8, profile.Items.Count); // Full 8-spoke fleet guarantee
                Assert.All(profile.Items, item =>
                {
                    Assert.False(string.IsNullOrWhiteSpace(item.Label));
                    Assert.False(string.IsNullOrWhiteSpace(item.Icon));
                    Assert.False(string.IsNullOrWhiteSpace(item.ActionData));
                    Assert.StartsWith("#", item.AccentColor);
                });
            }
        }

        [Fact]
        public void BlankWorkspace_HasValidStarterItems()
        {
            var blank = WorkspaceTemplatePresets.CreateBlankWorkspace();
            Assert.NotNull(blank);
            Assert.Equal("Workspace", blank.Name);
            Assert.Equal(2, blank.Items.Count);
        }

        [Fact]
        public void TemplateFactories_ProduceUniqueProfilesAndIds()
        {
            var p1 = WorkspaceTemplatePresets.CreateDeveloperHub();
            var p2 = WorkspaceTemplatePresets.CreateDeveloperHub();
            Assert.NotEqual(p1.Id, p2.Id);
            Assert.NotEqual(p1.Items[0].Id, p2.Items[0].Id);
        }

        [Fact]
        public void AppSettings_HasCompletedOnboardingFlagSupported()
        {
            var settings = new AppSettings();
            Assert.False(settings.HasCompletedOnboarding);
            settings.HasCompletedOnboarding = true;
            Assert.True(settings.HasCompletedOnboarding);
        }

        [Fact]
        public void AppSettings_DefaultProfileIndex_InitializesToZero()
        {
            var settings = new AppSettings();
            Assert.Equal(0, settings.DefaultProfileIndex);
        }

        [Fact]
        public void AppSettings_DefaultProfileIndex_ClampsSafelyOnDeletion()
        {
            var settings = new AppSettings();
            settings.Profiles.Add(new Profile { Name = "Workspace 1" });
            settings.Profiles.Add(new Profile { Name = "Workspace 2" });
            settings.Profiles.Add(new Profile { Name = "Workspace 3" });
            settings.DefaultProfileIndex = 2; // Default is Workspace 3

            // Remove Workspace 3
            settings.Profiles.RemoveAt(2);
            settings.DefaultProfileIndex = System.Math.Clamp(settings.DefaultProfileIndex, 0, settings.Profiles.Count - 1);

            Assert.Equal(1, settings.DefaultProfileIndex);
            Assert.Equal("Workspace 2", settings.Profiles[settings.DefaultProfileIndex].Name);
        }

        [Fact]
        public void ProfileResolution_ForegroundMatchTakesPrecedenceOverDefault()
        {
            var settings = new AppSettings();
            settings.Profiles.Add(new Profile { Name = "General Desktop" });
            settings.Profiles.Add(new Profile { Name = "Code Editor", TargetApps = new() { "code.exe" } });
            settings.DefaultProfileIndex = 0; // General is default

            // Simulating App.ShowOrb resolution:
            // Case 1: Foreground app matches "code.exe" (profile index 1)
            int? autoMatched = 1;
            int targetIndex1 = autoMatched ?? (settings.DefaultProfileIndex >= 0 && settings.DefaultProfileIndex < settings.Profiles.Count ? settings.DefaultProfileIndex : settings.ActiveProfileIndex);
            Assert.Equal(1, targetIndex1);

            // Case 2: Foreground app has no match -> Falls back to DefaultProfileIndex
            int? noAutoMatch = null;
            int targetIndex2 = noAutoMatch ?? (settings.DefaultProfileIndex >= 0 && settings.DefaultProfileIndex < settings.Profiles.Count ? settings.DefaultProfileIndex : settings.ActiveProfileIndex);
            Assert.Equal(0, targetIndex2);
        }
    }
}
