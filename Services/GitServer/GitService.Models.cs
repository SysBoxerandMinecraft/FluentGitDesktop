using System;

namespace FluentGit.Services;

public class GitStatusEntry
{
    public string? Path { get; set; }
    public char X { get; set; }   // 暂存区状态
    public char Y { get; set; }   // 工作区状态
    
    // 供 UI 直接绑定的状态文本
    public string StatusText 
    {
        get
        {
            // 【修复】使用 Localizer 获取本地化文本
            if (X == '?' || Y == '?') return App.Localizer.GetLocalizedString("GitStatusUntracked");
            if (X == 'A') return App.Localizer.GetLocalizedString("GitStatusStaged");
            if (Y == 'M' || X == 'M') return App.Localizer.GetLocalizedString("GitStatusModified");
            if (Y == 'D' || X == 'D') return App.Localizer.GetLocalizedString("GitStatusDeleted");
            return App.Localizer.GetLocalizedString("GitStatusChanged");
        }
    }
}

public static partial class GitService
{
    // 里面空了，或者你有别的模型就放这里
}