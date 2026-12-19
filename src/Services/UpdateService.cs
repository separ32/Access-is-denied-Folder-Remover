using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace ForceDelete.Services
{
    public class UpdateCheckResult
    {
        public bool UpdateAvailable { get; set; }
        public string LatestVersion { get; set; }
        public string DownloadUrl { get; set; }
        public string ErrorMessage { get; set; }
    }

    public static class UpdateService
    {
        public static void EnsureTls12()
        {
            try { ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls; } catch { }
        }

        public static UpdateCheckResult CheckForUpdates()
        {
            EnsureTls12();
            UpdateCheckResult res = new UpdateCheckResult { LatestVersion = AppInfo.Version };
            try
            {
                HttpWebRequest req = (HttpWebRequest)WebRequest.Create(AppInfo.GitHubLatestReleaseApi);
                req.UserAgent = "ForceDelete-Updater/" + AppInfo.Version;
                req.Accept = "application/vnd.github.v3+json";
                req.Timeout = 10000;

                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader sr = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    JavaScriptSerializer ser = new JavaScriptSerializer();
                    Dictionary<string, object> data = ser.Deserialize<Dictionary<string, object>>(sr.ReadToEnd());
                    if (data == null || !data.ContainsKey("tag_name")) return res;

                    string latest = Convert.ToString(data["tag_name"]).Trim().TrimStart('v', 'V');
                    res.LatestVersion = latest;

                    if (data.ContainsKey("assets") && data["assets"] is ArrayList)
                    {
                        foreach (object obj in (ArrayList)data["assets"])
                        {
                            Dictionary<string, object> a = obj as Dictionary<string, object>;
                            if (a == null) continue;
                            string name = a.ContainsKey("name") ? Convert.ToString(a["name"]) : "";
                            string url = a.ContainsKey("browser_download_url") ? Convert.ToString(a["browser_download_url"]) : "";
                            if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(url))
                            {
                                res.DownloadUrl = url;
                                break;
                            }
                        }
                    }

                    res.UpdateAvailable = new Version(Normalize(latest)) > new Version(Normalize(AppInfo.Version));
                }
            }
            catch (Exception ex)
            {
                res.ErrorMessage = ex.Message;
            }
            return res;
        }

        private static string Normalize(string v)
        {
            string[] p = (v ?? "0.0.0").Split('.');
            if (p.Length == 1) return p[0] + ".0.0";
            if (p.Length == 2) return p[0] + "." + p[1] + ".0";
            return p[0] + "." + p[1] + "." + p[2];
        }

        public static bool DownloadAndApply(UpdateCheckResult info, out string message)
        {
            EnsureTls12();
            message = "";
            if (info == null || string.IsNullOrEmpty(info.DownloadUrl))
            {
                message = "لینک دانلود یافت نشد.";
                return false;
            }
            try
            {
                string tmp = Path.Combine(Path.GetTempPath(), "ForceDelete_New.exe");
                using (WebClient wc = new WebClient())
                {
                    wc.Headers.Add("User-Agent", "ForceDelete-Updater/" + AppInfo.Version);
                    wc.DownloadFile(info.DownloadUrl, tmp);
                }

                string cur = Application.ExecutablePath;
                string bat = Path.Combine(Path.GetTempPath(), "fd_update.bat");
                int pid = Process.GetCurrentProcess().Id;
                File.WriteAllText(bat,
                    "@echo off\r\n" +
                    ":wait\r\n" +
                    "tasklist /FI \"PID eq " + pid + "\" 2>nul | find \"" + pid + "\" >nul\r\n" +
                    "if not errorlevel 1 (ping 127.0.0.1 -n 2 >nul & goto wait)\r\n" +
                    "copy /Y \"" + tmp + "\" \"" + cur + "\" >nul\r\n" +
                    "start \"\" \"" + cur + "\"\r\n" +
                    "del \"" + tmp + "\" >nul 2>&1\r\n" +
                    "del \"%~f0\" >nul 2>&1\r\n",
                    Encoding.ASCII);

                Process.Start(new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c \"" + bat + "\"",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true
                });
                message = "نسخه جدید دانلود شد و برنامه اکنون ریستارت می‌شود.";
                return true;
            }
            catch (Exception ex)
            {
                message = "خطا در بروزرسانی: " + ex.Message;
                return false;
            }
        }
    }
}
