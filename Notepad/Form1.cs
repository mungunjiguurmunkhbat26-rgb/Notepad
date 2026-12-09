using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Notepad
{
    public class Form1 : Form
    {
        private const string AppName = "Тэмдэглэлийн дэвтэр";

        private readonly MenuStrip menuStrip1 = new MenuStrip();
        private readonly RichTextBox richTextBox1 = new RichTextBox();
        private readonly StatusStrip statusStrip1 = new StatusStrip();
        private readonly ToolStripStatusLabel toolStripStatusLabel1 = new ToolStripStatusLabel();
        private readonly ToolStripStatusLabel lineColumnLabel = new ToolStripStatusLabel();
        private ToolStripMenuItem wordWrapItem;
        private ToolStripMenuItem statusBarItem;

        private string currentFilePath = "";
        private bool isTextChanged = false;
        private bool isLoading = false;

        public Form1()
        {
            ToolStripManager.Renderer = new ToolStripProfessionalRenderer(new ModernColors())
            {
                RoundedEdges = false
            };

            BuildUI();
            ApplyTheme();
            UpdateTitle();
            UpdateStatus();
        }

        // UI БҮТЭЭХ
        private void BuildUI()
        {
            Font = new Font("Segoe UI", 9.5F);
            ClientSize = new Size(900, 560);
            MinimumSize = new Size(480, 320);
            StartPosition = FormStartPosition.CenterScreen;

            // Текст талбар
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.Font = new Font("Consolas", 12F);
            richTextBox1.AcceptsTab = true;
            richTextBox1.DetectUrls = false;
            richTextBox1.HideSelection = false;
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            richTextBox1.SelectionChanged += (s, e) => UpdateStatus();

            // Төлвийн мөр
            toolStripStatusLabel1.Text = "Бэлэн";
            toolStripStatusLabel1.Spring = true;
            toolStripStatusLabel1.TextAlign = ContentAlignment.MiddleLeft;
            lineColumnLabel.Text = "Мөр: 1 | Багана: 1";
            statusStrip1.SizingGrip = false;
            statusStrip1.Items.Add(toolStripStatusLabel1);
            statusStrip1.Items.Add(lineColumnLabel);

            // Цэс
            menuStrip1.GripStyle = ToolStripGripStyle.Hidden;
            menuStrip1.Padding = new Padding(8, 4, 8, 4);

            // Файл
            var file = new ToolStripMenuItem("Файл");
            file.DropDownItems.Add(CreateItem("Шинэ", New_Click, Keys.Control | Keys.N));
            file.DropDownItems.Add(CreateItem("Нээх...", Open_Click, Keys.Control | Keys.O));
            file.DropDownItems.Add(CreateItem("Хадгалах", Save_Click, Keys.Control | Keys.S));
            file.DropDownItems.Add(CreateItem("Өөрөөр хадгалах...", SaveAs_Click, Keys.Control | Keys.Shift | Keys.S));
            file.DropDownItems.Add(new ToolStripSeparator());
            file.DropDownItems.Add(CreateItem("Гарах", Exit_Click));

            // Засвар (Ctrl+Z/Y/X/C/V/A-г RichTextBox өөрөө боловсруулна)
            var edit = new ToolStripMenuItem("Засвар");
            edit.DropDownItems.Add(CreateItem("Буцаах", Undo_Click, Keys.None, "Ctrl+Z"));
            edit.DropDownItems.Add(CreateItem("Дахин хийх", Redo_Click, Keys.None, "Ctrl+Y"));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(CreateItem("Таслах", Cut_Click, Keys.None, "Ctrl+X"));
            edit.DropDownItems.Add(CreateItem("Хуулах", Copy_Click, Keys.None, "Ctrl+C"));
            edit.DropDownItems.Add(CreateItem("Буулгах", Paste_Click, Keys.None, "Ctrl+V"));
            edit.DropDownItems.Add(CreateItem("Устгах", Delete_Click, Keys.None, "Del"));
            edit.DropDownItems.Add(new ToolStripSeparator());
            edit.DropDownItems.Add(CreateItem("Бүгдийг сонгох", SelectAll_Click, Keys.None, "Ctrl+A"));

            // Формат
            var format = new ToolStripMenuItem("Формат");
            wordWrapItem = CreateItem("Мөр таслах", WordWrap_Click);
            wordWrapItem.CheckOnClick = true;
            wordWrapItem.Checked = true;
            format.DropDownItems.Add(wordWrapItem);
            format.DropDownItems.Add(CreateItem("Фонт...", Font_Click));

            // Харах
            var view = new ToolStripMenuItem("Харах");
            statusBarItem = CreateItem("Төлвийн мөр", StatusBar_Click);
            statusBarItem.CheckOnClick = true;
            statusBarItem.Checked = true;
            view.DropDownItems.Add(statusBarItem);

            // Тусламж
            var help = new ToolStripMenuItem("Тусламж");
            help.DropDownItems.Add(CreateItem("Тэмдэглэлийн дэвтэрийн тухай", About_Click));

            menuStrip1.Items.AddRange(new ToolStripItem[] { file, edit, format, view, help });

            // Dock дараалал: Fill, Bottom, хамгийн сүүлд Top
            Controls.Add(richTextBox1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
        }

        private static ToolStripMenuItem CreateItem(
            string text, EventHandler onClick,
            Keys shortcut = Keys.None, string displayShortcut = null)
        {
            var item = new ToolStripMenuItem(text);
            if (shortcut != Keys.None) item.ShortcutKeys = shortcut;
            if (displayShortcut != null) item.ShortcutKeyDisplayString = displayShortcut;
            item.Click += onClick;
            return item;
        }

        // ӨНГӨНИЙ ЗАГВАР
        private void ApplyTheme()
        {
            BackColor = Theme.Bg;
            ForeColor = Theme.Text;

            richTextBox1.BackColor = Theme.Bg;
            richTextBox1.ForeColor = Theme.Text;

            menuStrip1.BackColor = Theme.Surface;
            menuStrip1.ForeColor = Theme.Text;
            statusStrip1.BackColor = Theme.Surface;
            toolStripStatusLabel1.ForeColor = Theme.Muted;
            lineColumnLabel.ForeColor = Theme.Muted;

            foreach (ToolStripItem item in menuStrip1.Items)
                StyleItem(item);
        }

        private static void StyleItem(ToolStripItem item)
        {
            item.ForeColor = Theme.Text;

            if (item is ToolStripMenuItem menu)
            {
                menu.DropDown.BackColor = Theme.Surface;
                foreach (ToolStripItem child in menu.DropDownItems)
                    StyleItem(child);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.UseDarkTitleBar(Handle);
        }

        // ТЕКСТ ӨӨРЧЛӨГДӨХ
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (!isLoading)
            {
                isTextChanged = true;
                UpdateTitle();
            }
            UpdateStatus();
        }

        // ШИНЭ
        private void New_Click(object sender, EventArgs e)
        {
            if (!ConfirmSave()) return;

            isLoading = true;
            richTextBox1.Clear();
            richTextBox1.ClearUndo();
            isLoading = false;

            currentFilePath = "";
            isTextChanged = false;

            UpdateTitle();
            UpdateStatus();
        }

        // НЭЭХ
        private void Open_Click(object sender, EventArgs e)
        {
            if (!ConfirmSave()) return;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*";
                dialog.Title = "Файл нээх";

                if (dialog.ShowDialog() != DialogResult.OK) return;

                try
                {
                    isLoading = true;
                    richTextBox1.Text = File.ReadAllText(dialog.FileName);
                    richTextBox1.ClearUndo();

                    currentFilePath = dialog.FileName;
                    isTextChanged = false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Алдаа",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    isLoading = false;
                }

                UpdateTitle();
                UpdateStatus();
            }
        }

        // ХАДГАЛАХ
        private void Save_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentFilePath))
                SaveAs();
            else
                SaveFile();
        }

        private void SaveAs_Click(object sender, EventArgs e)
        {
            SaveAs();
        }

        private bool SaveAs()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Текст файл (*.txt)|*.txt|Бүх файл (*.*)|*.*";
                dialog.Title = "Өөрөөр хадгалах";
                dialog.FileName = "Нэргүй.txt";
                dialog.DefaultExt = "txt";
                dialog.AddExtension = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string oldPath = currentFilePath;
                    currentFilePath = dialog.FileName;

                    if (SaveFile())
                        return true;

                    currentFilePath = oldPath;
                    UpdateTitle();
                }
            }
            return false;
        }

        private bool SaveFile()
        {
            try
            {
                File.WriteAllText(currentFilePath, richTextBox1.Text, new UTF8Encoding(false));

                isTextChanged = false;
                UpdateTitle();
                toolStripStatusLabel1.Text = "Хадгалагдлаа";
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Алдаа",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ХАДГАЛАХ ЭСЭХИЙГ АСУУХ
        private bool ConfirmSave()
        {
            if (!isTextChanged)
                return true;

            DialogResult result = MessageBox.Show(
                "Өөрчлөлтийг хадгалах уу?",
                AppName,
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Cancel) return false;
            if (result == DialogResult.No) return true;

            if (string.IsNullOrEmpty(currentFilePath))
                return SaveAs();

            return SaveFile();
        }

        // ЗАСВАР
        private void Undo_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            if (richTextBox1.CanUndo) richTextBox1.Undo();
        }

        private void Redo_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            if (richTextBox1.CanRedo) richTextBox1.Redo();
        }

        private void Cut_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            richTextBox1.Cut();
        }

        private void Copy_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            richTextBox1.Copy();
        }

        private void Paste_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            richTextBox1.Paste();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            richTextBox1.SelectedText = "";
        }

        private void SelectAll_Click(object sender, EventArgs e)
        {
            richTextBox1.Focus();
            richTextBox1.SelectAll();
        }

        // МӨР ТАСЛАХ
        private void WordWrap_Click(object sender, EventArgs e)
        {
            richTextBox1.WordWrap = wordWrapItem.Checked;
        }

        // ФОНТ
        private void Font_Click(object sender, EventArgs e)
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = richTextBox1.Font;
                if (dialog.ShowDialog() == DialogResult.OK)
                    richTextBox1.Font = dialog.Font;
            }
        }

        // ТӨЛВИЙН МӨР
        private void StatusBar_Click(object sender, EventArgs e)
        {
            statusStrip1.Visible = statusBarItem.Checked;
        }

        // ТУХАЙ
        private void About_Click(object sender, EventArgs e)
        {
            using (AboutDialog dialog = new AboutDialog())
            {
                dialog.ShowDialog(this);
            }
        }

        // ГАРАХ
        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!ConfirmSave())
            {
                e.Cancel = true;
                return;
            }
            base.OnFormClosing(e);
        }

        // ГАРЧИГ
        private void UpdateTitle()
        {
            string name = string.IsNullOrEmpty(currentFilePath)
                ? "Нэргүй"
                : Path.GetFileName(currentFilePath);

            Text = (isTextChanged ? "*" : "") + name + " - " + AppName;
        }

        // МӨР, БАГАНА
        private void UpdateStatus()
        {
            int position = richTextBox1.SelectionStart;
            int line = richTextBox1.GetLineFromCharIndex(position);
            int column = position - richTextBox1.GetFirstCharIndexFromLine(line) + 1;

            if (toolStripStatusLabel1.Text == "Хадгалагдлаа" && isTextChanged)
                toolStripStatusLabel1.Text = "Бэлэн";

            lineColumnLabel.Text = $"Мөр: {line + 1} | Багана: {column}";
        }
    }

    // ӨНГӨНИЙ ПАЛИТР (өнгө солихдоо зөвхөн эндээс засна)
    internal static class Theme
    {
        public static readonly Color Bg = Color.FromArgb(24, 26, 31);
        public static readonly Color Surface = Color.FromArgb(32, 35, 42);
        public static readonly Color Hover = Color.FromArgb(50, 55, 66);
        public static readonly Color Border = Color.FromArgb(58, 63, 75);
        public static readonly Color Text = Color.FromArgb(224, 227, 233);
        public static readonly Color Muted = Color.FromArgb(139, 146, 160);
        public static readonly Color Accent = Color.FromArgb(97, 175, 239);
    }

    // ЦЭС, ТӨЛВИЙН МӨРИЙН ӨНГӨ
    internal class ModernColors : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Theme.Hover;
        public override Color MenuItemSelectedGradientBegin => Theme.Hover;
        public override Color MenuItemSelectedGradientEnd => Theme.Hover;
        public override Color MenuItemPressedGradientBegin => Theme.Hover;
        public override Color MenuItemPressedGradientMiddle => Theme.Hover;
        public override Color MenuItemPressedGradientEnd => Theme.Hover;
        public override Color MenuItemBorder => Theme.Hover;
        public override Color MenuBorder => Theme.Border;
        public override Color ToolStripBorder => Theme.Border;
        public override Color ToolStripDropDownBackground => Theme.Surface;
        public override Color ImageMarginGradientBegin => Theme.Surface;
        public override Color ImageMarginGradientMiddle => Theme.Surface;
        public override Color ImageMarginGradientEnd => Theme.Surface;
        public override Color MenuStripGradientBegin => Theme.Surface;
        public override Color MenuStripGradientEnd => Theme.Surface;
        public override Color StatusStripGradientBegin => Theme.Surface;
        public override Color StatusStripGradientEnd => Theme.Surface;
        public override Color SeparatorDark => Theme.Border;
        public override Color SeparatorLight => Theme.Border;
        public override Color CheckBackground => Theme.Hover;
        public override Color CheckSelectedBackground => Theme.Hover;
        public override Color CheckPressedBackground => Theme.Hover;
    }

    // ГАРЧГИЙН МӨРИЙГ БАРААН БОЛГОХ
    internal static class NativeMethods
    {
        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(
            IntPtr hwnd, int attribute, ref int value, int size);

        public static void UseDarkTitleBar(IntPtr handle)
        {
            try
            {
                int dark = 1;
                DwmSetWindowAttribute(handle, 20, ref dark, sizeof(int));
            }
            catch { }
        }
    }

    // "ТУХАЙ" ЦОНХ
    public class AboutDialog : Form
    {
        public AboutDialog()
        {
            string[] lines =
            {
                "Оюутны код: M.SW24D012",
                "Нэр: М.Мөнгөнжигүүр",
                "Хийсэн он: 2026",
                // Энд өөр мэдээлэл нэмж болно
            };

            Text = "Тэмдэглэлийн дэвтэрийн тухай";
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            BackColor = Theme.Surface;
            ForeColor = Theme.Text;
            ClientSize = new Size(400, 130 + lines.Length * 26 + 70);

            Controls.Add(new Panel
            {
                Dock = DockStyle.Top,
                Height = 6,
                BackColor = Theme.Accent
            });

            Controls.Add(new Label
            {
                Text = "Тэмдэглэлийн дэвтэр",
                Font = new Font("Segoe UI Semibold", 16F),
                ForeColor = Theme.Text,
                AutoSize = true,
                Location = new Point(24, 26)
            });

            Controls.Add(new Label
            {
                Text = "Version 1.0",
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(26, 64)
            });

            Controls.Add(new Panel
            {
                BackColor = Theme.Border,
                Location = new Point(24, 98),
                Size = new Size(352, 1)
            });

            int y = 112;
            foreach (string text in lines)
            {
                Controls.Add(new Label
                {
                    Text = text,
                    ForeColor = Theme.Text,
                    AutoSize = true,
                    Location = new Point(26, y)
                });
                y += 26;
            }

            Controls.Add(new Label
            {
                Text = "All rights reserved.",
                ForeColor = Theme.Muted,
                AutoSize = true,
                Location = new Point(26, y + 6)
            });

            Button ok = new Button
            {
                Text = "OK",
                DialogResult = DialogResult.OK,
                FlatStyle = FlatStyle.Flat,
                BackColor = Theme.Accent,
                ForeColor = Theme.Bg,
                Size = new Size(88, 32),
                Location = new Point(ClientSize.Width - 88 - 24, ClientSize.Height - 32 - 16)
            };
            ok.FlatAppearance.BorderSize = 0;
            Controls.Add(ok);

            AcceptButton = ok;
            CancelButton = ok;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.UseDarkTitleBar(Handle);
        }
    }
}