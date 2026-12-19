using System;
using System.Reflection;

[assembly: AssemblyTitle("ForceDelete Assistant - Access is Denied Folder Remover")]
[assembly: AssemblyDescription("Native Windows tool to unlock, take ownership, and force-delete Access Denied / locked files and folders (Win 7-11)")]
[assembly: AssemblyCompany("separ32")]
[assembly: AssemblyProduct("ForceDelete Assistant")]
[assembly: AssemblyCopyright("Copyright © 2026 separ32")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace ForceDelete
{
    public static class AppInfo
    {
        public const string AppName = "ForceDelete Assistant";
        public const string Version = "1.0.0";
        public const string GitHubRepoUrl = "https://github.com/separ32/Access-is-denied-Folder-Remover";
        public const string GitHubLatestReleaseApi = "https://api.github.com/repos/separ32/Access-is-denied-Folder-Remover/releases/latest";
    }
}
