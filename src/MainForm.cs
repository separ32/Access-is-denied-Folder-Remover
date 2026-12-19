using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using ForceDelete.Services;

namespace ForceDelete
{
    public class MainForm : Form
    {
        private bool _isPersian = true;
        private TextBox _txtPath;
        private Label _lblSafetyTitle;
        private Label _lblSafetyDetail;
        private Panel _safetyCard;
        private RichTextBox _console;

        private Button _btnBrowseFolder;
        private Button _btnBrowseFile;
        private Button _btnForceDelete;
        private Button _btnUnlockOnly;
        private Button _btnScheduleReboot;
        private Button _btnExportScript;
        private Button _btnContextMenu;
        private Button _btnLang;
        private Button _btnUpdate;

        private Label _lblHeaderTitle;
        private Label _lblHeaderSub;
        private Label _lblDropHint;

        private static readonly Color BgMain = Color.FromArgb(13, 18, 30);
        private static readonly Color BgCard = Color.FromArgb(24, 32, 50);
        private static readonly Color BorderCol = Color.FromArgb(51, 65, 85);
        private static readonly Color Crimson = Color.FromArgb(220, 38, 38);
        private static readonly Color Sky = Color.FromArgb(14, 165, 233);
        private static readonly Color Emerald = Color.FromArgb(16, 185, 129);
        private static readonly Color Amber = Color.FromArgb(245, 158, 11);

        public MainForm(string initialPath)
        {
            this.Text = AppInfo.AppName + " v" + AppInfo.Version;
            this.Size = new Size(860, 650);
            this.MinimumSize = new Size(760, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = BgMain;
            this.ForeColor = Color.White;
            this.AllowDrop = true;

            try
            {
                Icon ic = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
                if (ic != null) this.Icon = ic;
            }
            catch { }

            BuildUI();
            ApplyLanguage();

            if (!string.IsNullOrWhiteSpace(initialPath))
            {
                _txtPath.Text = initialPath;
                UpdateSafetyUI();
            }

            this.DragEnter += delegate(object s, DragEventArgs e)
            {
                if (e.Data.GetDataPresent(DataFormats.FileDrop))
                    e.Effect = DragDropEffects.Copy;
            };
            this.DragDrop += delegate(object s, DragEventArgs e)
            {
                string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null && files.Length > 0)
                {
                    _txtPath.Text = files[0];
                    UpdateSafetyUI();
                }
            };
        }

        private void BuildUI()
        {
            // Gradient Header
            Panel header = new Panel { Dock = DockStyle.Top, Height = 82, Padding = new Padding(18, 12, 18, 10) };
            header.Paint += delegate(object s, PaintEventArgs e)
            {
                using (LinearGradientBrush grad = new LinearGradientBrush(
                    header.ClientRectangle,
                    Color.FromArgb(24, 18, 36),
                    Color.FromArgb(64, 18, 28),
                    0f))
                {
                    e.Graphics.FillRectangle(grad, header.ClientRectangle);
                }
                using (Pen p = new Pen(BorderCol, 1))
                {
                    e.Graphics.DrawLine(p, 0, header.Height - 1, header.Width, header.Height - 1);
                }
            };

            FlowLayoutPanel topBtns = new FlowLayoutPanel
            {
                Dock = DockStyle.Left,
                Width = 370,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 14, 0, 0)
            };

            _btnLang = MakeBtn("EN / فارسی", Color.FromArgb(51, 65, 85), 92, 32);
            _btnLang.Click += delegate(object s, EventArgs e)
            {
                _isPersian = !_isPersian;
                ApplyLanguage();
            };

            _btnUpdate = MakeBtn("🔄 آپدیت", Sky, 90, 32);
            _btnUpdate.Click += delegate(object s, EventArgs e) { CheckUpdateAsync(); };

            _btnContextMenu = MakeBtn("+ منوی کلیک راست", Color.FromArgb(99, 102, 241), 162, 32);
            _btnContextMenu.Click += delegate(object s, EventArgs e) { ToggleContextMenu(); };

            topBtns.Controls.Add(_btnLang);
            topBtns.Controls.Add(_btnUpdate);
            topBtns.Controls.Add(_btnContextMenu);

            _lblHeaderTitle = new Label
            {
                Text = "ForceDelete Assistant v" + AppInfo.Version,
                Font = new Font("Tahoma", 14.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Dock = DockStyle.Top,
                Height = 30,
                TextAlign = ContentAlignment.MiddleRight
            };

            _lblHeaderSub = new Label
            {
                Text = "حذف اجباری پوشه‌ها و فایل‌های قفل‌شده (Access is Denied) — ویندوز 7 تا 11",
                Font = new Font("Tahoma", 8.5F),
                ForeColor = Color.FromArgb(248, 180, 180),
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };

            header.Controls.Add(_lblHeaderSub);
            header.Controls.Add(_lblHeaderTitle);
            header.Controls.Add(topBtns);

            // Body container
            Panel body = new Panel { Dock = DockStyle.Fill, Padding = new Padding(18, 14, 18, 14), BackColor = BgMain };

            // 1. Target Path Card
            Panel pathCard = MakeCard(14);
            pathCard.Dock = DockStyle.Top;
            pathCard.Height = 108;

            _lblDropHint = new Label
            {
                Text = "مسیر پوشه یا فایل قفل‌شده را انتخاب کنید یا مستقیم داخل پنجره بکشید (Drag & Drop):",
                Font = new Font("Tahoma", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(226, 232, 240),
                Dock = DockStyle.Top,
                Height = 24,
                TextAlign = ContentAlignment.MiddleRight
            };

            Panel pathRow = new Panel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(0, 6, 0, 0) };

            _txtPath = new TextBox
            {
                Dock = DockStyle.Fill,
                BackColor = BgMain,
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Consolas", 10.5F)
            };
            _txtPath.TextChanged += delegate(object s, EventArgs e) { UpdateSafetyUI(); };

            _btnBrowseFolder = MakeBtn("📁 انتخاب پوشه", Sky, 118, 32);
            _btnBrowseFolder.Dock = DockStyle.Left;
            _btnBrowseFolder.Click += delegate(object s, EventArgs e)
            {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog())
                {
                    if (fbd.ShowDialog() == DialogResult.OK) _txtPath.Text = fbd.SelectedPath;
                }
            };

            Panel g1 = new Panel { Dock = DockStyle.Left, Width = 6 };
            _btnBrowseFile = MakeBtn("📄 انتخاب فایل", Color.FromArgb(71, 85, 105), 110, 32);
            _btnBrowseFile.Dock = DockStyle.Left;
            _btnBrowseFile.Click += delegate(object s, EventArgs e)
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    if (ofd.ShowDialog() == DialogResult.OK) _txtPath.Text = ofd.FileName;
                }
            };
            Panel g2 = new Panel { Dock = DockStyle.Left, Width = 8 };

            pathRow.Controls.Add(_txtPath);
            pathRow.Controls.Add(g2);
            pathRow.Controls.Add(_btnBrowseFile);
            pathRow.Controls.Add(g1);
            pathRow.Controls.Add(_btnBrowseFolder);

            pathCard.Controls.Add(pathRow);
            pathCard.Controls.Add(_lblDropHint);

            // 2. Safety Analyzer Badge Card
            _safetyCard = MakeCard(12);
            _safetyCard.Dock = DockStyle.Top;
            _safetyCard.Height = 68;

            _lblSafetyTitle = new Label
            {
                Text = "تحلیلگر ایمنی مسیر آماده است",
                Font = new Font("Tahoma", 9.5F, FontStyle.Bold),
                ForeColor = Emerald,
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight
            };
            _lblSafetyDetail = new Label
            {
                Text = "مسیرهای حیاتی ویندوز (مثل C:\\Windows و ریشه درایوها) به صورت خودکار محافظت می‌شوند.",
                Font = new Font("Tahoma", 8.5F),
                ForeColor = Color.FromArgb(148, 163, 184),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };
            _safetyCard.Controls.Add(_lblSafetyDetail);
            _safetyCard.Controls.Add(_lblSafetyTitle);

            // 3. Action Buttons Row
            FlowLayoutPanel actionRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 52,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 6, 0, 0)
            };

            _btnForceDelete = MakeBtn("🗑 حذف اجباری کامل (Force Delete)", Crimson, 235, 40);
            _btnForceDelete.Click += delegate(object s, EventArgs e) { RunForceDeleteAsync(); };

            _btnUnlockOnly = MakeBtn("🔓 فقط رفع Access Denied (بدون حذف)", Sky, 235, 40);
            _btnUnlockOnly.Click += delegate(object s, EventArgs e) { RunUnlockOnlyAsync(); };

            _btnScheduleReboot = MakeBtn("🕒 حذف در ریستارت بعدی", Amber, 165, 40);
            _btnScheduleReboot.Click += delegate(object s, EventArgs e) { RunScheduleReboot(); };

            _btnExportScript = MakeBtn("💾 خروجی اسکریپت (.ps1/.bat)", Color.FromArgb(71, 85, 105), 165, 40);
            _btnExportScript.Click += delegate(object s, EventArgs e) { ExportScript(); };

            actionRow.Controls.Add(_btnForceDelete);
            actionRow.Controls.Add(_btnUnlockOnly);
            actionRow.Controls.Add(_btnScheduleReboot);
            actionRow.Controls.Add(_btnExportScript);

            // 4. Live Terminal Output Card
            Panel termCard = MakeCard(10);
            termCard.Dock = DockStyle.Fill;

            _console = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(8, 12, 22),
                ForeColor = Color.FromArgb(134, 239, 172),
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                Font = new Font("Consolas", 9.5F)
            };
            _console.AppendText("=== ForceDelete Assistant v" + AppInfo.Version + " (Admin Ready) ===\r\n");
            termCard.Controls.Add(_console);

            body.Controls.Add(termCard);
            body.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            body.Controls.Add(actionRow);
            body.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            body.Controls.Add(_safetyCard);
            body.Controls.Add(new Panel { Dock = DockStyle.Top, Height = 10 });
            body.Controls.Add(pathCard);

            this.Controls.Add(body);
            this.Controls.Add(header);

            RefreshContextMenuButton();
        }

        private Panel MakeCard(int pad)
        {
            Panel p = new Panel { BackColor = BgCard, Padding = new Padding(pad) };
            p.Paint += delegate(object s, PaintEventArgs e)
            {
                using (Pen pen = new Pen(BorderCol, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
                }
            };
            return p;
        }

        private Button MakeBtn(string text, Color bg, int w, int h)
        {
            Button b = new Button
            {
                Text = text,
                Size = new Size(w, h),
                BackColor = bg,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(3)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void ApplyLanguage()
        {
            RightToLeft rtl = _isPersian ? RightToLeft.Yes : RightToLeft.No;
            ContentAlignment align = _isPersian ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

            _lblHeaderTitle.TextAlign = align;
            _lblHeaderSub.TextAlign = align;
            _lblDropHint.TextAlign = align;
            _lblSafetyTitle.TextAlign = align;
            _lblSafetyDetail.TextAlign = align;

            _lblHeaderSub.Text = _isPersian
                ? "حذف اجباری پوشه‌ها و فایل‌های قفل‌شده (Access is Denied) — ویندوز 7 تا 11"
                : "Force-delete & unlock Access Denied files and folders — Windows 7 to 11";
            _lblDropHint.Text = _isPersian
                ? "مسیر پوشه یا فایل قفل‌شده را انتخاب کنید یا مستقیم داخل پنجره بکشید (Drag & Drop):"
                : "Select a locked file/folder or drag & drop it anywhere on this window:";
            _btnBrowseFolder.Text = _isPersian ? "📁 انتخاب پوشه" : "📁 Folder";
            _btnBrowseFile.Text = _isPersian ? "📄 انتخاب فایل" : "📄 File";
            _btnForceDelete.Text = _isPersian ? "🗑 حذف اجباری کامل (Force Delete)" : "🗑 Force Delete Now";
            _btnUnlockOnly.Text = _isPersian ? "🔓 فقط رفع Access Denied (بدون حذف)" : "🔓 Unlock Permissions Only";
            _btnScheduleReboot.Text = _isPersian ? "🕒 حذف در ریستارت بعدی" : "🕒 Delete on Reboot";
            _btnExportScript.Text = _isPersian ? "💾 خروجی اسکریپت (.ps1/.bat)" : "💾 Export Script";
            _btnUpdate.Text = _isPersian ? "🔄 آپدیت" : "🔄 Update";

            _lblDropHint.RightToLeft = rtl;
            _lblSafetyTitle.RightToLeft = rtl;
            _lblSafetyDetail.RightToLeft = rtl;

            RefreshContextMenuButton();
            UpdateSafetyUI();
        }

        private void RefreshContextMenuButton()
        {
            bool installed = ContextMenuService.IsInstalled();
            if (_isPersian)
                _btnContextMenu.Text = installed ? "✖ حذف از کلیک راست" : "+ منوی کلیک راست";
            else
                _btnContextMenu.Text = installed ? "✖ Remove Context Menu" : "+ Add Context Menu";
            _btnContextMenu.BackColor = installed ? Color.FromArgb(71, 85, 105) : Color.FromArgb(99, 102, 241);
        }

        private void ToggleContextMenu()
        {
            string msg;
            bool ok = ContextMenuService.IsInstalled()
                ? ContextMenuService.Uninstall(out msg)
                : ContextMenuService.Install(out msg);
            LogLine(msg);
            MessageBox.Show(msg, AppInfo.AppName, MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            RefreshContextMenuButton();
        }

        private void UpdateSafetyUI()
        {
            SafetyReport rep = SafetyAnalyzer.Analyze(_txtPath.Text);
            _lblSafetyTitle.Text = _isPersian ? rep.TitleFa : rep.TitleEn;
            _lblSafetyDetail.Text = _isPersian ? rep.DetailFa : rep.DetailEn;

            if (rep.Level == SafetyLevel.Blocked)
            {
                _lblSafetyTitle.ForeColor = Crimson;
                _btnForceDelete.Enabled = false;
                _btnScheduleReboot.Enabled = false;
            }
            else if (rep.Level == SafetyLevel.Caution)
            {
                _lblSafetyTitle.ForeColor = Amber;
                _btnForceDelete.Enabled = !string.IsNullOrWhiteSpace(_txtPath.Text);
                _btnScheduleReboot.Enabled = !string.IsNullOrWhiteSpace(_txtPath.Text);
            }
            else
            {
                _lblSafetyTitle.ForeColor = Emerald;
                _btnForceDelete.Enabled = true;
                _btnScheduleReboot.Enabled = true;
            }
            _btnUnlockOnly.Enabled = !string.IsNullOrWhiteSpace(_txtPath.Text) && rep.Level != SafetyLevel.Blocked;
        }

        private void SetBusy(bool busy)
        {
            _btnForceDelete.Enabled = !busy;
            _btnUnlockOnly.Enabled = !busy;
            _btnScheduleReboot.Enabled = !busy;
            _btnBrowseFolder.Enabled = !busy;
            _btnBrowseFile.Enabled = !busy;
        }

        private void RunForceDeleteAsync()
        {
            string target = _txtPath.Text.Trim();
            if (string.IsNullOrEmpty(target)) return;

            SafetyReport rep = SafetyAnalyzer.Analyze(target);
            if (rep.Level == SafetyLevel.Blocked)
            {
                MessageBox.Show(_isPersian ? rep.DetailFa : rep.DetailEn, AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            string confirmText = _isPersian
                ? "آیا مطمئن هستید که می‌خواهید مسیر زیر را به صورت کامل و غیرقابل بازگشت حذف کنید؟\n\n" + target
                : "Are you sure you want to permanently force-delete:\n\n" + target;
            if (MessageBox.Show(confirmText, AppInfo.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            SetBusy(true);
            ThreadPool.QueueUserWorkItem(delegate
            {
                bool stillLocked;
                bool ok = ForceDeleteEngine.ForceDeletePath(target, LogLine, out stillLocked);
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        SetBusy(false);
                        UpdateSafetyUI();
                        if (ok)
                        {
                            MessageBox.Show(_isPersian ? "حذف با موفقیت کامل انجام شد!" : "Successfully deleted!", AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else if (stillLocked)
                        {
                            string ask = _isPersian
                                ? "این فایل/پوشه توسط یک پردازش فعال ویندوز قفل است.\nآیا می‌خواهید در ریستارت بعدی ویندوز به صورت خودکار حذف شود؟"
                                : "This item is locked by an active OS process.\nSchedule automatic deletion on next Windows reboot?";
                            if (MessageBox.Show(ask, AppInfo.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                            {
                                ForceDeleteEngine.ScheduleDeleteOnReboot(target, LogLine);
                            }
                        }
                    });
                }
            });
        }

        private void RunUnlockOnlyAsync()
        {
            string target = _txtPath.Text.Trim();
            if (string.IsNullOrEmpty(target)) return;

            SetBusy(true);
            ThreadPool.QueueUserWorkItem(delegate
            {
                ForceDeleteEngine.UnlockAndFixPermissions(target, LogLine);
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        SetBusy(false);
                        UpdateSafetyUI();
                        MessageBox.Show(
                            _isPersian ? "مالکیت و مجوزهای دسترسی کامل با موفقیت اعمال شد!" : "Ownership & full NTFS permissions granted!",
                            AppInfo.AppName,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    });
                }
            });
        }

        private void RunScheduleReboot()
        {
            string target = _txtPath.Text.Trim();
            if (string.IsNullOrEmpty(target)) return;
            bool ok = ForceDeleteEngine.ScheduleDeleteOnReboot(target, LogLine);
            MessageBox.Show(
                ok
                    ? (_isPersian ? "در صف حذف خودکار ریستارت بعدی ثبت شد." : "Scheduled for deletion on next reboot.")
                    : (_isPersian ? "ثبت ناموفق بود." : "Failed to schedule deletion."),
                AppInfo.AppName,
                MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Error);
        }

        private void ExportScript()
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PowerShell Script (*.ps1)|*.ps1|Batch Script (*.bat)|*.bat";
                sfd.FileName = "ForceDelete.ps1";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string content = sfd.FileName.EndsWith(".bat", StringComparison.OrdinalIgnoreCase)
                        ? ForceDeleteEngine.GenerateBatchScript(_txtPath.Text)
                        : ForceDeleteEngine.GeneratePowerShellScript(_txtPath.Text);
                    File.WriteAllText(sfd.FileName, content);
                    LogLine("💾 اسکریپت ذخیره شد: " + sfd.FileName);
                }
            }
        }

        private void CheckUpdateAsync()
        {
            _btnUpdate.Enabled = false;
            LogLine("🔄 در حال بررسی بروزرسانی از گیت‌هاب...");
            ThreadPool.QueueUserWorkItem(delegate
            {
                UpdateCheckResult res = UpdateService.CheckForUpdates();
                if (!this.IsDisposed && this.IsHandleCreated)
                {
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        _btnUpdate.Enabled = true;
                        if (res.UpdateAvailable)
                        {
                            if (MessageBox.Show("نسخه جدید v" + res.LatestVersion + " موجود است. دانلود و نصب شود؟", AppInfo.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                            {
                                string msg;
                                if (UpdateService.DownloadAndApply(res, out msg))
                                {
                                    MessageBox.Show(msg, AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    Application.Exit();
                                }
                                else
                                {
                                    MessageBox.Show(msg, AppInfo.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                                }
                            }
                        }
                        else
                        {
                            LogLine("✔ شما از آخرین نسخه (v" + AppInfo.Version + ") استفاده می‌کنید.");
                        }
                    });
                }
            });
        }

        private void LogLine(string line)
        {
            if (this.IsDisposed || !this.IsHandleCreated) return;
            this.BeginInvoke((MethodInvoker)delegate
            {
                _console.AppendText(line + Environment.NewLine);
                _console.ScrollToCaret();
            });
        }
    }
}
