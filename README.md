<div align="center">

# 🗑 ForceDelete Assistant — Access is Denied Folder Remover

**ابزار دسکتاپ ویندوزی برای رفع خطای Access is Denied، گرفتن مالکیت و حذف اجباری پوشه‌ها و فایل‌های قفل‌شده (Windows 7 تا 11)**

*A lightweight, single-file native Windows desktop utility to unlock NTFS permissions, take ownership, and force-delete stubborn "Access is Denied" / locked / long-path files and folders.*

[![Release](https://img.shields.io/github/v/release/separ32/Access-is-denied-Folder-Remover?style=for-the-badge&color=dc2626)](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)
[![Platform](https://img.shields.io/badge/Windows-7%20%7C%208%20%7C%2010%20%7C%2011-0ea5e9?style=for-the-badge)](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)
[![License](https://img.shields.io/badge/License-MIT-10b981?style=for-the-badge)](LICENSE)

</div>

---

<div dir="rtl">

## ✨ امکانات کلیدی

- **اجرای تک‌فایل و بومی روی ویندوز 7 SP1 تا 11 (32 و 64 بیتی)** بدون نیاز به نصب هیچ پیش‌نیازی.
- **موتور حذف اجباری ۵ مرحله‌ای:**
  1. حذف ویژگی‌های `Read-Only / Hidden / System` (`attrib`)
  2. گرفتن مالکیت کامل فایل/پوشه (`takeown /A /R /D Y`)
  3. بازنشانی و اعطای دسترسی کامل NTFS با SIDهای جهانی (`icacls /reset` و `*S-1-5-32-544` / `*S-1-1-0`)
  4. حذف مستقیم و پشتیبانی از مسیرهای طولانی (`\\?\`) + تکنیک **Robocopy Empty-Mirror** برای پوشه‌های سرسخت و مسیرهای بالای ۲۶۰ کاراکتر
  5. **حذف خودکار در ریستارت بعدی ویندوز** (`MoveFileEx` / `DELAY_UNTIL_REBOOT`) برای فایل‌های قفل‌شده توسط سیستم‌عامل
- **حالت فقط رفع Access Denied (بدون حذف):** گرفتن مالکیت و باز کردن قفل پوشه بدون پاک‌کردن محتویات آن.
- **تحلیلگر هوشمند ایمنی مسیر:** جلوگیری خودکار از حذف اشتباهی ریشه درایوها (`C:\`) و پوشه‌های حیاتی ویندوز (`C:\Windows`, `System32`, `Program Files`, `Users`).
- **افزودن یک‌کلیکی به منوی کلیک راست ویندوز (Context Menu)** برای فایل‌ها و پوشه‌ها.
- **پشتیبانی از Drag & Drop** (کشیدن و رها کردن پوشه یا فایل داخل پنجره).
- **دوزبانه فارسی (RTL) و انگلیسی (LTR)** + **ترمینال زنده داخلی** + **خروجی اسکریپت `.ps1` و `.bat`**.
- **بروزرسانی خودکار از گیت‌هاب** با پشتیبانی از TLS 1.2 حتی روی ویندوز 7.

## 📥 دانلود و اجرا

آخرین نسخه `ForceDelete.exe` را از بخش **[Releases](https://github.com/separ32/Access-is-denied-Folder-Remover/releases/latest)** دانلود و اجرا کنید.

## 🛠 ساخت از سورس (Build from Source)

```powershell
.\build.ps1
```

</div>
