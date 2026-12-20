using System.Collections.ObjectModel;
using System.Windows;
using QTrack.Models;
using QTrack.Services;
using QTrack.Utils;

namespace QTrack.ViewModels
{
    // ReSharper disable once ClassNeverInstantiated.Global
    public class MainWindowViewModel : BindableBase
    {
        private readonly Func<IssuesViewModel> issuesVmFactory;
        private string title = "QTrack";
        private ITabViewModels? selectedTab;

        public MainWindowViewModel()
        {
            AppLogger.Info("MainWindowViewModel created");
            issuesVmFactory = () => new IssuesViewModel(
                new MockIssueService(),
                new TimerService(),
                () => new IssueDetailViewModel(),
                new TabService());
        }

        public MainWindowViewModel(
            ProjectsViewModel projectsVm,
            Func<IssuesViewModel> issuesVmFactory,
            AppSettings appSettings,
            CommandPaletteViewModel commandPaletteVm,
            TabService tabService)
        {
            AppLogger.Info("MainWindowViewModel created");

            // 引数に欠けがあった場合はまともに動かないため、例外をスローして落とす
            ArgumentNullException.ThrowIfNull(projectsVm);
            ArgumentNullException.ThrowIfNull(issuesVmFactory);

            ArgumentNullException.ThrowIfNull(appSettings);
            ArgumentNullException.ThrowIfNull(commandPaletteVm);

            CommandPaletteViewModel = commandPaletteVm;

            AppLogger.Info(projectsVm.ToString() ?? string.Empty);
            this.issuesVmFactory = issuesVmFactory;
            TabService = tabService;
            TabService.AddTab(projectsVm);
            TabService.SelectedTab = projectsVm;

            projectsVm.OpenProjectEvent += OnOpenProjectEvent;

            #if DEBUG
            _ = InitializeDebugStateAsync(appSettings);
            #endif
        }

        public string Title { get => title; set => SetProperty(ref title, value); }

        public CommandPaletteViewModel CommandPaletteViewModel { get; set; }

        public DelegateCommand TogglePaletteCommand => new (OnToggleCommandPalette);

        public TabService TabService { get; }

        private async void OnOpenProjectEvent(object? sender, Project project)
        {
            try
            {
                await OnOpenProjectIssuesAsync(project);
            }
            catch (Exception ex)
            {
                // 必要に応じてログ出力やユーザーへのエラー通知
                var msg = $"プロジェクト \"{project.Name}\" のオープンに失敗しました: {ex.Message}";
                AppLogger.Warn(msg);

                MessageBox.Show(
                    msg,
                    "エラー",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private async Task OnOpenProjectIssuesAsync(Project project)
        {
            // 1. 既に開いているタブがあればそれをアクティブにする（重複オープンを防ぐ場合）
            var existingTab = TabService.Tabs
                .OfType<IssuesViewModel>()
                .FirstOrDefault(vm => vm.CurrentProject?.Name == project.Name);

            if (existingTab != null)
            {
                TabService.SelectedTab = existingTab;
                return;
            }

            // 2. DI経由で新しいインスタンスを作成
            var newIssuesVm = issuesVmFactory();

            // 3. データを初期化
            await newIssuesVm.InitializeAsync(project);

            // 4. タブ一覧に追加して選択状態にする
            TabService.AddTab(newIssuesVm);
            TabService.SelectedTab = newIssuesVm;
        }

        private void OnToggleCommandPalette()
        {
            if (CommandPaletteViewModel.IsOpen)
            {
                CommandPaletteViewModel.IsOpen = false;
            }
            else
            {
                // 選択中のタブや選択課題の情報を渡して開く
                CommandPaletteViewModel.Open(contextDescription: TabService.SelectedTab?.Header);
            }
        }

        #if DEBUG
        private async Task InitializeDebugStateAsync(AppSettings appSettings)
        {
            // コンストラクタ内では await できないため、インデックスの設定まで含めて非同期メソッドで実行
            try
            {
                await OnOpenProjectIssuesAsync(new Project { Name = "Auto Generated Project 1", });

                if (appSettings.InitialTabIndexForDebug >= 0 &&
                    appSettings.InitialTabIndexForDebug < TabService.Tabs.Count)
                {
                    TabService.SelectedTab = TabService.Tabs[appSettings.InitialTabIndexForDebug];
                }
            }
            catch (Exception ex)
            {
                AppLogger.Warn($"Debug初期化に失敗しました: {ex.Message}");
            }
        }
        #endif
    }
}