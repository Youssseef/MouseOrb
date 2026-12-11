using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using MouseOrb.Models;
using MouseOrb.Settings.Controllers;
using MouseOrb.UI;
using Xunit;

namespace MouseOrb.Core.Tests
{
    public class DualOrbitTests
    {
        [Fact]
        public void Profile_DefaultDualOrbitEnabled_IsFalse()
        {
            var profile = new Profile();
            Assert.False(profile.DualOrbitEnabled);
            Assert.Equal(600, profile.HoverTimerMs);
        }

        [Fact]
        public void OrbMenuItem_DefaultOrbitTier_IsZero()
        {
            var item = new OrbMenuItem();
            Assert.Equal(0, item.OrbitTier);
        }

        [Fact]
        public void PartitionItems_WhenSingleOrbit_ReturnsAllInInner()
        {
            var items = new List<OrbMenuItem>
            {
                new() { Label = "A", OrbitTier = 0 },
                new() { Label = "B", OrbitTier = 1 },
                new() { Label = "C", OrbitTier = 0 }
            };

            var (inner, outer) = DualOrbitGeometryCalculator.PartitionItems(items, false);
            Assert.Equal(3, inner.Count);
            Assert.Empty(outer);
        }

        [Fact]
        public void PartitionItems_WhenDualOrbit_OverflowsCleanly()
        {
            var items8 = new List<OrbMenuItem>();
            for (int i = 0; i < 8; i++) items8.Add(new OrbMenuItem { Label = $"Item{i}" });

            var (inner8, outer8) = DualOrbitGeometryCalculator.PartitionItems(items8, true);
            Assert.Equal(8, inner8.Count);
            Assert.Empty(outer8);

            var items12 = new List<OrbMenuItem>();
            for (int i = 0; i < 12; i++) items12.Add(new OrbMenuItem { Label = $"Item{i}" });

            var (inner12, outer12) = DualOrbitGeometryCalculator.PartitionItems(items12, true);
            Assert.Equal(8, inner12.Count);
            Assert.Equal(4, outer12.Count);
        }

        [Fact]
        public void GetSpokeAngle_ReturnsExactCompassDegrees()
        {
            Assert.Equal(-90.0, DualOrbitGeometryCalculator.GetSpokeAngle(0)); // North
            Assert.Equal(-45.0, DualOrbitGeometryCalculator.GetSpokeAngle(1)); // NE
            Assert.Equal(0.0, DualOrbitGeometryCalculator.GetSpokeAngle(2));   // East
            Assert.Equal(45.0, DualOrbitGeometryCalculator.GetSpokeAngle(3));  // SE
            Assert.Equal(90.0, DualOrbitGeometryCalculator.GetSpokeAngle(4));  // South
            Assert.Equal(135.0, DualOrbitGeometryCalculator.GetSpokeAngle(5)); // SW
            Assert.Equal(180.0, DualOrbitGeometryCalculator.GetSpokeAngle(6)); // West
            Assert.Equal(225.0, DualOrbitGeometryCalculator.GetSpokeAngle(7)); // NW
        }

        [Fact]
        public void ComputePosition_CalculatesAccurateCoordinates()
        {
            // Center (340, 250), R = 100, Angle = 0 deg -> (440, 250)
            var (x1, y1) = DualOrbitGeometryCalculator.ComputePosition(340.0, 250.0, 100.0, 0.0);
            Assert.Equal(440.0, x1, 4);
            Assert.Equal(250.0, y1, 4);

            // Angle = -90 deg -> (340, 150)
            var (x2, y2) = DualOrbitGeometryCalculator.ComputePosition(340.0, 250.0, 100.0, -90.0);
            Assert.Equal(340.0, x2, 4);
            Assert.Equal(150.0, y2, 4);
        }

        [Fact]
        public void Serialization_PreservesDualOrbitEnabledAndTier()
        {
            var profile = new Profile
            {
                Name = "Dual Orbit Fleet",
                DualOrbitEnabled = true,
                Items = new List<OrbMenuItem>
                {
                    new() { Label = "Core Action", OrbitTier = 0 },
                    new() { Label = "Secondary Action", OrbitTier = 1 }
                }
            };

            string json = JsonSerializer.Serialize(profile);
            Assert.Contains("\"DualOrbitEnabled\":true", json);
            Assert.Contains("\"OrbitTier\":1", json);

            var deserialized = JsonSerializer.Deserialize<Profile>(json);
            Assert.NotNull(deserialized);
            Assert.True(deserialized.DualOrbitEnabled);
            Assert.Equal(2, deserialized.Items.Count);
            Assert.Equal(0, deserialized.Items[0].OrbitTier);
            Assert.Equal(1, deserialized.Items[1].OrbitTier);
        }

        [Fact]
        public void HudConstants_Deadzone_MatchesHubVisualSize()
        {
            // EC-14: Hub diameter is 120px -> Radius must be exactly 60px
            Assert.Equal(60.0, DualOrbitGeometryCalculator.HudDeadzoneRadius);
            Assert.Equal(280.0, DualOrbitGeometryCalculator.HudCenter);
        }

        [Fact]
        public void HudConstants_ConcentricPartitions_PreserveStrictClearance()
        {
            // EC-9 & EC-14: Clear concentric zone ordering without overlapping boundaries
            Assert.True(DualOrbitGeometryCalculator.HudDeadzoneRadius < DualOrbitGeometryCalculator.HudInnerRadius);
            Assert.True(DualOrbitGeometryCalculator.HudInnerRadius < DualOrbitGeometryCalculator.HudPartitionRadius);
            Assert.True(DualOrbitGeometryCalculator.HudPartitionRadius < DualOrbitGeometryCalculator.HudOuterRadius);
            Assert.True(DualOrbitGeometryCalculator.HudOuterRadius < DualOrbitGeometryCalculator.HudMaxRadius);
        }

        [Fact]
        public void PartitionItems_When16Items_CapsAt8InnerAnd8Outer()
        {
            var items20 = new List<OrbMenuItem>();
            for (int i = 0; i < 20; i++) items20.Add(new OrbMenuItem { Label = $"Act{i}" });

            var (inner, outer) = DualOrbitGeometryCalculator.PartitionItems(items20, true);
            Assert.Equal(8, inner.Count);
            Assert.Equal(8, outer.Count); // Smart Overflow limits outer to 8 items
        }

        [Fact]
        public void SpokeSwap_SwapsPositionsWithoutDisruptingNeighbors()
        {
            var profile = new Profile
            {
                Items = new List<OrbMenuItem>
                {
                    new() { Label = "North" },
                    new() { Label = "NorthEast" },
                    new() { Label = "East" },
                    new() { Label = "SouthEast" }
                }
            };

            // Swap North (0) with East (2)
            var src = profile.Items[0];
            var tgt = profile.Items[2];
            profile.Items[0] = tgt;
            profile.Items[2] = src;

            Assert.Equal("East", profile.Items[0].Label);
            Assert.Equal("NorthEast", profile.Items[1].Label); // untouched!
            Assert.Equal("North", profile.Items[2].Label);
            Assert.Equal("SouthEast", profile.Items[3].Label); // untouched!
        }

        [Fact]
        public void SpokeSwap_InterRing_SwapsBetweenInnerAndOuter()
        {
            var profile = new Profile
            {
                DualOrbitEnabled = true,
                Items = new List<OrbMenuItem>()
            };
            for (int i = 0; i < 16; i++) profile.Items.Add(new OrbMenuItem { Label = $"Item_{i}" });

            // Swap Item_2 (Inner East) with Item_10 (Outer East)
            int srcIdx = 2;
            int tgtIdx = 10;
            var src = profile.Items[srcIdx];
            var tgt = profile.Items[tgtIdx];
            profile.Items[srcIdx] = tgt;
            profile.Items[tgtIdx] = src;

            Assert.Equal("Item_10", profile.Items[2].Label);
            Assert.Equal("Item_2", profile.Items[10].Label);
        }

        private static void RunSta(Action action)
        {
            Exception? ex = null;
            var t = new System.Threading.Thread(() => { try { action(); } catch (Exception e) { ex = e; } });
            t.SetApartmentState(System.Threading.ApartmentState.STA);
            t.Start();
            t.Join();
            if (ex != null) throw ex;
        }

        [Fact]
        public void CreateGhostSlot_ReturnsValidDashedEllipse()
        {
            RunSta(() =>
            {
                var ghost = DualOrbitGeometryCalculator.CreateGhostSlot(38.0, Color.FromArgb(45, 168, 85, 247));
                Assert.Equal(38.0, ghost.Width);
                Assert.Equal(38.0, ghost.Height);
                Assert.False(ghost.IsHitTestVisible);
                Assert.NotNull(ghost.StrokeDashArray);
                Assert.Equal(2, ghost.StrokeDashArray.Count);
            });
        }

        [Fact]
        public void CreateOrbitGuide_ReturnsValidGuideEllipse()
        {
            RunSta(() =>
            {
                var guide = DualOrbitGeometryCalculator.CreateOrbitGuide(340.0, 250.0, 225.0, Color.FromArgb(50, 168, 85, 247));
                Assert.Equal(450.0, guide.Width);
                Assert.Equal(450.0, guide.Height);
                Assert.False(guide.IsHitTestVisible);
            });
        }

        [Fact]
        public void GetEffectiveSpoke_HonorsExplicitAndFallback()
        {
            Assert.Equal(4, DualOrbitGeometryCalculator.GetEffectiveSpoke(new OrbMenuItem { SpokeIndex = 4 }, 0));
            Assert.Equal(2, DualOrbitGeometryCalculator.GetEffectiveSpoke(new OrbMenuItem { SpokeIndex = -1 }, 2));
        }

        [Fact]
        public void GetFirstFreeSpoke_ReturnsFirstUnoccupiedSpoke()
        {
            Assert.Equal(3, DualOrbitGeometryCalculator.GetFirstFreeSpoke(new HashSet<int> { 0, 1, 2 }));
            Assert.Equal(1, DualOrbitGeometryCalculator.GetFirstFreeSpoke(new HashSet<int> { 0, 2, 4 }));
        }
    }
}
