using System;
using System.IO;

namespace ForceDelete.Services
{
    public enum SafetyLevel
    {
        Safe = 0,
        Caution = 1,
        Blocked = 2
    }

    public class SafetyReport
    {
        public SafetyLevel Level { get; set; }
        public string TitleFa { get; set; }
        public string TitleEn { get; set; }
        public string DetailFa { get; set; }
        public string DetailEn { get; set; }
    }

    public static class SafetyAnalyzer
    {
        private static readonly string[] BlockedExactPaths = new string[]
        {
            @"C:\Windows",
            @"C:\Windows\System32",
            @"C:\Windows\SysWOW64",
            @"C:\Windows\WinSxS",
            @"C:\Program Files",
            @"C:\Program Files (x86)",
            @"C:\Users",
            @"C:\ProgramData",
            @"C:\Boot",
            @"C:\Recovery",
            @"C:\System Volume Information"
        };

        public static SafetyReport Analyze(string rawPath)
        {
            SafetyReport rep = new SafetyReport();
            if (string.IsNullOrWhiteSpace(rawPath))
            {
                rep.Level = SafetyLevel.Caution;
                rep.TitleFa = "مسیر وارد نشده";
                rep.TitleEn = "No path selected";
                rep.DetailFa = "یک پوشه یا فایل انتخاب کنید یا داخل پنجره بکشید (Drag & Drop).";
                rep.DetailEn = "Select or drag & drop a file or folder to analyze.";
                return rep;
            }

            string normalized = rawPath.Trim().Trim('"').TrimEnd('\\');

            // Drive root check (e.g., C: or D:)
            if (normalized.Length <= 3 && normalized.Length >= 2 && normalized[1] == ':')
            {
                rep.Level = SafetyLevel.Blocked;
                rep.TitleFa = "⛔ مسدود شد — ریشه درایو!";
                rep.TitleEn = "⛔ Blocked — Drive Root!";
                rep.DetailFa = "حذف کل ریشه یک درایو مجاز نیست و باعث از بین رفتن کامل اطلاعات می‌شود.";
                rep.DetailEn = "Deleting an entire drive root is blocked for your safety.";
                return rep;
            }

            foreach (string sysPath in BlockedExactPaths)
            {
                if (string.Equals(normalized, sysPath, StringComparison.OrdinalIgnoreCase))
                {
                    rep.Level = SafetyLevel.Blocked;
                    rep.TitleFa = "⛔ مسدود شد — پوشه حیاتی سیستم‌عامل!";
                    rep.TitleEn = "⛔ Blocked — Critical OS Directory!";
                    rep.DetailFa = "این مسیر جزء پوشه‌های اصلی ویندوز است و حذف آن سیستم را از کار می‌اندازد.";
                    rep.DetailEn = "This is a critical Windows directory. Deletion is blocked.";
                    return rep;
                }
            }

            string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (!string.IsNullOrEmpty(winDir) && normalized.StartsWith(winDir + "\\", StringComparison.OrdinalIgnoreCase))
            {
                rep.Level = SafetyLevel.Caution;
                rep.TitleFa = "⚠ احتیاط بالا — داخل پوشه Windows";
                rep.TitleEn = "⚠ High Caution — Inside Windows Directory";
                rep.DetailFa = "این مسیر داخل پوشه ویندوز قرار دارد. فقط در صورت اطمینان کامل ادامه دهید.";
                rep.DetailEn = "This path is inside the Windows folder. Proceed only if you are sure.";
                return rep;
            }

            string progFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(progFiles) && normalized.StartsWith(progFiles + "\\", StringComparison.OrdinalIgnoreCase))
            {
                rep.Level = SafetyLevel.Caution;
                rep.TitleFa = "⚠ احتیاط — پوشه نرم‌افزارهای نصب‌شده";
                rep.TitleEn = "⚠ Caution — Inside Program Files";
                rep.DetailFa = "مطمئن شوید نرم‌افزار مربوطه بسته شده یا قبلاً حذف نصب (Uninstall) شده است.";
                rep.DetailEn = "Make sure the associated app is closed or already uninstalled.";
                return rep;
            }

            bool exists = Directory.Exists(normalized) || File.Exists(normalized) ||
                          Directory.Exists(@"\\?\" + normalized) || File.Exists(@"\\?\" + normalized);
            if (!exists)
            {
                rep.Level = SafetyLevel.Caution;
                rep.TitleFa = "⚠ مسیر یافت نشد (یا دسترسی بسته است)";
                rep.TitleEn = "⚠ Path not visible (or locked)";
                rep.DetailFa = "ممکن است مسیر وجود نداشته باشد یا به دلیل محدودیت Access Denied مخفی باشد. می‌توانید عملیات را اجرا کنید.";
                rep.DetailEn = "Path may not exist or is hidden by NTFS permissions. You can still run unlock/delete.";
                return rep;
            }

            rep.Level = SafetyLevel.Safe;
            rep.TitleFa = "✔ ایمن برای پردازش";
            rep.TitleEn = "✔ Safe to Process";
            rep.DetailFa = "این مسیر جزء پوشه‌های حیاتی ویندوز نیست و آماده گرفتن مالکیت یا حذف اجباری است.";
            rep.DetailEn = "Not a critical OS directory. Ready for ownership unlock or force deletion.";
            return rep;
        }
    }
}
