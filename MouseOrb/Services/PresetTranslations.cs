using System;
using System.Collections.Generic;

namespace MouseOrb.Services
{
    public static class PresetTranslations
    {
        private static readonly Dictionary<string, (string En, string Ar)> PresetLabels = new(StringComparer.OrdinalIgnoreCase)
        {
            ["clipboard_copy"] = ("Copy (Ctrl+C)", "نسخ (Ctrl+C)"),
            ["clipboard_cut"] = ("Cut (Ctrl+X)", "قص (Ctrl+X)"),
            ["clipboard_paste"] = ("Paste (Ctrl+V)", "لصق (Ctrl+V)"),
            ["clipboard_select_all"] = ("Select All (Ctrl+A)", "تحديد الكل (Ctrl+A)"),
            ["clipboard_undo"] = ("Undo (Ctrl+Z)", "تراجع (Ctrl+Z)"),
            ["clipboard_redo"] = ("Redo (Ctrl+Y)", "إعادة (Ctrl+Y)"),
            ["doc_save"] = ("Save Document (Ctrl+S)", "حفظ المستند (Ctrl+S)"),
            ["doc_find"] = ("Find in Page / Doc (Ctrl+F)", "بحث في الصفحة (Ctrl+F)"),
            ["clipboard_history"] = ("Clipboard History (Win+V)", "سجل الحافظة (Win+V)"),
            ["browser_back"] = ("Browser Back (Alt+Left)", "الرجوع للخلف (Alt+Left)"),
            ["browser_forward"] = ("Browser Forward (Alt+Right)", "التقدم للأمام (Alt+Right)"),
            ["browser_refresh"] = ("Refresh Page (F5)", "تحديث الصفحة (F5)"),
            ["browser_new_tab"] = ("New Tab (Ctrl+T)", "علامة تبويب جديدة (Ctrl+T)"),
            ["browser_close_tab"] = ("Close Tab (Ctrl+W)", "إغلاق التبويب (Ctrl+W)"),
            ["browser_reopen_tab"] = ("Reopen Closed Tab (Ctrl+Shift+T)", "إعادة فتح التبويب (Ctrl+Shift+T)"),
            ["audio_play_pause"] = ("Play / Pause Media", "تشغيل / إيقاف الوسائط"),
            ["audio_next_track"] = ("Next Track", "المقطع التالي"),
            ["audio_prev_track"] = ("Previous Track", "المقطع السابق"),
            ["audio_stop"] = ("Stop Media", "إيقاف الوسائط"),
            ["audio_volume_up"] = ("Volume Up", "رفع الصوت"),
            ["audio_volume_down"] = ("Volume Down", "خفض الصوت"),
            ["audio_mute"] = ("Toggle Audio Mute", "كتم الصوت"),
            ["window_switch"] = ("Switch Window (Alt+Tab)", "تبديل النوافذ (Alt+Tab)"),
            ["window_close"] = ("Close Active Window (Alt+F4)", "إغلاق النافذة (Alt+F4)"),
            ["window_show_desktop"] = ("Show Desktop (Win+D)", "إظهار سطح المكتب (Win+D)"),
            ["window_minimize_all"] = ("Minimize All Windows (Win+M)", "تصغير كافة النوافذ (Win+M)"),
            ["window_task_view"] = ("Task View (Win+Tab)", "عرض المهام (Win+Tab)"),
            ["screenshot_region"] = ("Screenshot Region (Win+Shift+S)", "لقطة شاشة لمنطقة (Win+Shift+S)"),
            ["screenshot_full"] = ("Full Screenshot (Win+PrtScn)", "لقطة شاشة كاملة (Win+PrtScn)"),
            ["launch_explorer"] = ("Open File Explorer (Win+E)", "مستكشف الملفات (Win+E)"),
            ["launch_task_manager"] = ("Launch Task Manager (Ctrl+Shift+Esc)", "مدير المهام (Ctrl+Shift+Esc)"),
            ["launch_run_dialog"] = ("Run Command Dialog (Win+R)", "تشغيل Run (Win+R)"),
            ["launch_calculator"] = ("Launch Calculator", "الآلة الحاسبة"),
            ["launch_settings"] = ("Windows Settings (Win+I)", "إعدادات ويندوز (Win+I)"),
            ["power_lock"] = ("Lock Workstation (Win+L)", "قفل الجهاز (Win+L)"),
            ["power_sleep"] = ("Sleep Workstation", "سكون الجهاز"),
            ["power_recycle_bin"] = ("Empty Recycle Bin", "إفراغ سلة المحذوفات"),
            ["display_night_light"] = ("Night Light Settings", "إعدادات الإضاءة الليلية"),
            ["display_brightness_up"] = ("Brightness Up (+10%)", "زيادة السطوع (+10%)"),
            ["display_brightness_down"] = ("Brightness Down (-10%)", "خفض السطوع (-10%)"),
            ["open_mouseorb_settings"] = ("Open MouseOrb Studio", "فتح ستوديو MouseOrb")
        };

        private static readonly Dictionary<string, (string En, string Ar)> Categories = new(StringComparer.OrdinalIgnoreCase)
        {
            ["All Categories"] = ("All Categories", "جميع التصنيفات"),
            ["Clipboard & Editing"] = ("Clipboard & Editing", "الحافظة والتحرير"),
            ["Browser & Navigation"] = ("Browser & Navigation", "المتصفح والتصفح"),
            ["Media & Sound"] = ("Media & Sound", "الوسائط والصوت"),
            ["Window Management"] = ("Window Management", "إدارة النوافذ"),
            ["System & Power"] = ("System & Power", "النظام والطاقة")
        };

        public static string GetLabel(string id, string fallback)
        {
            if (PresetLabels.TryGetValue(id, out var pair))
                return LocalizationService.IsArabic ? pair.Ar : pair.En;
            return fallback;
        }

        public static string GetCategory(string cat)
        {
            if (Categories.TryGetValue(cat, out var pair))
                return LocalizationService.IsArabic ? pair.Ar : pair.En;
            return cat;
        }
    }
}
