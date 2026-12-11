using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using MouseOrb.Models;

namespace MouseOrb.UI
{
    /// <summary>
    /// Institutional Lucide-grade vector icon geometry engine.
    /// Provides ultra-crisp 24x24 outline geometry and zero-emoji compliance.
    /// </summary>
    public static class VectorIcons
    {
        public static readonly Dictionary<string, string> Glyphs = new(StringComparer.OrdinalIgnoreCase)
        {
            // Core Productivity & OS Triggers (Lucide Outlines)
            ["screenshot"]  = "M3 7V5a2 2 0 0 1 2-2h2 M17 3h2a2 2 0 0 1 2 2v2 M21 17v2a2 2 0 0 1-2 2h-2 M7 21H5a2 2 0 0 1-2-2v-2 M8 12h8 M12 8v8",
            ["camera"]      = "M14.5 4h-5L7 7H4a2 2 0 0 0-2 2v9a2 2 0 0 0 2 2h16a2 2 0 0 0 2-2V9a2 2 0 0 0-2-2h-3l-2.5-3z M12 17a4 4 0 1 0 0-8 4 4 0 0 0 0 8z",
            ["copy"]        = "M8 8h11a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2V10a2 2 0 0 1 2-2z M4 16H3a2 2 0 0 1-2-2V4a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v1",
            ["paste"]       = "M16 4h2a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2h2 M9 2h6a1 1 0 0 1 1 1v2a1 1 0 0 1-1 1H9a1 1 0 0 1-1-1V3a1 1 0 0 1 1-1z M9 12h6 M9 16h4",
            ["mute"]        = "M11 5L6 9H2v6h4l5 4V5z M22 9l-6 6 M16 9l6 6",
            ["volume_up"]   = "M11 5L6 9H2v6h4l5 4V5z M15.54 8.46a5 5 0 0 1 0 7.07 M19.07 4.93a10 10 0 0 1 0 14.14",
            ["volume_down"] = "M11 5L6 9H2v6h4l5 4V5z M15.54 8.46a5 5 0 0 1 0 7.07",
            ["play_pause"]  = "M5 4l10 8-10 8V4z M19 5v14",
            ["desktop"]     = "M2 5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v10a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5z M8 21h8 M12 17v4",
            ["minimize"]    = "M5 12h14",
            ["settings"]    = "M12 15a3 3 0 1 0 0-6 3 3 0 0 0 0 6z M19.4 15a1.65 1.65 0 0 0 .33 1.82l.06.06a2 2 0 0 1 0 2.83 2 2 0 0 1-2.83 0l-.06-.06a1.65 1.65 0 0 0-1.82-.33 1.65 1.65 0 0 0-1 1.51V21a2 2 0 0 1-2 2 2 2 0 0 1-2-2v-.09A1.65 1.65 0 0 0 9 19.4a1.65 1.65 0 0 0-1.82.33l-.06.06a2 2 0 0 1-2.83 0 2 2 0 0 1 0-2.83l.06-.06a1.65 1.65 0 0 0 .33-1.82 1.65 1.65 0 0 0-1.51-1H3a2 2 0 0 1-2-2 2 2 0 0 1 2-2h.09A1.65 1.65 0 0 0 4.6 9a1.65 1.65 0 0 0-.33-1.82l-.06-.06a2 2 0 0 1 0-2.83 2 2 0 0 1 2.83 0l.06.06a1.65 1.65 0 0 0 1.82.33H9a1.65 1.65 0 0 0 1-1.51V3a2 2 0 0 1 2-2 2 2 0 0 1 2 2v.09a1.65 1.65 0 0 0 1 1.51 1.65 1.65 0 0 0 1.82-.33l.06-.06a2 2 0 0 1 2.83 0 2 2 0 0 1 0 2.83l-.06.06a1.65 1.65 0 0 0-.33 1.82V9a1.65 1.65 0 0 0 1.51 1H21a2 2 0 0 1 2 2 2 2 0 0 1-2 2h-.09a1.65 1.65 0 0 0-1.51 1z",
            ["taskmgr"]     = "M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3",
            ["undo"]        = "M3 7v6h6 M3 13L9.5 6.5a9 9 0 1 1-2.2 10.7",
            ["folder"]      = "M4 4h5l2 3h9a2 2 0 0 1 2 2v9a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2z",
            ["search"]      = "M11 19a8 8 0 1 0 0-16 8 8 0 0 0 0 16z M21 21l-4.35-4.35",
            ["lock"]        = "M7 11V7a5 5 0 0 1 10 0v4 M5 11h14a2 2 0 0 1 2 2v7a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-7a2 2 0 0 1 2-2z M12 15v3",
            ["sleep"]       = "M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z",
            ["calc"]        = "M4 3h16a2 2 0 0 1 2 2v14a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2z M8 7h8 M8 12h2 M14 12h2 M8 16h2 M14 16h2",
            
            // Brand & Navigation Vector Icons
            ["zap"]         = "M13 2L3 14h9l-1 8 10-12h-9l1-8z",
            ["mouse"]       = "M12 2a7 7 0 0 0-7 7v6a7 7 0 0 0 14 0V9a7 7 0 0 0-7-7z M12 6v4",
            ["timer"]       = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm0 4v6l4 2",
            ["plus"]        = "M12 5v14 M5 12h14",
            ["upload"]      = "M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4 M17 8l-5-5-5 5 M12 3v12",
            ["download"]    = "M21 15v4a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2v-4 M7 10l5 5 5-5 M12 15V3",
            ["refresh"]     = "M21 12a9 9 0 1 1-9-9c2.52 0 4.93 1 6.74 2.74L21 8 M21 3v5h-5",
            ["check"]       = "M20 6L9 17l-5-5",
            ["trash"]       = "M3 6h18 M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6 M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2 M10 11v6 M14 11v6",
            ["layers"]      = "M12 2L2 7l10 5 10-5-10-5z M2 17l10 5 10-5 M2 12l10 5 10-5",
            ["alert"]       = "M10.29 3.86L1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z M12 9v4 M12 17h.01",
            ["close"]       = "M18 6L6 18 M6 6l12 12",
            ["chevron_down"]= "M6 9l6 6 6-6",
            ["chevron_left"]= "M15 18l-6-6 6-6",
            ["chevron_right"]= "M9 18l6-6-6-6",
            ["edit"]        = "M17 3a2.828 2.828 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5L17 3z",
            ["keyboard"]    = "M2 6a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v12a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V6z M6 8h.01 M10 8h.01 M14 8h.01 M18 8h.01 M6 12h.01 M10 12h.01 M14 12h.01 M18 12h.01 M8 16h8",
            ["type"]        = "M4 7V4h16v3 M9 20h6 M12 4v16",
            ["circle"]      = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2z",
            ["stop"]        = "M5 5h14v14H5z",
            ["scissors"]    = "M6 9a3 3 0 1 0 0-6 3 3 0 0 0 0 6zm0 12a3 3 0 1 0 0-6 3 3 0 0 0 0 6zm2-9l12-9M8 12l12 9",
            ["save"]        = "M19 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h11l5 5v11a2 2 0 0 1-2 2z M17 21v-8H7v8 M7 3v5h8",
            ["globe"]       = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm0 0a15 15 0 0 1 4 10 15 15 0 0 1-4 10 15 15 0 0 1-4-10 15 15 0 0 1 4-10z M2 12h20",
            ["arrow_left"]  = "M19 12H5 M12 19l-7-7 7-7", ["arrow_right"] = "M5 12h14 M12 5l7 7-7 7",
            ["skip_back"]   = "M19 20L9 12l10-8v16z M5 19V5", ["skip_forward"] = "M5 4l10 8-10 8V4z M19 5v14",
            ["terminal"]    = "M4 17l6-6-6-6 M12 19h8", ["code"] = "M16 18l6-6-6-6 M8 6l-6 6 6 6",
            ["git_branch"]  = "M6 3v12 M18 9a3 3 0 1 0 0-6 3 3 0 0 0 0 6z M6 21a3 3 0 1 0 0-6 3 3 0 0 0 0 6z M18 6a9 9 0 0 1-9 9",
            ["cpu"]         = "M4 4h16v16H4z M9 9h6v6H9z M9 1v3 M15 1v3 M9 20v3 M15 20v3 M20 9h3 M20 15h3 M1 9h3 M1 15h3",
            ["database"]    = "M12 3c4.97 0 9 1.34 9 3v12c0 1.66-4.03 3-9 3s-9-1.34-9-3V6c0-1.66 4.03-3 9-3z M21 12c0 1.66-4.03 3-9 3s-9-1.34-9-3",
            ["gamepad"]     = "M6 12h4 M8 10v4 M15 11h.01 M18 13h.01 M17.32 5H6.68a4 4 0 0 0-3.978 3.59c-.006.052-1.33 11.08 3.298 12.41 1.764.507 3.32-.73 4-1.5 1 .77 2.236 2 4 1.5 4.628-1.33 3.304-12.358 3.298-12.41A4 4 0 0 0 17.32 5z",
            ["music"]       = "M9 18V5l12-2v13 M9 18a3 3 0 1 1-6 0 3 3 0 0 1 6 0z M21 16a3 3 0 1 1-6 0 3 3 0 0 1 6 0z",
            ["mic"]         = "M12 1a3 3 0 0 0-3 3v8a3 3 0 0 0 6 0V4a3 3 0 0 0-3-3z M19 10v2a7 7 0 0 1-14 0v-2 M12 19v4 M8 23h8",
            ["headphones"]  = "M3 18v-6a9 9 0 0 1 18 0v6 M21 19a2 2 0 0 1-2 2h-1a2 2 0 0 1-2-2v-3a2 2 0 0 1 2-2h3v5z M3 19a2 2 0 0 0 2 2h1a2 2 0 0 0 2-2v-3a2 2 0 0 0-2-2H3v5z",
            ["video"]       = "M23 7l-7 5 7 5V7z M1 5h15v14H1z",
            ["mail"]        = "M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z M22 6l-10 7L2 6",
            ["calendar"]    = "M19 4H5a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V6a2 2 0 0 0-2-2z M16 2v4 M8 2v4 M3 10h18",
            ["pin"]         = "M12 17v5 M9 3h6 M10 3v5l-3 4v2h10v-2l-3-4V3",
            ["bookmark"]    = "M19 21l-7-5-7 5V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2z",
            ["printer"]     = "M6 9V2h12v7 M6 18H4a2 2 0 0 1-2-2v-5a2 2 0 0 1 2-2h16a2 2 0 0 1 2 2v5a2 2 0 0 1-2 2h-2 M6 14h12v8H6z",
            ["link"]        = "M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71 M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71",
            ["maximize"]    = "M8 3H5a2 2 0 0 0-2 2v3 M21 8V5a2 2 0 0 0-2-2h-3 M3 16v3a2 2 0 0 0 2 2h3 M16 21h3a2 2 0 0 0 2-2v-3",
            ["window_maximize"] = "M4 4h16a2 2 0 0 1 2 2v12a2 2 0 0 1-2 2H4a2 2 0 0 1-2-2V6a2 2 0 0 1 2-2z",
            ["window_restore"]  = "M8 2h11a2 2 0 0 1 2 2v11a2 2 0 0 1-2 2h-1 M5 8h11a2 2 0 0 1 2 2v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V10a2 2 0 0 1 2-2z",
            ["layout"]      = "M3 3h18v18H3z M3 9h18 M9 21V9", ["grid"] = "M3 3h7v7H3z M14 3h7v7h-7z M14 14h7v7h-7z M3 14h7v7H3z",
            ["power"]       = "M18.36 6.64a9 9 0 1 1-12.73 0 M12 2v10", ["wrench"] = "M14.7 6.3a1 1 0 0 0 0 1.4l1.6 1.6a1 1 0 0 0 1.4 0l3.77-3.77a6 6 0 0 1-7.94 7.94l-6.91 6.91a2.12 2.12 0 0 1-3-3l6.91-6.91a6 6 0 0 1 7.94-7.94l-3.76 3.76z",
            ["wifi"]        = "M5 12.55a11 11 0 0 1 14.08 0 M1.42 9a16 16 0 0 1 21.16 0 M8.53 16.11a6 6 0 0 1 6.95 0 M12 20h.01", ["bluetooth"] = "M7 7l10 10-5 5V2l5 5L7 17",
            ["battery"]     = "M17 7H3a2 2 0 0 0-2 2v6a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2V9a2 2 0 0 0-2-2z M23 13v-2",
            ["palette"]     = "M12 2C6.5 2 2 6.5 2 12s4.5 10 10 10c.926 0 1.648-.746 1.648-1.688 0-.437-.18-.835-.437-1.125-.29-.289-.438-.652-.438-1.125a1.64 1.64 0 0 1 1.668-1.668h1.996c3.051 0 5.555-2.503 5.555-5.554C21.965 6.012 17.461 2 12 2z M7.5 10.5a1 1 0 1 0 0-2 1 1 0 0 0 0 2z M12 7.5a1 1 0 1 0 0-2 1 1 0 0 0 0 2z M16.5 10.5a1 1 0 1 0 0-2 1 1 0 0 0 0 2z",
            ["heart"]       = "M20.84 4.61a5.5 5.5 0 0 0-7.78 0L12 5.67l-1.06-1.06a5.5 5.5 0 0 0-7.78 7.78l1.06 1.06L12 21.23l7.78-7.78 1.06-1.06a5.5 5.5 0 0 0 0-7.78z", ["star"] = "M12 2l3.09 6.26L22 9.27l-5 4.87 1.18 6.88L12 17.77l-6.18 3.25L7 14.14 2 9.27l6.91-1.01L12 2z"
        };

        // Fuzzy match an identifier or legacy key into a clean SVG Path Data string
        public static string ResolvePathData(string? iconKey)
        {
            if (string.IsNullOrWhiteSpace(iconKey)) return Glyphs["zap"];
            var k = iconKey.Trim().ToLowerInvariant();

            if (k.Contains("snip") || k.Contains("shot") || k.Contains("cam")) return Glyphs["screenshot"];
            if (k.Contains("copy")) return Glyphs["copy"];
            if (k.Contains("paste")) return Glyphs["paste"];
            if (k.Contains("mute") || k.Contains("sound") || k.Contains("vol_mute")) return Glyphs["mute"];
            if (k.Contains("volume_up") || k.Contains("vol_up")) return Glyphs["volume_up"];
            if (k.Contains("volume_down") || k.Contains("vol_down")) return Glyphs["volume_down"];
            if (k.Contains("play") || k.Contains("media")) return Glyphs["play_pause"];
            if (k.Contains("desk") || k.Contains("screen") || k.Contains("monitor")) return Glyphs["desktop"];
            if (k.Contains("min")) return Glyphs["minimize"];
            if (k.Contains("set") || k.Contains("opt") || k.Contains("gear")) return Glyphs["settings"];
            if (k.Contains("task") || k.Contains("cpu")) return Glyphs["taskmgr"];
            if (k.Contains("undo") || k.Contains("back")) return Glyphs["undo"];
            if (k.Contains("fold") || k.Contains("dir")) return Glyphs["folder"];
            if (k.Contains("search") || k.Contains("find")) return Glyphs["search"];
            if (k.Contains("lock") || k.Contains("protect")) return Glyphs["lock"];
            if (k.Contains("sleep") || k.Contains("moon")) return Glyphs["sleep"];
            if (k.Contains("calc") || k.Contains("math")) return Glyphs["calc"];
            if (k.Contains("mouse") || k.Contains("cursor")) return Glyphs["mouse"];
            if (k.Contains("key") || k.Contains("board")) return Glyphs["keyboard"];
            if (k.Contains("type") || k.Contains("font") || k.Contains("char")) return Glyphs["type"];
            if (k.Contains("circle") || k.Contains("rec") || k.Contains("dot")) return Glyphs["circle"];
            if (k.Contains("stop") || k.Contains("square")) return Glyphs["stop"];
            if (k.Contains("time") || k.Contains("clock") || k.Contains("hover") || k.Contains("delay")) return Glyphs["timer"];
            if (k.Contains("add") || k.Contains("plus") || k.Contains("new")) return Glyphs["plus"];
            if (k.Contains("export") || k.Contains("up")) return Glyphs["upload"];
            if (k.Contains("import") || k.Contains("down")) return Glyphs["download"];
            if (k.Contains("reset") || k.Contains("reload")) return Glyphs["refresh"];
            if (k.Contains("del") || k.Contains("trash") || k.Contains("remove")) return Glyphs["trash"];
            if (k.Contains("edit") || k.Contains("pen") || k.Contains("write") || k.Contains("rename")) return Glyphs["edit"];
            if (k.Contains("close") || k.Contains("exit") || k.Contains("cancel")) return Glyphs["close"];
            if (k.Contains("cut") || k.Contains("scissor")) return Glyphs["scissors"];
            if (k.Contains("save") || k.Contains("disk")) return Glyphs["save"];
            if (k.Contains("web") || k.Contains("globe") || k.Contains("browse") || k.Contains("net")) return Glyphs["globe"];
            if (k.Contains("next_track") || k.Contains("forward_track") || k.Contains("skip_next")) return Glyphs["skip_forward"];
            if (k.Contains("prev_track") || k.Contains("back_track") || k.Contains("skip_back")) return Glyphs["skip_back"];
            if (k.Contains("term") || k.Contains("cmd") || k.Contains("bash")) return Glyphs["terminal"];
            if (k.Contains("code") || k.Contains("dev")) return Glyphs["code"];
            if (k.Contains("git") || k.Contains("branch")) return Glyphs["git_branch"];
            if (k.Contains("game") || k.Contains("pad") || k.Contains("joy")) return Glyphs["gamepad"];
            if (k.Contains("music") || k.Contains("song")) return Glyphs["music"];
            if (k.Contains("mic") || k.Contains("record")) return Glyphs["mic"];
            if (k.Contains("head") || k.Contains("phone")) return Glyphs["headphones"];
            if (k.Contains("video") || k.Contains("movie")) return Glyphs["video"];
            if (k.Contains("mail") || k.Contains("email")) return Glyphs["mail"];
            if (k.Contains("cal") || k.Contains("date")) return Glyphs["calendar"];
            if (k.Contains("pin") || k.Contains("tack")) return Glyphs["pin"];
            if (k.Contains("book") || k.Contains("mark")) return Glyphs["bookmark"];
            if (k.Contains("print")) return Glyphs["printer"];
            if (k.Contains("link") || k.Contains("url")) return Glyphs["link"];
            if (k == "window_restore" || k == "restore") return Glyphs["window_restore"];
            if (k == "window_maximize") return Glyphs["window_maximize"];
            if (k.Contains("max") || k.Contains("full")) return Glyphs["maximize"];
            if (k.Contains("layout") || k.Contains("split")) return Glyphs["layout"];
            if (k.Contains("grid") || k.Contains("table")) return Glyphs["grid"];
            if (k.Contains("power") || k.Contains("shut")) return Glyphs["power"];
            if (k.Contains("wrench") || k.Contains("tool")) return Glyphs["wrench"];
            if (k.Contains("wifi") || k.Contains("signal")) return Glyphs["wifi"];
            if (k.Contains("blue")) return Glyphs["bluetooth"];
            if (k.Contains("batt") || k.Contains("charge")) return Glyphs["battery"];
            if (k.Contains("pal") || k.Contains("art")) return Glyphs["palette"];
            if (k.Contains("heart") || k.Contains("like")) return Glyphs["heart"];
            if (k.Contains("star") || k.Contains("fav")) return Glyphs["star"];
            if (k.Contains("left") || k.Contains("prev")) return Glyphs["chevron_left"];
            if (k.Contains("right") || k.Contains("next")) return Glyphs["chevron_right"];
            if (k.Contains("profile") || k.Contains("layer")) return Glyphs["layers"];
            if (k.Contains("zap") || k.Contains("flash") || k.Contains("gen")) return Glyphs["zap"];

            return Glyphs.TryGetValue(k, out var data) ? data : Glyphs["zap"];
        }

        public static bool IsMonogram(string? iconKey) =>
            !string.IsNullOrWhiteSpace(iconKey) && (iconKey.StartsWith("mono:", StringComparison.OrdinalIgnoreCase) || iconKey.StartsWith("tc:", StringComparison.OrdinalIgnoreCase));

        public static FrameworkElement CreateMonogramVisual(string text, Brush brush, double size = 16)
        {
            string chars = text.Length > 2 ? text[..2].ToUpperInvariant() : text.ToUpperInvariant();
            var tb = new TextBlock
            {
                Text = chars, FontSize = Math.Max(8, size * 0.48), FontWeight = FontWeights.Bold,
                Foreground = brush, HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center, TextAlignment = TextAlignment.Center
            };
            return new Border
            {
                Width = size, Height = size, CornerRadius = new CornerRadius(size / 2.0),
                Background = new SolidColorBrush(Color.FromArgb(24, 255, 255, 255)),
                BorderBrush = brush, BorderThickness = new Thickness(1), Child = tb
            };
        }

        public static FrameworkElement CreateVectorPath(string? iconKey, Brush brush, double size = 16)
        {
            if (MouseOrb.Services.CustomIconService.TryCreateCustomVisual(iconKey, brush, size, out var customVisual))
                return customVisual!;

            if (IsMonogram(iconKey))
            {
                string text = iconKey!.Contains(':') ? iconKey.Split(':')[1] : iconKey;
                return CreateMonogramVisual(text, brush, size);
            }

            var data = ResolvePathData(iconKey);
            var geom = Geometry.Parse(data);
            bool isFilledOnly = (iconKey?.Trim().Equals("zap", StringComparison.OrdinalIgnoreCase) == true);

            var path = new Path
            {
                Data = geom,
                Stretch = Stretch.Uniform,
                Width = size,
                Height = size,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };

            if (isFilledOnly)
            {
                path.Fill = brush;
            }
            else
            {
                path.Stroke = brush;
                path.StrokeThickness = 1.8;
                path.StrokeStartLineCap = PenLineCap.Round;
                path.StrokeEndLineCap = PenLineCap.Round;
                path.StrokeLineJoin = PenLineJoin.Round;
                path.Fill = Brushes.Transparent;
            }

            return path;
        }

        public static string ExtractInitials(string? text)
        {
            if (string.IsNullOrWhiteSpace(text)) return "MO";
            var words = text.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length >= 2) return $"{char.ToUpperInvariant(words[0][0])}{char.ToUpperInvariant(words[^1][0])}";
            string w = words[0];
            return w.Length >= 2 ? $"{char.ToUpperInvariant(w[0])}{char.ToUpperInvariant(w[1])}" : $"{char.ToUpperInvariant(w[0])}";
        }

        public static FrameworkElement CreateItemVisual(OrbMenuItem item, Brush brush, double size = 16)
        {
            if (item.IconType == IconType.TwoChar || string.IsNullOrWhiteSpace(item.Icon))
                return CreateMonogramVisual(ExtractInitials(item.Label), brush, size);
            return CreateVectorPath(item.Icon, brush, size);
        }
    }
}
