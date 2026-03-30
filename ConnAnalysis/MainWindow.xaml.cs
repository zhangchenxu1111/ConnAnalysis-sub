// using Microsoft.Win32;
// using System.Collections.ObjectModel;
// using System.IO;
// using System.Text;
// using System.Windows;
// using System.Windows.Controls;
// using System.Windows.Input;

// namespace ConnAnalysis
// {
//     /// <summary>
//     /// Interaction logic for MainWindow.xaml
//     /// </summary>
//     public partial class MainWindow : Window
//     {
//         private const string WindowBaseTitle = "接线统计";
//         private const string FileSuffix = "_接线信息.txt";
//         private const string DeviceWiringSectionHeader = "设备接线表";
//         private const string TerminalWiringSectionHeader = "端子接线表";
//         private const int MaxTitleFileNameLength = 32;

//         private readonly ObservableCollection<WireSpecCountRow> _wireSpecCountRows = [];
//         private List<string> _deviceWiringLines = []; // 设备接线表行
//         private List<string> _terminalWiringLines = []; // 端子接线表行（新增）
//         private AppSettings _appSettings;
//         private string? _openedFilePath;

//         public MainWindow()
//         {
//             Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
//             InitializeComponent();
//             _appSettings = SettingsService.Load();
//             WiringTable.ItemsSource = _wireSpecCountRows;
//             UpdateWindowTitle();
//             UpdateFileArea();
//         }

//         private void SettingsButton_Click(object sender, RoutedEventArgs e)
//         {
//             var dialog = new SettingsWindow(_appSettings.Clone())
//             {
//                 Owner = this
//             };

//             if (dialog.ShowDialog() != true)
//             {
//                 return;
//             }

//             _appSettings = dialog.Settings;
//             SettingsService.Save(_appSettings);

//             if (_deviceWiringLines.Count > 0 || _terminalWiringLines.Count > 0)
//             {
//                 RefreshWireSpecSummary();
//                 UpdateFileArea();
//             }
//         }

//         private void OpenFileButton_Click(object sender, RoutedEventArgs e)
//         {
//             var dialog = new OpenFileDialog
//             {
//                 Title = "选择接线信息文件",
//                 Filter = $"接线信息文件 (*{FileSuffix})|*{FileSuffix}|文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
//                 CheckFileExists = true,
//                 Multiselect = false
//             };

//             if (dialog.ShowDialog() != true)
//             {
//                 return;
//             }

//             OpenConnectionFile(dialog.FileName);
//         }

//         private void DropZone_DragOver(object sender, DragEventArgs e)
//         {
//             e.Effects = GetDroppedConnectionFilePath(e.Data) is null ? DragDropEffects.None : DragDropEffects.Copy;
//             e.Handled = true;
//         }

//         private void DropZone_Drop(object sender, DragEventArgs e)
//         {
//             var filePath = GetDroppedConnectionFilePath(e.Data);

//             if (filePath is null)
//             {
//                 MessageBox.Show($"请拖拽以“{FileSuffix}”结尾的文件。", "文件格式不正确", MessageBoxButton.OK, MessageBoxImage.Warning);
//                 return;
//             }

//             OpenConnectionFile(filePath);
//         }

//         private void OpenConnectionFile(string filePath)
//         {
//             var fileName = Path.GetFileName(filePath);
//             if (!fileName.EndsWith(FileSuffix, System.StringComparison.OrdinalIgnoreCase))
//             {
//                 MessageBox.Show($"请选择以“{FileSuffix}”结尾的文件。", "文件格式不正确", MessageBoxButton.OK, MessageBoxImage.Warning);
//                 return;
//             }


//             if (!TryReadDeviceWiringLines(filePath, out var lines))
//             {
//                 MessageBox.Show($"文件中未找到“{DeviceWiringSectionHeader}”区域或格式不正确。", "读取失败", MessageBoxButton.OK, MessageBoxImage.Warning);
//                 return;
//             }


//             _deviceWiringLines = lines;

//             RefreshWireSpecSummary();

//             _openedFilePath = filePath;
//             UpdateWindowTitle();
//             UpdateFileArea();
//         }

//         private void UpdateWindowTitle()
//         {
//             if (string.IsNullOrWhiteSpace(_openedFilePath))
//             {
//                 Title = WindowBaseTitle;
//                 return;
//             }

//             var fileName = Path.GetFileName(_openedFilePath);
//             if (fileName.Length > MaxTitleFileNameLength)
//             {
//                 fileName = fileName[..MaxTitleFileNameLength] + "...";
//             }

//             Title = $"{WindowBaseTitle} - {fileName}";
//         }

//         private static string? GetDroppedConnectionFilePath(IDataObject dataObject)
//         {
//             if (!dataObject.GetDataPresent(DataFormats.FileDrop))
//             {
//                 return null;
//             }

//             var droppedFiles = dataObject.GetData(DataFormats.FileDrop) as string[];
//             if (droppedFiles is null)
//             {
//                 return null;
//             }

//             foreach (var file in droppedFiles)
//             {
//                 if (Path.GetFileName(file).EndsWith(FileSuffix, System.StringComparison.OrdinalIgnoreCase))
//                 {
//                     return file;
//                 }
//             }

//             return null;
//         }

//         private void UpdateFileArea()
//         {
//             var hasData = _wireSpecCountRows.Count > 0;
//             DropZoneText.Visibility = hasData ? Visibility.Collapsed : Visibility.Visible;
//             WiringTable.Visibility = hasData ? Visibility.Visible : Visibility.Collapsed;
//             TotalCountText.Visibility = hasData ? Visibility.Visible : Visibility.Collapsed;
//         }

//         private void RefreshWireSpecSummary()
//         {
//             var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

//             foreach (var line in _deviceWiringLines)
//             {
//                 var wireSpec = ResolveWireSpec(line);
//                 if (!counts.TryAdd(wireSpec, 1))
//                 {
//                     counts[wireSpec]++;
//                 }
//             }

//             _wireSpecCountRows.Clear();
//             foreach (var item in counts.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
//             {
//                 _wireSpecCountRows.Add(new WireSpecCountRow
//                 {
//                     WireSpec = item.Key,
//                     Count = item.Value
//                 });
//             }

//             TotalCountText.Text = $"总数量：{counts.Values.Sum()}";
//         }

//         private string ResolveWireSpec(string deviceWiringLine)
//         {
//             foreach (var rule in _appSettings.MatchRules)
//             {
//                 if (string.IsNullOrWhiteSpace(rule.Keyword) || string.IsNullOrWhiteSpace(rule.WireSpec))
//                 {
//                     continue;
//                 }

//                 if (deviceWiringLine.Contains(rule.Keyword, StringComparison.OrdinalIgnoreCase))
//                 {
//                     return rule.WireSpec;
//                 }
//             }

//             return string.IsNullOrWhiteSpace(_appSettings.DefaultWireSpec) ? "未设置" : _appSettings.DefaultWireSpec;
//         }

//         private static bool TryReadDeviceWiringLines(string filePath, out List<string> rows)
//         {
//             rows = [];

//             if (!File.Exists(filePath))
//             {
//                 return false;
//             }

//             if (!TryReadAllLines(filePath, out var lines))
//             {
//                 return false;
//             }

//             var sectionStartIndex = -1;
//             for (var i = 0; i < lines.Length; i++)
//             {
//                 var trimmed = lines[i].Trim();
//                 if (sectionStartIndex < 0 && string.Equals(trimmed, DeviceWiringSectionHeader, System.StringComparison.Ordinal))
//                 {
//                     sectionStartIndex = i;
//                     break;
//                 }
//             }

//             if (sectionStartIndex < 0)
//             {
//                 return false;
//             }

//             for (var i = sectionStartIndex + 2; i < lines.Length; i++)
//             {
//                 var line = lines[i].Trim();
//                 if (string.IsNullOrWhiteSpace(line))
//                 {
//                     continue;
//                 }

//                 if (IsChineseChar(line[0]))
//                 {
//                     break;
//                 }

//                 var parts = line.Split('\t');
//                 if (parts.Length < 2)
//                 {
//                     continue;
//                 }

//                 var source = parts[0].Trim();
//                 var target = parts[1].Trim();
//                 if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(target))
//                 {
//                     continue;
//                 }

//                 rows.Add(line);
//             }

//             return rows.Count > 0;
//         }

//         private static bool IsChineseChar(char value)
//         {
//             return value >= '\u4E00' && value <= '\u9FFF';
//         }

//         private static bool TryReadAllLines(string filePath, out string[] lines)
//         {
//             var encodings = new[]
//             {
//                 new UTF8Encoding(false, true),
//                 new UnicodeEncoding(false, true, true),
//                 new UnicodeEncoding(true, true, true),
//                 Encoding.GetEncoding("GB18030"),
//                 Encoding.GetEncoding(936),
//                 Encoding.Default
//             };

//             foreach (var encoding in encodings)
//             {
//                 try
//                 {
//                     lines = File.ReadAllLines(filePath, encoding);
//                     return true;
//                 }
//                 catch (DecoderFallbackException)
//                 {
//                 }
//                 catch (ArgumentException)
//                 {
//                 }
//             }

//             lines = [];
//             return false;
//         }

//         private sealed class WireSpecCountRow
//         {
//             public string WireSpec { get; init; } = string.Empty;
//             public int Count { get; init; }
//         }
//     }
// }

using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;

namespace ConnAnalysis
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string WindowBaseTitle = "接线统计";
        private const string FileSuffix = "_接线信息.txt";
        private const string DeviceWiringSectionHeader = "设备接线表";
        private const string TerminalWiringSectionHeader = "端子接线表"; // 端子接线表标题
        private const int MaxTitleFileNameLength = 32;

        private readonly ObservableCollection<WireSpecCountRow> _wireSpecCountRows = [];
        private List<string> _deviceWiringLines = [];  // 设备接线表行
        private List<string> _terminalWiringLines = []; // 端子接线表行（新增）
        private AppSettings _appSettings;
        private string? _openedFilePath;

        public MainWindow()
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            InitializeComponent();
            _appSettings = SettingsService.Load();
            WiringTable.ItemsSource = _wireSpecCountRows;
            UpdateWindowTitle();
            UpdateFileArea();
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SettingsWindow(_appSettings.Clone())
            {
                Owner = this
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            _appSettings = dialog.Settings;
            SettingsService.Save(_appSettings);

            if (_deviceWiringLines.Count > 0 || _terminalWiringLines.Count > 0)
            {
                RefreshWireSpecSummary();
                UpdateFileArea();
            }
        }

        private void OpenFileButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "选择接线信息文件",
                Filter = $"接线信息文件 (*{FileSuffix})|*{FileSuffix}|文本文件 (*.txt)|*.txt|所有文件 (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            OpenConnectionFile(dialog.FileName);
        }

        private void DropZone_DragOver(object sender, DragEventArgs e)
        {
            e.Effects = GetDroppedConnectionFilePath(e.Data) is null ? DragDropEffects.None : DragDropEffects.Copy;
            e.Handled = true;
        }

        private void DropZone_Drop(object sender, DragEventArgs e)
        {
            var filePath = GetDroppedConnectionFilePath(e.Data);

            if (filePath is null)
            {
                MessageBox.Show($"请拖拽以“{FileSuffix}”结尾的文件。", "文件格式不正确", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OpenConnectionFile(filePath);
        }

        private void OpenConnectionFile(string filePath)
        {
            var fileName = Path.GetFileName(filePath);
            if (!fileName.EndsWith(FileSuffix, System.StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show($"请选择以“{FileSuffix}”结尾的文件。", "文件格式不正确", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 读取文件所有行（兼容多种编码）
            if (!TryReadAllLines(filePath, out var allLines))
            {
                MessageBox.Show("文件编码不支持或读取失败！", "读取失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 同时读取【设备接线表】和【端子接线表】（核心修改）
            _deviceWiringLines = ReadSectionLines(allLines, DeviceWiringSectionHeader);
            _terminalWiringLines = ReadSectionLines(allLines, TerminalWiringSectionHeader);

            // 校验是否有有效数据
            if (_deviceWiringLines.Count == 0 && _terminalWiringLines.Count == 0)
            {
                MessageBox.Show($"未找到【{DeviceWiringSectionHeader}】或【{TerminalWiringSectionHeader}】有效接线数据！", "读取失败", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 刷新统计
            RefreshWireSpecSummary();
            _openedFilePath = filePath;
            UpdateWindowTitle();
            UpdateFileArea();
        }

        private void UpdateWindowTitle()
        {
            if (string.IsNullOrWhiteSpace(_openedFilePath))
            {
                Title = WindowBaseTitle;
                return;
            }

            var fileName = Path.GetFileName(_openedFilePath);
            if (fileName.Length > MaxTitleFileNameLength)
            {
                fileName = fileName[..MaxTitleFileNameLength] + "...";
            }

            Title = $"{WindowBaseTitle} - {fileName}";
        }

        private static string? GetDroppedConnectionFilePath(IDataObject dataObject)
        {
            if (!dataObject.GetDataPresent(DataFormats.FileDrop))
            {
                return null;
            }

            var droppedFiles = dataObject.GetData(DataFormats.FileDrop) as string[];
            if (droppedFiles is null)
            {
                return null;
            }

            foreach (var file in droppedFiles)
            {
                if (Path.GetFileName(file).EndsWith(FileSuffix, System.StringComparison.OrdinalIgnoreCase))
                {
                    return file;
                }
            }

            return null;
        }

        private void UpdateFileArea()
        {
            bool hasData = _wireSpecCountRows.Count > 0;
            DropZoneText.Visibility = hasData ? Visibility.Collapsed : Visibility.Visible;
            WiringTable.Visibility = hasData ? Visibility.Visible : Visibility.Collapsed;
            TotalCountText.Visibility = hasData ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// 刷新接线规格统计（合并设备+端子表）
        /// </summary>
        private void RefreshWireSpecSummary()
        {
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            // 合并两个表的所有接线行
            var allWiringLines = _deviceWiringLines.Concat(_terminalWiringLines).ToList();

            foreach (var line in allWiringLines)
            {
                var wireSpec = ResolveWireSpec(line);
                if (!counts.TryAdd(wireSpec, 1))
                {
                    counts[wireSpec]++;
                }
            }

            // 清空并绑定列表
            _wireSpecCountRows.Clear();
            foreach (var item in counts.OrderByDescending(x => x.Value).ThenBy(x => x.Key, StringComparer.OrdinalIgnoreCase))
            {
                _wireSpecCountRows.Add(new WireSpecCountRow
                {
                    WireSpec = item.Key,
                    Count = item.Value
                });
            }
            
            // 显示明细：设备数、端子数、总数
            int deviceCount = _deviceWiringLines.Count;
            int terminalCount = _terminalWiringLines.Count;
            int totalCount = deviceCount + terminalCount;
            TotalCountText.Text = $"总数量：{totalCount} 条";
        }

        /// <summary>
        /// 解析接线规格（原有逻辑不变）
        /// </summary>
        private string ResolveWireSpec(string deviceWiringLine)
        {
            foreach (var rule in _appSettings.MatchRules)
            {
                if (string.IsNullOrWhiteSpace(rule.Keyword) || string.IsNullOrWhiteSpace(rule.WireSpec))
                {
                    continue;
                }

                if (deviceWiringLine.Contains(rule.Keyword, StringComparison.OrdinalIgnoreCase))
                {
                    return rule.WireSpec;
                }
            }

            return string.IsNullOrWhiteSpace(_appSettings.DefaultWireSpec) ? "未设置" : _appSettings.DefaultWireSpec;
        }

        /// <summary>
        /// 通用：读取指定标题的区段数据（核心重构方法，支持设备/端子表）
        /// </summary>
        private List<string> ReadSectionLines(string[] allLines, string sectionHeader)
        {
            List<string> rows = [];
            int sectionStartIndex = -1;

            // 1. 找到区段起始行
            for (int i = 0; i < allLines.Length; i++)
            {
                string trimmedLine = allLines[i].Trim();
                if (string.Equals(trimmedLine, sectionHeader, System.StringComparison.Ordinal))
                {
                    sectionStartIndex = i;
                    break;
                }
            }

            // 未找到该区段，返回空
            if (sectionStartIndex < 0)
                return rows;

            // 2. 读取区段内容（跳过表头行，遇到新中文区段停止）
            for (int i = sectionStartIndex + 2; i < allLines.Length; i++)
            {
                string line = allLines[i].Trim();
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                // 遇到新的中文区段（如端子/设备表切换），停止读取
                if (IsChineseChar(line[0]))
                    break;

                // 校验制表符分割格式
                string[] parts = line.Split('\t');
                if (parts.Length < 2)
                    continue;

                string source = parts[0].Trim();
                string target = parts[1].Trim();
                if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(target))
                    continue;

                rows.Add(line);
            }

            return rows;
        }

        /// <summary>
        /// 判断是否为中文字符
        /// </summary>
        private static bool IsChineseChar(char value)
        {
            return value >= '\u4E00' && value <= '\u9FFF';
        }

        /// <summary>
        /// 兼容多编码读取文件
        /// </summary>
        private static bool TryReadAllLines(string filePath, out string[] lines)
        {
            var encodings = new[]
            {
                new UTF8Encoding(false, true),
                new UnicodeEncoding(false, true, true),
                new UnicodeEncoding(true, true, true),
                Encoding.GetEncoding("GB18030"),
                Encoding.GetEncoding(936),
                Encoding.Default
            };

            foreach (var encoding in encodings)
            {
                try
                {
                    lines = File.ReadAllLines(filePath, encoding);
                    return true;
                }
                catch (DecoderFallbackException) { }
                catch (ArgumentException) { }
            }

            lines = [];
            return false;
        }

        /// <summary>
        /// 统计行实体（不变）
        /// </summary>
        private sealed class WireSpecCountRow
        {
            public string WireSpec { get; init; } = string.Empty;
            public int Count { get; init; }
        }
    }
}