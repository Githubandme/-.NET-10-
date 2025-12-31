using System;
 using System.Collections.Generic;
 using System.Drawing;
 using System.IO;
 using System.Threading.Tasks;
 using System.Windows.Forms;
 using ImageMagick;
 using System.Drawing.Drawing2D;
 using System.Windows.Forms.VisualStyles;

namespace HelloNet10
{
    public partial class MainForm : Form
    {
        private Label? titleLabel;
        private Button? selectFilesButton;
        private ListBox? filesListBox;
        private Label? formatLabel;
        private ComboBox? formatComboBox;
        private Label? qualityLabel;
        private TrackBar? qualityTrackBar;
        private Label? qualityValueLabel;
        private Button? convertButton;
        private ProgressBar? progressBar;
        private Label? statusLabel;
        private Button? clearButton;
        private Button? removeButton;

        private List<string> selectedFiles = new List<string>();

        public MainForm()
        {
            InitializeComponent();
            try
            {
                // 设置窗体图标
                this.Icon = new Icon("favicon.ico");
            }
            catch (Exception ex)
            {
                // 忽略图标加载错误，确保程序能正常运行
                Console.WriteLine($"加载图标失败: {ex.Message}");
            }
        }

        private void InitializeComponent()
        {
            this.titleLabel = new Label();
            this.selectFilesButton = new Button();
            this.filesListBox = new ListBox();
            this.formatLabel = new Label();
            this.formatComboBox = new ComboBox();
            this.qualityLabel = new Label();
            this.qualityTrackBar = new TrackBar();
            this.qualityValueLabel = new Label();
            this.convertButton = new Button();
            this.progressBar = new ProgressBar();
            this.statusLabel = new Label();
            this.clearButton = new Button();
            this.removeButton = new Button();

            this.SuspendLayout();

            // 设置窗体背景色
            this.BackColor = Color.FromArgb(245, 247, 250);
            // 设置窗体阴影效果
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "图片批量格式转换工具";

            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = Color.FromArgb(30, 30, 30);
            this.titleLabel.Location = new Point(20, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new Size(330, 32);
            this.titleLabel.Text = "图片批量格式转换工具 (.NET 10)";

            // 
            // selectFilesButton
            // 
            this.selectFilesButton.BackColor = Color.FromArgb(25, 118, 210);
            this.selectFilesButton.FlatAppearance.BorderSize = 0;
            this.selectFilesButton.FlatStyle = FlatStyle.Flat;
            this.selectFilesButton.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.selectFilesButton.ForeColor = Color.White;
            this.selectFilesButton.Location = new Point(20, 70);
            this.selectFilesButton.Name = "selectFilesButton";
            this.selectFilesButton.Size = new Size(130, 40);
            this.selectFilesButton.Text = "选择图片文件";
            this.selectFilesButton.UseVisualStyleBackColor = false;
            this.selectFilesButton.Click += SelectFilesButton_Click;
            this.selectFilesButton.MouseEnter += Button_MouseEnter;
            this.selectFilesButton.MouseLeave += Button_MouseLeave;
            // 设置圆角
            this.selectFilesButton.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, this.selectFilesButton.Width, this.selectFilesButton.Height, 4, 4));
            this.selectFilesButton.Cursor = Cursors.Hand;

            // 
            // filesListBox
            // 
            this.filesListBox.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.filesListBox.FormattingEnabled = true;
            this.filesListBox.HorizontalScrollbar = true;
            this.filesListBox.Location = new Point(20, 125);
            this.filesListBox.Name = "filesListBox";
            this.filesListBox.Size = new Size(550, 150);
            this.filesListBox.SelectionMode = SelectionMode.MultiExtended;
            this.filesListBox.BackColor = Color.White;
            this.filesListBox.BorderStyle = BorderStyle.FixedSingle;
            this.filesListBox.ForeColor = Color.FromArgb(50, 50, 50);
            this.filesListBox.DrawMode = DrawMode.OwnerDrawFixed;
            this.filesListBox.DrawItem += FilesListBox_DrawItem;

            // 
            // removeButton
            // 
            this.removeButton.BackColor = Color.FromArgb(220, 53, 69);
            this.removeButton.FlatAppearance.BorderSize = 0;
            this.removeButton.FlatStyle = FlatStyle.Flat;
            this.removeButton.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.removeButton.ForeColor = Color.White;
            this.removeButton.Location = new Point(580, 125);
            this.removeButton.Name = "removeButton";
            this.removeButton.Size = new Size(80, 35);
            this.removeButton.Text = "移除选中";
            this.removeButton.UseVisualStyleBackColor = false;
            this.removeButton.Click += RemoveButton_Click;
            this.removeButton.MouseEnter += Button_MouseEnter;
            this.removeButton.MouseLeave += Button_MouseLeave;
            // 设置圆角
            this.removeButton.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, this.removeButton.Width, this.removeButton.Height, 4, 4));
            this.removeButton.Cursor = Cursors.Hand;

            // 
            // clearButton
            // 
            this.clearButton.BackColor = Color.FromArgb(108, 117, 125);
            this.clearButton.FlatAppearance.BorderSize = 0;
            this.clearButton.FlatStyle = FlatStyle.Flat;
            this.clearButton.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.clearButton.ForeColor = Color.White;
            this.clearButton.Location = new Point(580, 170);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new Size(80, 35);
            this.clearButton.Text = "清空列表";
            this.clearButton.UseVisualStyleBackColor = false;
            this.clearButton.Click += ClearButton_Click;
            this.clearButton.MouseEnter += Button_MouseEnter;
            this.clearButton.MouseLeave += Button_MouseLeave;
            // 设置圆角
            this.clearButton.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, this.clearButton.Width, this.clearButton.Height, 4, 4));
            this.clearButton.Cursor = Cursors.Hand;

            // 
            // formatLabel
            // 
            this.formatLabel.AutoSize = true;
            this.formatLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.formatLabel.ForeColor = Color.FromArgb(60, 60, 60);
            this.formatLabel.Location = new Point(20, 290);
            this.formatLabel.Name = "formatLabel";
            this.formatLabel.Size = new Size(80, 19);
            this.formatLabel.Text = "目标格式:";

            // 
            // formatComboBox
            // 
            this.formatComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.formatComboBox.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.formatComboBox.FormattingEnabled = true;
            this.formatComboBox.Items.AddRange(new object[] {
                "PNG",
                "JPEG",
                "WebP",
                "AVIF"
            });
            this.formatComboBox.Location = new Point(110, 287);
            this.formatComboBox.Name = "formatComboBox";
            this.formatComboBox.Size = new Size(150, 25);
            this.formatComboBox.SelectedIndex = 0;
            this.formatComboBox.BackColor = Color.White;
            this.formatComboBox.FlatStyle = FlatStyle.Flat;
            this.formatComboBox.ForeColor = Color.FromArgb(50, 50, 50);
            this.formatComboBox.DrawMode = DrawMode.OwnerDrawFixed;
            this.formatComboBox.DrawItem += FormatComboBox_DrawItem;
            this.formatComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            this.formatComboBox.Cursor = Cursors.Hand;
            // 设置圆角
            this.formatComboBox.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, this.formatComboBox.Width, this.formatComboBox.Height, 4, 4));

            // 
            // qualityLabel
            // 
            this.qualityLabel.AutoSize = true;
            this.qualityLabel.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.qualityLabel.ForeColor = Color.FromArgb(60, 60, 60);
            this.qualityLabel.Location = new Point(20, 330);
            this.qualityLabel.Name = "qualityLabel";
            this.qualityLabel.Size = new Size(80, 19);
            this.qualityLabel.Text = "图片质量:";

            // 
            // qualityTrackBar
            // 
            this.qualityTrackBar.Location = new Point(110, 330);
            this.qualityTrackBar.Maximum = 100;
            this.qualityTrackBar.Minimum = 1;
            this.qualityTrackBar.Name = "qualityTrackBar";
            this.qualityTrackBar.Size = new Size(220, 45);
            this.qualityTrackBar.TabIndex = 7;
            this.qualityTrackBar.Value = 85;
            this.qualityTrackBar.ValueChanged += QualityTrackBar_ValueChanged;
            this.qualityTrackBar.Cursor = Cursors.Hand;

            // 
            // qualityValueLabel
            // 
            this.qualityValueLabel.AutoSize = true;
            this.qualityValueLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.qualityValueLabel.ForeColor = Color.FromArgb(25, 118, 210);
            this.qualityValueLabel.Location = new Point(340, 330);
            this.qualityValueLabel.Name = "qualityValueLabel";
            this.qualityValueLabel.Size = new Size(44, 19);
            this.qualityValueLabel.Text = "85%";

            // 
            // convertButton
            // 
            this.convertButton.BackColor = Color.FromArgb(25, 135, 84);
            this.convertButton.FlatAppearance.BorderSize = 0;
            this.convertButton.FlatStyle = FlatStyle.Flat;
            this.convertButton.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, ((byte)(0)));
            this.convertButton.ForeColor = Color.White;
            this.convertButton.Location = new Point(20, 380);
            this.convertButton.Name = "convertButton";
            this.convertButton.Size = new Size(160, 50);
            this.convertButton.Text = "开始转换";
            this.convertButton.UseVisualStyleBackColor = false;
            this.convertButton.Click += ConvertButton_Click;
            this.convertButton.MouseEnter += Button_MouseEnter;
            this.convertButton.MouseLeave += Button_MouseLeave;
            // 设置圆角
            this.convertButton.Region = System.Drawing.Region.FromHrgn(CreateRoundRectRgn(0, 0, this.convertButton.Width, this.convertButton.Height, 4, 4));
            this.convertButton.Cursor = Cursors.Hand;

            // 
            // progressBar
            // 
            this.progressBar.Location = new Point(20, 445);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new Size(550, 25);
            this.progressBar.Style = ProgressBarStyle.Continuous;
            // 设置进度条样式
            this.progressBar.ForeColor = Color.FromArgb(25, 135, 84);
            this.progressBar.BackColor = Color.FromArgb(220, 220, 220);

            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.statusLabel.ForeColor = Color.FromArgb(80, 80, 80);
            this.statusLabel.Location = new Point(20, 480);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new Size(200, 15);
            this.statusLabel.Text = "就绪";

            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(700, 520);
            this.Controls.Add(this.titleLabel);
            this.Controls.Add(this.selectFilesButton);
            this.Controls.Add(this.filesListBox);
            this.Controls.Add(this.formatLabel);
            this.Controls.Add(this.formatComboBox);
            this.Controls.Add(this.qualityLabel);
            this.Controls.Add(this.qualityTrackBar);
            this.Controls.Add(this.qualityValueLabel);
            this.Controls.Add(this.convertButton);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.clearButton);
            this.Controls.Add(this.removeButton);
            this.Name = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        // 导入Win32 API创建圆角矩形区域
        [System.Runtime.InteropServices.DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,     // 左上角X坐标
            int nTopRect,      // 左上角Y坐标
            int nRightRect,    // 右下角X坐标
            int nBottomRect,   // 右下角Y坐标
            int nWidthEllipse, // 圆角宽度
            int nHeightEllipse // 圆角高度
        );

        // 按钮悬停效果
        private void Button_MouseEnter(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                button.BackColor = DarkenColor(button.BackColor, 0.1f);
                button.Font = new Font(button.Font, FontStyle.Bold);
                button.Size = new Size(button.Width + 4, button.Height + 2);
            }
        }

        // 按钮离开效果
        private void Button_MouseLeave(object? sender, EventArgs e)
        {
            if (sender is Button button)
            {
                button.BackColor = LightenColor(button.BackColor, 0.1f);
                button.Font = new Font(button.Font, FontStyle.Regular);
                button.Size = new Size(button.Width - 4, button.Height - 2);
            }
        }

        // 颜色加深函数
        private Color DarkenColor(Color color, float factor)
        {
            int r = (int)(color.R * (1 - factor));
            int g = (int)(color.G * (1 - factor));
            int b = (int)(color.B * (1 - factor));
            return Color.FromArgb(Math.Max(0, r), Math.Max(0, g), Math.Max(0, b));
        }

        // 颜色减淡函数
        private Color LightenColor(Color color, float factor)
        {
            int r = (int)(color.R + (255 - color.R) * factor);
            int g = (int)(color.G + (255 - color.G) * factor);
            int b = (int)(color.B + (255 - color.B) * factor);
            return Color.FromArgb(Math.Min(255, r), Math.Min(255, g), Math.Min(255, b));
        }

        // 自定义列表框绘制
        private void FilesListBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is ListBox listBox && e.Index >= 0)
            {
                // 设置绘制区域
                e.DrawBackground();

                // 绘制选中项背景
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        e.Bounds, Color.FromArgb(25, 118, 210), Color.FromArgb(100, 25, 118, 210), LinearGradientMode.Horizontal))
                    {
                        e.Graphics.FillRectangle(brush, e.Bounds);
                    }
                }

                // 绘制文本
                string text = listBox.Items[e.Index].ToString() ?? "";
                using (Brush brush = new SolidBrush((e.State & DrawItemState.Selected) == DrawItemState.Selected ? Color.White : Color.FromArgb(50, 50, 50)))
                {
                    e.Graphics.DrawString(text, listBox.Font, brush, e.Bounds, StringFormat.GenericDefault);
                }

                // 绘制焦点矩形
                e.DrawFocusRectangle();
            }
        }

        // 自定义下拉框绘制
        private void FormatComboBox_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (sender is ComboBox comboBox && e.Index >= 0)
            {
                // 设置绘制区域
                e.DrawBackground();

                // 绘制选中项背景
                if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        e.Bounds, Color.FromArgb(25, 118, 210), Color.FromArgb(100, 25, 118, 210), LinearGradientMode.Horizontal))
                    {
                        e.Graphics.FillRectangle(brush, e.Bounds);
                    }
                }

                // 绘制文本
                var item = comboBox.Items[e.Index];
                string text = item?.ToString() ?? "";
                using (Brush brush = new SolidBrush((e.State & DrawItemState.Selected) == DrawItemState.Selected ? Color.White : Color.FromArgb(50, 50, 50)))
                {
                    e.Graphics.DrawString(text, comboBox.Font, brush, e.Bounds, StringFormat.GenericDefault);
                }

                // 绘制焦点矩形
                e.DrawFocusRectangle();
            }
        }

        private void SelectFilesButton_Click(object? sender, EventArgs e)
        {
            using OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "图片文件|*.png;*.jpg;*.jpeg;*.webp;*.avif;*.bmp;*.gif|所有文件|*.*",
                Multiselect = true,
                Title = "选择要转换的图片文件"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in openFileDialog.FileNames)
                {
                    if (!selectedFiles.Contains(file))
                    {
                        selectedFiles.Add(file);
                        filesListBox!.Items.Add(Path.GetFileName(file));
                    }
                }
                UpdateStatusLabel($"已选择 {selectedFiles.Count} 个文件");
            }
        }

        private void RemoveButton_Click(object? sender, EventArgs e)
        {
            ListBox.SelectedObjectCollection selectedItems = filesListBox!.SelectedItems;
            List<int> indicesToRemove = new List<int>();

            foreach (var item in selectedItems)
            {
                int index = filesListBox.Items.IndexOf(item);
                if (index >= 0 && !indicesToRemove.Contains(index))
                {
                    indicesToRemove.Add(index);
                }
            }

            indicesToRemove.Sort();
            indicesToRemove.Reverse();

            foreach (int index in indicesToRemove)
            {
                selectedFiles.RemoveAt(index);
                filesListBox.Items.RemoveAt(index);
            }

            UpdateStatusLabel($"已选择 {selectedFiles.Count} 个文件");
        }

        private void ClearButton_Click(object? sender, EventArgs e)
        {
            selectedFiles.Clear();
            filesListBox!.Items.Clear();
            UpdateStatusLabel("已清空文件列表");
        }

        private void QualityTrackBar_ValueChanged(object? sender, EventArgs e)
        {
            qualityValueLabel!.Text = $"{qualityTrackBar!.Value}%";
        }

        private void UpdateStatusLabel(string message)
        {
            statusLabel!.Text = message;
            statusLabel.Refresh();
        }

        private async void ConvertButton_Click(object? sender, EventArgs e)
        {
            if (selectedFiles.Count == 0)
            {
                MessageBox.Show("请先选择要转换的图片文件！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string targetFormat = formatComboBox!.SelectedItem?.ToString() ?? "PNG";
            int quality = qualityTrackBar!.Value;

            convertButton!.Enabled = false;
            selectFilesButton!.Enabled = false;
            progressBar!.Value = 0;
            progressBar.Maximum = selectedFiles.Count;

            try
            {
                int successCount = 0;
                int failCount = 0;

                for (int i = 0; i < selectedFiles.Count; i++)
                {
                    string sourceFile = selectedFiles[i];
                    UpdateStatusLabel($"正在转换: {Path.GetFileName(sourceFile)} ({i + 1}/{selectedFiles.Count})");

                    try
                    {
                        await ConvertImageAsync(sourceFile, targetFormat, quality);
                        successCount++;
                    }
                    catch (Exception ex)
                    {
                        failCount++;
                        MessageBox.Show($"转换失败: {Path.GetFileName(sourceFile)}\n错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    progressBar.Value = i + 1;
                    await Task.Delay(50);
                }

                UpdateStatusLabel($"转换完成！成功: {successCount}, 失败: {failCount}");
                MessageBox.Show($"转换完成！\n成功: {successCount}\n失败: {failCount}", "完成", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatusLabel("转换过程中发生错误");
            }
            finally
            {
                convertButton.Enabled = true;
                selectFilesButton.Enabled = true;
            }
        }

        private async Task ConvertImageAsync(string sourceFile, string targetFormat, int quality)
        {
            await Task.Run(() =>
            {
                using var image = new MagickImage(sourceFile);
                
                MagickFormat format = targetFormat.ToLower() switch
                {
                    "png" => MagickFormat.Png,
                    "jpeg" => MagickFormat.Jpeg,
                    "webp" => MagickFormat.WebP,
                    "avif" => MagickFormat.Avif,
                    _ => MagickFormat.Png
                };

                string directory = Path.GetDirectoryName(sourceFile) ?? ".";
                string fileNameWithoutExt = Path.GetFileNameWithoutExtension(sourceFile);
                string outputFile = Path.Combine(directory, $"{fileNameWithoutExt}_converted.{targetFormat.ToLower()}");

                image.Format = format;
                image.Quality = (uint)quality;
                image.Write(outputFile);
            });
        }
    }

    static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                // 显示详细错误信息
                MessageBox.Show(
                    $"程序启动失败:\n{ex.Message}\n\n堆栈跟踪:\n{ex.StackTrace}",
                    "错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
