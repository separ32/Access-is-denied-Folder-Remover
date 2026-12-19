using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace ForceDelete.Services
{
    public static class ForceDeleteEngine
    {
        private const int MOVEFILE_DELAY_UNTIL_REBOOT = 0x4;

        [DllImport("kernel32.dll", SetLastError = true, CharSet = CharSet.Unicode)]
        private static extern bool MoveFileEx(string lpExistingFileName, string lpNewFileName, int dwFlags);

        public static bool UnlockAndFixPermissions(string rawPath, Action<string> log)
        {
            string target = rawPath.Trim().Trim('"').TrimEnd('\\');
            bool isDir = Directory.Exists(target) || Directory.Exists(@"\\?\" + target);

            Emit(log, "=== شروع رفع Access Denied و گرفتن مالکیت ===");
            Emit(log, "مسیر هدف: " + target);

            // Stage 1: Strip ReadOnly, Hidden, System attributes
            Emit(log, "[1/3] حذف ویژگی‌های Read-Only / Hidden / System ...");
            if (isDir)
            {
                RunProcess("attrib", string.Format("-r -s -h \"{0}\\*.*\" /s /d", target), log, 25000);
                RunProcess("attrib", string.Format("-r -s -h \"{0}\"", target), log, 10000);
            }
            else
            {
                RunProcess("attrib", string.Format("-r -s -h \"{0}\"", target), log, 10000);
            }

            // Stage 2: Take Ownership (Administrators group /A + Recursive /R for folders)
            Emit(log, "[2/3] گرفتن مالکیت کامل فایل/پوشه (takeown) ...");
            if (isDir)
            {
                RunProcess("takeown", string.Format("/F \"{0}\" /A /R /D Y", target), log, 60000);
                RunProcess("takeown", string.Format("/F \"{0}\" /R /D Y", target), log, 60000);
            }
            else
            {
                RunProcess("takeown", string.Format("/F \"{0}\" /A", target), log, 30000);
                RunProcess("takeown", string.Format("/F \"{0}\"", target), log, 30000);
            }

            // Stage 3: Reset & Grant Full Control using language-independent SIDs (*S-1-5-32-544 = Administrators, *S-1-1-0 = Everyone)
            Emit(log, "[3/3] بازنشانی و اعطای دسترسی کامل NTFS (icacls) ...");
            string recFlag = isDir ? " /T /C /Q" : " /C /Q";
            RunProcess("icacls", string.Format("\"{0}\" /reset{1}", target, recFlag), log, 60000);
            RunProcess("icacls", string.Format("\"{0}\" /grant *S-1-5-32-544:F{1}", target, recFlag), log, 60000);
            RunProcess("icacls", string.Format("\"{0}\" /grant *S-1-1-0:F{1}", target, recFlag), log, 60000);

            Emit(log, "✔ عملیات گرفتن مالکیت و اصلاح مجوزها (Access Denied Fix) به پایان رسید.");
            return true;
        }

        public static bool ForceDeletePath(string rawPath, Action<string> log, out bool stillLocked)
        {
            stillLocked = false;
            string target = rawPath.Trim().Trim('"').TrimEnd('\\');
            bool isDir = Directory.Exists(target) || Directory.Exists(@"\\?\" + target);

            UnlockAndFixPermissions(target, log);

            Emit(log, "[4/5] تلاش برای حذف مستقیم فایل/پوشه ...");
            if (TryDirectDelete(target, isDir, log))
            {
                Emit(log, "🎉 حذف با موفقیت کامل انجام شد!");
                return true;
            }

            // Stage 5: Stubborn / Long-Path / Reserved-Name fallback using Robocopy /MIR trick!
            if (isDir)
            {
                Emit(log, "[5/5] استفاده از تکنیک پیشرفته Robocopy Empty-Mirror برای مسیرهای طولانی و قفل‌شده ...");
                string emptyDir = Path.Combine(Path.GetTempPath(), "FD_Empty_" + Guid.NewGuid().ToString("N"));
                try
                {
                    Directory.CreateDirectory(emptyDir);
                    RunProcess("robocopy", string.Format("\"{0}\" \"{1}\" /MIR /R:1 /W:1 /NFL /NDL /NJH /NJS /NP", emptyDir, target), log, 60000);
                    RunProcess("cmd.exe", string.Format("/c rd /s /q \"\\\\?\\{0}\"", target), log, 20000);
                }
                finally
                {
                    try { if (Directory.Exists(emptyDir)) Directory.Delete(emptyDir, true); } catch { }
                }

                if (!Directory.Exists(target) && !Directory.Exists(@"\\?\" + target))
                {
                    Emit(log, "🎉 پوشه سرسخت با تکنیک Robocopy با موفقیت کامل حذف شد!");
                    return true;
                }
            }
            else
            {
                RunProcess("cmd.exe", string.Format("/c del /f /q /a \"\\\\?\\{0}\"", target), log, 15000);
                if (!File.Exists(target) && !File.Exists(@"\\?\" + target))
                {
                    Emit(log, "🎉 فایل با موفقیت کامل حذف شد!");
                    return true;
                }
            }

            stillLocked = true;
            Emit(log, "⚠ فایل/پوشه هنوز توسط یک پردازش فعال ویندوز قفل است. می‌توانید گزینه «حذف در ریستارت بعدی» را بزنید.");
            return false;
        }

        private static bool TryDirectDelete(string target, bool isDir, Action<string> log)
        {
            try
            {
                if (isDir)
                {
                    if (Directory.Exists(target)) Directory.Delete(target, true);
                    if (Directory.Exists(@"\\?\" + target)) Directory.Delete(@"\\?\" + target, true);
                    return !Directory.Exists(target) && !Directory.Exists(@"\\?\" + target);
                }
                else
                {
                    if (File.Exists(target))
                    {
                        File.SetAttributes(target, FileAttributes.Normal);
                        File.Delete(target);
                    }
                    if (File.Exists(@"\\?\" + target))
                    {
                        File.Delete(@"\\?\" + target);
                    }
                    return !File.Exists(target) && !File.Exists(@"\\?\" + target);
                }
            }
            catch (Exception ex)
            {
                Emit(log, "  حذف استاندارد ناموفق بود: " + ex.Message);
                return false;
            }
        }

        public static bool ScheduleDeleteOnReboot(string rawPath, Action<string> log)
        {
            string target = rawPath.Trim().Trim('"').TrimEnd('\\');
            bool ok = MoveFileEx(target, null, MOVEFILE_DELAY_UNTIL_REBOOT);
            if (ok)
            {
                Emit(log, "✔ مسیر با موفقیت در صف حذف خودکار ریستارت بعدی ویندوز (PendingFileRenameOperations) ثبت شد.");
            }
            else
            {
                Emit(log, "✖ ثبت در صف ریستارت ناموفق بود (کد خطا: " + Marshal.GetLastWin32Error() + ").");
            }
            return ok;
        }

        public static string GeneratePowerShellScript(string targetPath)
        {
            string p = string.IsNullOrWhiteSpace(targetPath) ? @"C:\Path\To\Folder" : targetPath.Trim().Trim('"');
            return
                "# ForceDelete Assistant PowerShell Script\r\n" +
                "# Run as Administrator\r\n" +
                "$target = \"" + p + "\"\r\n" +
                "attrib -r -s -h \"$target\\*.*\" /s /d\r\n" +
                "takeown /F \"$target\" /A /R /D Y\r\n" +
                "icacls \"$target\" /reset /T /C /Q\r\n" +
                "icacls \"$target\" /grant *S-1-5-32-544:F /T /C /Q\r\n" +
                "icacls \"$target\" /grant *S-1-1-0:F /T /C /Q\r\n" +
                "Remove-Item -LiteralPath $target -Recurse -Force\r\n";
        }

        public static string GenerateBatchScript(string targetPath)
        {
            string p = string.IsNullOrWhiteSpace(targetPath) ? @"C:\Path\To\Folder" : targetPath.Trim().Trim('"');
            return
                "@echo off\r\n" +
                ":: ForceDelete Assistant Batch Script (Run as Administrator)\r\n" +
                "set \"TARGET=" + p + "\"\r\n" +
                "attrib -r -s -h \"%TARGET%\\*.*\" /s /d\r\n" +
                "takeown /F \"%TARGET%\" /A /R /D Y\r\n" +
                "icacls \"%TARGET%\" /reset /T /C /Q\r\n" +
                "icacls \"%TARGET%\" /grant *S-1-5-32-544:F /T /C /Q\r\n" +
                "icacls \"%TARGET%\" /grant *S-1-1-0:F /T /C /Q\r\n" +
                "rd /s /q \"\\\\?\\%TARGET%\"\r\n" +
                "del /f /q /a \"\\\\?\\%TARGET%\" 2>nul\r\n" +
                "pause\r\n";
        }

        private static void RunProcess(string file, string args, Action<string> log, int timeoutMs)
        {
            Emit(log, "> " + file + " " + args);
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = file,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8,
                    StandardErrorEncoding = Encoding.UTF8
                };

                using (Process p = Process.Start(psi))
                {
                    if (p == null) return;
                    p.WaitForExit(timeoutMs);
                    if (!p.HasExited) { try { p.Kill(); } catch { } }
                }
            }
            catch (Exception ex)
            {
                Emit(log, "  [ERR] " + ex.Message);
            }
        }

        private static void Emit(Action<string> log, string msg)
        {
            if (log != null) log(string.Format("[{0:HH:mm:ss}] {1}", DateTime.Now, msg));
        }
    }
}
