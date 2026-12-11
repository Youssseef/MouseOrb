using System.Collections.Generic;
using MouseOrb.Core;
using MouseOrb.Models;
using MouseOrb.Services;
using Xunit;

namespace MouseOrb.Core.Tests
{
    public class SystemActionTests
    {
        [Theory]
        [InlineData(0xAD, true)]  // Mute
        [InlineData(0xAE, true)]  // Volume Down
        [InlineData(0xAF, true)]  // Volume Up
        [InlineData(0xB0, true)]  // Media Next
        [InlineData(0xB1, true)]  // Media Prev
        [InlineData(0xB2, true)]  // Media Stop
        [InlineData(0xB3, true)]  // Media Play/Pause
        [InlineData(0xA6, true)]  // Browser Back
        [InlineData(0xA7, true)]  // Browser Forward
        [InlineData(0xA8, true)]  // Browser Refresh
        [InlineData(0x2C, true)]  // PrintScreen
        [InlineData(0x5B, true)]  // Windows Key
        [InlineData(0x41, false)] // Key 'A' (Normal key)
        [InlineData(0x11, false)] // Ctrl (Normal modifier)
        public void ActionExecutor_IsExtended_ReturnsExpectedFlags(ushort vk, bool expectedExtended)
        {
            bool isExt = ActionExecutor.IsExtended(vk);
            Assert.Equal(expectedExtended, isExt);
        }

        [Fact]
        public void SettingsService_MigratesAndFlattensFolders()
        {
            var appSettings = new AppSettings
            {
                Profiles = new List<Profile>
                {
                    new Profile
                    {
                        Name = "Test Profile",
                        Items = new List<OrbMenuItem>
                        {
                            new OrbMenuItem
                            {
                                Label = "Clipboard",
                                ActionType = ActionType.Folder,
                                SubItems = new List<OrbMenuItem>
                                {
                                    new OrbMenuItem { Label = "Copy", ActionData = "clipboard_copy" }
                                }
                            },
                            new OrbMenuItem
                            {
                                Label = "Task Mgr",
                                ActionData = "launch_task_manager"
                            },
                            new OrbMenuItem
                            {
                                Label = "Settings",
                                ActionData = "open_mouseorb_settings"
                            }
                        }
                    }
                }
            };

            // Invoke private MigrateSettings via reflection or verify structure logic
            var method = typeof(SettingsService).GetMethod("MigrateSettings", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static);
            Assert.NotNull(method);
            method.Invoke(null, new object[] { appSettings });

            var item0 = appSettings.Profiles[0].Items[0];
            Assert.Equal(ActionType.SystemAction, item0.ActionType);
            Assert.Equal("clipboard_history", item0.ActionData);
            Assert.Null(item0.SubItems);

            var item1 = appSettings.Profiles[0].Items[1];
            Assert.Equal("Task Manager", item1.Label);

            var item2 = appSettings.Profiles[0].Items[2];
            Assert.Equal("Settings", item2.Label);
            Assert.Equal("launch_settings", item2.ActionData);
        }

        [Fact]
        public void SystemActionPresets_AllIdsAreUniqueAndNonEmpty()
        {
            var seen = new HashSet<string>();
            foreach (var preset in SystemActionPresets.All)
            {
                Assert.False(string.IsNullOrWhiteSpace(preset.Id));
                Assert.False(string.IsNullOrWhiteSpace(preset.Label));
                Assert.DoesNotContain(preset.Id, seen);
                seen.Add(preset.Id);
            }
        }
    }
}
