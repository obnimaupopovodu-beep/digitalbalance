using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using DigitalBalance.Data;
using DigitalBalance.Services;
using DigitalBalance.ViewModels;
using DigitalBalance.Views;

namespace DigitalBalance;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var dbContext = new AppDbContext();
            var userProfileService = new UserProfileService(dbContext);
            var usageTracker = new UsageTrackerService(dbContext);
            var scheduleBuilder = new ScheduleBuilderService(dbContext);
            var progressAnalyzer = new ProgressAnalyzerService(dbContext);
            var accessControl = new AccessControlService(dbContext, scheduleBuilder);
            var bootstrapper = new AppBootstrapper(dbContext, userProfileService, scheduleBuilder);

            bootstrapper.InitializeAsync().GetAwaiter().GetResult();

            var viewModel = new MainWindowViewModel(
                userProfileService,
                usageTracker,
                progressAnalyzer,
                accessControl);

            viewModel.InitializeAsync().GetAwaiter().GetResult();

            desktop.MainWindow = new MainWindow
            {
                DataContext = viewModel
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}
