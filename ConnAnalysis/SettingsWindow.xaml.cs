using System.Windows;

namespace ConnAnalysis;

public partial class SettingsWindow : Window
{
    public AppSettings Settings { get; }

    public SettingsWindow(AppSettings settings)
    {
        InitializeComponent();
        Settings = settings;
        DataContext = Settings;
    }

    private void AddRuleButton_Click(object sender, RoutedEventArgs e)
    {
        var rule = new MatchRule();
        Settings.MatchRules.Add(rule);
        RulesDataGrid.SelectedItem = rule;
        RulesDataGrid.ScrollIntoView(rule);
    }

    private void DeleteRuleButton_Click(object sender, RoutedEventArgs e)
    {
        if (RulesDataGrid.SelectedItem is not MatchRule selected)
        {
            return;
        }

        Settings.MatchRules.Remove(selected);
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        RulesDataGrid.CommitEdit();
        RulesDataGrid.CommitEdit();

        if (string.IsNullOrWhiteSpace(Settings.DefaultWireSpec))
        {
            MessageBox.Show(
                "默认规格不能为空，请先填写后再保存。",
                "默认规格未填写",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        var invalidRules = Settings.MatchRules.Where(rule =>
            string.IsNullOrWhiteSpace(rule.Keyword) ||
            string.IsNullOrWhiteSpace(rule.WireSpec)).ToList();

        var invalidCount = invalidRules.Count;

        if (invalidCount > 0)
        {
            var result = MessageBox.Show(
                $"有 {invalidCount} 条匹配规则的关键词或导线规格为空。\n是否忽略并继续保存？\n选择“否”可继续编辑。",
                "规则未填写完整",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
            {
                return;
            }

            foreach (var rule in invalidRules)
            {
                Settings.MatchRules.Remove(rule);
            }
        }

        DialogResult = true;
        Close();
    }

    private void ResetButton_Click(object sender, RoutedEventArgs e)
    {
        var persisted = SettingsService.Load();
        Settings.DefaultWireSpec = persisted.DefaultWireSpec;
        Settings.MatchRules.Clear();
        foreach (var rule in persisted.MatchRules)
        {
            Settings.MatchRules.Add(rule);
        }
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
private void MoveUpRuleButton_Click(object sender, RoutedEventArgs e)
{
    // 校验：必须选中一条规则
    if (RulesDataGrid.SelectedItem is not MatchRule selectedRule)
        return;

    // 获取当前规则在集合中的索引
    int currentIndex = Settings.MatchRules.IndexOf(selectedRule);
    
    // 边界判断：第一行无法上移
    if (currentIndex > 0)
    {
        // 移除当前项，插入到上一个位置
        Settings.MatchRules.RemoveAt(currentIndex);
        Settings.MatchRules.Insert(currentIndex - 1, selectedRule);
        
        // 保持选中状态，方便连续调整
        RulesDataGrid.SelectedItem = selectedRule;
        RulesDataGrid.ScrollIntoView(selectedRule);
    }
}

private void MoveDownRuleButton_Click(object sender, RoutedEventArgs e)
{
    // 校验：必须选中一条规则
    if (RulesDataGrid.SelectedItem is not MatchRule selectedRule)
        return;

    // 获取当前规则在集合中的索引
    int currentIndex = Settings.MatchRules.IndexOf(selectedRule);
    
    // 边界判断：最后一行无法下移
    if (currentIndex < Settings.MatchRules.Count - 1)
    {
        // 移除当前项，插入到下一个位置
        Settings.MatchRules.RemoveAt(currentIndex);
        Settings.MatchRules.Insert(currentIndex + 1, selectedRule);
        
        // 保持选中状态，方便连续调整
        RulesDataGrid.SelectedItem = selectedRule;
        RulesDataGrid.ScrollIntoView(selectedRule);
    }
}
}