<div align="center">

# 🗑 ForceDelete Assistant — Access is Denied Folder Remover

**A lightweight, single-file native Windows desktop utility to unlock NTFS permissions, take ownership, and force-delete stubborn "Access is Denied", locked, or long-path files and folders.**

[![Release](https://img.shields.io/github/v/release/separ32/Access-is-denied-Folder-Remover?style=for-the-badge&color=dc2626)](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)
[![Platform](https://img.shields.io/badge/Platform-Windows%20Desktop-0ea5e9?style=for-the-badge)](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)
[![License](https://img.shields.io/badge/License-MIT-10b981?style=for-the-badge)](LICENSE)

</div>

---

## 🇬🇧 English Overview

**ForceDelete Assistant** (`ForceDelete.exe`) is a portable, zero-dependency Windows utility with Administrator elevation that unlocks broken NTFS permissions and removes stubborn folders and files that Windows Explorer refuses to delete.

### ✨ Key Features
- **5-Stage Force Delete Engine:**
  1. Strips `Read-Only`, `Hidden`, and `System` attributes recursively (`attrib`).
  2. Takes full ownership for the Administrators group and current user (`takeown /A /R /D Y`).
  3. Resets and grants Full Control NTFS permissions using universal language-independent SIDs (`icacls /reset`, `*S-1-5-32-544`, `*S-1-1-0`).
  4. Handles extended-length paths (`\\?\`) and stubborn/reserved-name folders via the **Robocopy Empty-Mirror (`/MIR`)** technique.
  5. **Delete on Next Reboot:** Uses Win32 `MoveFileEx` (`MOVEFILE_DELAY_UNTIL_REBOOT`) for files actively locked by OS drivers or services.
- **Unlock Permissions Only Mode (No Deletion):** Fix `Access is Denied` errors and regain access to folders without deleting their contents.
- **Built-in OS Path Safety Analyzer:** Automatically blocks critical system paths (drive roots like `C:\`, `C:\Windows`, `System32`, `Program Files`, `Users`) to prevent accidental system damage.
- **One-Click Windows Right-Click Context Menu:** Add or remove `"Force Delete"` directly in File Explorer's right-click menu for files and folders.
- **Drag & Drop + Live Terminal + Script Export:** Drag any locked item onto the window, watch commands live, or export standalone `.ps1` / `.bat` scripts.
- **Bilingual UI (English / Persian) & GitHub Auto-Updater.**

### 📥 Download & Build
- Download the latest portable `ForceDelete.exe` from **[Releases](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)**.
- Build from source on Windows:
  ```powershell
  .\build.ps1
  ```

---

<div dir="rtl">

## 🇮🇷 معرفی فارسی

**ForceDelete Assistant** (`ForceDelete.exe`) یک ابزار دسکتاپ تک‌فایل و بومی برای ویندوز است که با دسترسی Administrator مشکل خطای `Access is Denied` را برطرف کرده و پوشه‌ها و فایل‌های قفل‌شده یا با مسیرهای طولانی را به صورت کامل حذف می‌کند.

### ✨ امکانات کلیدی
- **موتور حذف اجباری ۵ مرحله‌ای:**
  1. حذف ویژگی‌های `Read-Only / Hidden / System` (`attrib`)
  2. گرفتن مالکیت کامل فایل/پوشه (`takeown /A /R /D Y`)
  3. بازنشانی و اعطای دسترسی کامل NTFS با SIDهای جهانی (`icacls /reset` و `*S-1-5-32-544` / `*S-1-1-0`)
  4. حذف مستقیم و پشتیبانی از مسیرهای طولانی (`\\?\`) + تکنیک **Robocopy Empty-Mirror** برای پوشه‌های سرسخت و مسیرهای بالای ۲۶۰ کاراکتر
  5. **حذف خودکار در ریستارت بعدی ویندوز** (`MoveFileEx` / `DELAY_UNTIL_REBOOT`) برای فایل‌های قفل‌شده توسط سیستم‌عامل
- **حالت فقط رفع Access Denied (بدون حذف):** گرفتن مالکیت و باز کردن قفل پوشه بدون پاک‌کردن محتویات آن.
- **تحلیلگر هوشمند ایمنی مسیر:** جلوگیری خودکار از حذف اشتباهی ریشه درایوها (`C:\`) و پوشه‌های حیاتی ویندوز (`C:\Windows`, `System32`, `Program Files`, `Users`).
- **افزودن یک‌کلیکی به منوی کلیک راست ویندوز (Context Menu)** برای فایل‌ها و پوشه‌ها.
- **پشتیبانی از Drag & Drop، ترمینال زنده داخلی و خروجی اسکریپت `.ps1` / `.bat`**.
- **رابط کاربری دوزبانه فارسی/انگلیسی و بروزرسانی خودکار از گیت‌هاب.**

### 📥 دانلود و ساخت از سورس
- آخرین نسخه `ForceDelete.exe` را از بخش **[Releases](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)** دانلود و اجرا کنید.
- برای ساخت از سورس در PowerShell:
  ```powershell
  .\build.ps1
  ```

</div>
