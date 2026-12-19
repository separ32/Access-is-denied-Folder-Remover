using System;
using System.Windows.Forms;
using Microsoft.Win32;

namespace ForceDelete.Services
{
    public static class ContextMenuService
    {
        private const string FolderKey = @"Directory\shell\ForceDeleteAssistant";
        private const string FileKey = @"*\shell\ForceDeleteAssistant";

        public static bool IsInstalled()
        {
            try
            {
                using (RegistryKey k = Registry.ClassesRoot.OpenSubKey(FolderKey))
                {
                    return k != null;
                }
            }
            catch
            {
                return false;
            }
        }

        public static bool Install(out string message)
        {
            try
            {
                string exe = Application.ExecutablePath;
                InstallKey(FolderKey, exe);
                InstallKey(FileKey, exe);
                message = "گزینه «Force Delete (حذف اجباری)» با موفقیت به منوی کلیک راست ویندوز اضافه شد!";
                return true;
            }
            catch (Exception ex)
            {
                message = "خطا در ثبت منوی کلیک راست: " + ex.Message;
                return false;
            }
        }

        private static void InstallKey(string subKey, string exePath)
        {
            using (RegistryKey key = Registry.ClassesRoot.CreateSubKey(subKey))
            {
                key.SetValue("", "Force Delete (حذف اجباری)");
                key.SetValue("Icon", "\"" + exePath + "\",0");
                using (RegistryKey cmd = key.CreateSubKey("command"))
                {
                    cmd.SetValue("", "\"" + exePath + "\" \"%1\"");
                }
            }
        }

        public static bool Uninstall(out string message)
        {
            try
            {
                Registry.ClassesRoot.DeleteSubKeyTree(FolderKey, false);
                Registry.ClassesRoot.DeleteSubKeyTree(FileKey, false);
                message = "گزینه «Force Delete» از منوی کلیک راست ویندوز حذف شد.";
                return true;
            }
            catch (Exception ex)
            {
                message = "خطا در حذف منوی کلیک راست: " + ex.Message;
                return false;
            }
        }
    }
}
