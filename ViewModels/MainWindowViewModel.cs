using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using DigitalBalance.Models;
using DigitalBalance.Services;

namespace DigitalBalance.ViewModels;

public sealed class MainWindowViewModel(
    UserProfileService userProfileService,
    UsageTrackerService usageTrackerService,
    ProgressAnalyzerService progressAnalyzerService,
    AccessControlService accessControlService) : ViewModelBase
{
    private UserProfile? _profile;
    private string _profileName = string.Empty;
    private int _dependencyLevel;
    private int _dailyLimitMinutes;
    private int _targetLimitMinutes;
    private string _allowedWindow = string.Empty;
    private string _restDays = string.Empty;
    private string _preferredActivities = string.Empty;
    private int _todayUsageMinutes;
    private int _weeklyAverageMinutes;
    private int _cleanDays;
    private int _coinsBalance;
    private double _progressPercent;
    private string _currentSuggestion = string.Empty;
    private string _statusMessage = "Готово к работе";
    private string _limitTitle = string.Empty;
    private string _limitMessage = string.Empty;
    private string _limitSuggestion = string.Empty;
    private bool _isLimitReached;

    public ObservableCollection<string> DailyPlan { get; } = [];
    public ObservableCollection<ActivitySessionItemViewModel> RecentSessions { get; } = [];

    public ICommand SaveProfileCommand => new RelayCommand(() => RunSafeAsync(SaveProfileAsync));
    public ICommand AddFifteenMinutesCommand => new RelayCommand(() => RunSafeAsync(() => LogUsageAsync(15, "Instagram")));
    public ICommand AddThirtyMinutesCommand => new RelayCommand(() => RunSafeAsync(() => LogUsageAsync(30, "TikTok")));
    public ICommand SimulateLimitCommand => new RelayCommand(() => RunSafeAsync(() => LogUsageAsync(Math.Max(10, DailyLimitMinutes - TodayUsageMinutes), "YouTube Shorts")));
    public ICommand AcceptSuggestionCommand => new RelayCommand(() => RunSafeAsync(AcceptSuggestionAsync));
    public ICommand RedeemSkipCommand => new RelayCommand(() => RunSafeAsync(RedeemSkipAsync));
    public ICommand ResetTodayCommand => new RelayCommand(() => RunSafeAsync(ResetTodayAsync));
    public ICommand RefreshCommand => new RelayCommand(() => RunSafeAsync(RefreshAsync));

    public string ProfileName
    {
        get => _profileName;
        set => SetProperty(ref _profileName, value);
    }

    public int DependencyLevel
    {
        get => _dependencyLevel;
        set => SetProperty(ref _dependencyLevel, value);
    }

    public int DailyLimitMinutes
    {
        get => _dailyLimitMinutes;
        set
        {
            if (SetProperty(ref _dailyLimitMinutes, value))
            {
                RaisePropertyChanged(nameof(RemainingMinutes));
            }
        }
    }

    public int TargetLimitMinutes
    {
        get => _targetLimitMinutes;
        set => SetProperty(ref _targetLimitMinutes, value);
    }

    public string AllowedWindow
    {
        get => _allowedWindow;
        set => SetProperty(ref _allowedWindow, value);
    }

    public string RestDays
    {
        get => _restDays;
        set => SetProperty(ref _restDays, value);
    }

    public string PreferredActivities
    {
        get => _preferredActivities;
        set => SetProperty(ref _preferredActivities, value);
    }

    public int TodayUsageMinutes
    {
        get => _todayUsageMinutes;
        set
        {
            if (SetProperty(ref _todayUsageMinutes, value))
            {
                RaisePropertyChanged(nameof(RemainingMinutes));
            }
        }
    }

    public int WeeklyAverageMinutes
    {
        get => _weeklyAverageMinutes;
        set => SetProperty(ref _weeklyAverageMinutes, value);
    }

    public int CleanDays
    {
        get => _cleanDays;
        set => SetProperty(ref _cleanDays, value);
    }

    public int CoinsBalance
    {
        get => _coinsBalance;
        set => SetProperty(ref _coinsBalance, value);
    }

    public double ProgressPercent
    {
        get => _progressPercent;
        set => SetProperty(ref _progressPercent, value);
    }

    public string CurrentSuggestion
    {
        get => _currentSuggestion;
        set => SetProperty(ref _currentSuggestion, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string LimitTitle
    {
        get => _limitTitle;
        set => SetProperty(ref _limitTitle, value);
    }

    public string LimitMessage
    {
        get => _limitMessage;
        set => SetProperty(ref _limitMessage, value);
    }

    public string LimitSuggestion
    {
        get => _limitSuggestion;
        set => SetProperty(ref _limitSuggestion, value);
    }

    public bool IsLimitReached
    {
        get => _isLimitReached;
        set => SetProperty(ref _isLimitReached, value);
    }

    public int RemainingMinutes => Math.Max(0, DailyLimitMinutes - TodayUsageMinutes);

    public async Task InitializeAsync()
    {
        _profile = await userProfileService.GetOrCreatePrimaryProfileAsync();
        await RefreshAsync();
    }

    private async Task SaveProfileAsync()
    {
        if (_profile is null)
        {
            return;
        }

        _profile.Name = ProfileName;
        _profile.DependencyLevel = DependencyLevel;
        _profile.DailyLimitMinutes = DailyLimitMinutes;
        _profile.TargetLimitMinutes = TargetLimitMinutes;
        _profile.AllowedWindow = AllowedWindow;
        _profile.RestDays = RestDays;
        _profile.PreferredActivities = PreferredActivities;

        await userProfileService.UpdateProfileAsync(_profile);
        StatusMessage = "Профиль сохранён";
        await RefreshAsync();
    }

    private async Task LogUsageAsync(int minutes, string platform)
    {
        if (_profile is null)
        {
            return;
        }

        await usageTrackerService.LogUsageAsync(_profile.Id, minutes, platform);
        StatusMessage = $"Добавлена сессия: {platform}, {minutes} мин.";
        await RefreshAsync();
    }

    private async Task AcceptSuggestionAsync()
    {
        if (_profile is null || !IsLimitReached)
        {
            return;
        }

        var alert = new LimitAlert
        {
            Title = LimitTitle,
            Message = LimitMessage,
            Suggestion = LimitSuggestion,
            RewardCoins = 10
        };

        await accessControlService.AcceptSuggestionAsync(_profile.Id, alert);
        StatusMessage = $"Альтернатива принята, начислено {alert.RewardCoins} монет";
        IsLimitReached = false;
        await RefreshAsync();
    }

    private async Task RedeemSkipAsync()
    {
        if (_profile is null)
        {
            return;
        }

        var success = await accessControlService.RedeemSkipAsync(_profile.Id);
        StatusMessage = success
            ? "15 минут добавлены к лимиту за 30 монет"
            : "Недостаточно монет для разового пропуска";
        await RefreshAsync();
    }

    private async Task ResetTodayAsync()
    {
        if (_profile is null)
        {
            return;
        }

        await usageTrackerService.ResetTodayAsync(_profile.Id);
        StatusMessage = "Сегодняшняя статистика очищена";
        IsLimitReached = false;
        await RefreshAsync();
    }

    private async Task RefreshAsync()
    {
        if (_profile is null)
        {
            return;
        }

        _profile = await userProfileService.GetOrCreatePrimaryProfileAsync();
        var snapshot = await progressAnalyzerService.BuildSnapshotAsync(_profile.Id);

        ProfileName = snapshot.Profile.Name;
        DependencyLevel = snapshot.Profile.DependencyLevel;
        DailyLimitMinutes = snapshot.Profile.DailyLimitMinutes;
        TargetLimitMinutes = snapshot.Profile.TargetLimitMinutes;
        AllowedWindow = snapshot.Profile.AllowedWindow;
        RestDays = snapshot.Profile.RestDays;
        PreferredActivities = snapshot.Profile.PreferredActivities;
        TodayUsageMinutes = snapshot.TodayUsageMinutes;
        WeeklyAverageMinutes = snapshot.WeeklyAverageMinutes;
        CleanDays = snapshot.CleanDays;
        CoinsBalance = snapshot.Profile.CoinsBalance;
        ProgressPercent = snapshot.ProgressPercent;
        CurrentSuggestion = snapshot.CurrentSuggestion;

        DailyPlan.Clear();
        foreach (var item in snapshot.DailyPlan)
        {
            DailyPlan.Add(item);
        }

        RecentSessions.Clear();
        foreach (var session in snapshot.RecentSessions)
        {
            RecentSessions.Add(new ActivitySessionItemViewModel
            {
                Platform = session.Platform,
                Duration = $"{session.DurationMinutes} мин",
                Timestamp = session.EndedAtUtc.ToLocalTime().ToString("dd.MM HH:mm")
            });
        }

        await UpdateLimitStateAsync();
        RaisePropertyChanged(nameof(RemainingMinutes));
    }

    private async Task UpdateLimitStateAsync()
    {
        if (_profile is null)
        {
            return;
        }

        var alert = await accessControlService.CheckLimitReachedAsync(_profile.Id);
        if (alert is null)
        {
            IsLimitReached = false;
            LimitTitle = string.Empty;
            LimitMessage = string.Empty;
            LimitSuggestion = string.Empty;
            return;
        }

        IsLimitReached = true;
        LimitTitle = alert.Title;
        LimitMessage = alert.Message;
        LimitSuggestion = alert.Suggestion;
    }

    private void RunSafeAsync(Func<Task> action)
    {
        _ = ExecuteAsync(action);
    }

    private async Task ExecuteAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Ошибка: {ex.Message}";
        }
    }
}
