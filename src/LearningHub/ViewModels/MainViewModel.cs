using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearningHub.Data;
using LearningHub.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace LearningHub.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PageTitle))]
    private PageId currentPage = PageId.Home;

    public string PageTitle => CurrentPage switch
    {
        PageId.Home => "Главная",
        PageId.Directions => "Мои направления",
        PageId.Course => "Учебная программа",
        PageId.Schedule => "Расписание",
        PageId.Calendar => "Календарь",
        PageId.Workload => "Занятость",
        PageId.Materials => "Учебные материалы",
        PageId.Library => "Библиотека ресурсов",
        PageId.Timer => "Таймер занятий",
        PageId.Statistics => "Статистика",
        PageId.Settings => "Настройки",
        _ => throw new InvalidOperationException()
    };

    [ObservableProperty]
    private string searchText = "";

    [ObservableProperty]
    private string selectedFilter = "Все";

    [ObservableProperty]
    private DirectionCardViewModel? selectedDirection;

    [ObservableProperty]
    private string selectedTheme = "Тёмно-синяя";

    public ObservableCollection<DirectionCardViewModel> Directions { get; } = new();

    public ObservableCollection<DirectionCardViewModel> FilteredDirections { get; } = new();

    public ObservableCollection<string> DirectionFilters { get; } = new()
    {
        "Все",
        "Активные",
        "Не начаты",
        "Приостановлены"
    };

    public IEnumerable<string> AvailableThemes => ThemeService.Names;

    public MainViewModel()
    {
        selectedTheme = ThemeService.Restore();
        _ = LoadDirectionsAsync();
    }

    partial void OnSelectedThemeChanged(string value) => ThemeService.Select(value);

    partial void OnSearchTextChanged(string value)
    {
        RefreshFilteredDirections();
    }

    partial void OnSelectedFilterChanged(string value)
    {
        RefreshFilteredDirections();
    }

    private async Task LoadDirectionsAsync()
    {
        try
        {
            AppLogger.LogInformation("Loading directions started.");

            if (App.Services is null)
            {
                AppLogger.LogError("App.Services is null.");
                return;
            }

            await using var db =
                await App.Services.DbFactory.CreateDbContextAsync();

            var items = await db.LearningDirections
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .ToListAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                Directions.Clear();

                foreach (var item in items)
                    Directions.Add(new DirectionCardViewModel(item));

                RefreshFilteredDirections();

                AppLogger.LogInformation(
                    $"Directions loaded: {Directions.Count}; filtered: {FilteredDirections.Count}.");
            });
        }
        catch (Exception ex)
        {
            AppLogger.LogError("Failed to load directions.", ex);
        }
    }

    private void RefreshFilteredDirections()
    {
        FilteredDirections.Clear();

        IEnumerable<DirectionCardViewModel> query = Directions;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            query = query.Where(x =>
                x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                x.TargetLevel.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                x.CurrentModule.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        }

        query = SelectedFilter switch
        {
            "Активные" => query.Where(x => x.IsActive),
            "Не начаты" => query.Where(x => x.ProgressPercent <= 0),
            "Приостановлены" => query.Where(x => !x.IsActive),
            _ => query
        };

        foreach (var direction in query)
            FilteredDirections.Add(direction);

        if (SelectedDirection is null ||
            !FilteredDirections.Contains(SelectedDirection))
        {
            SelectedDirection = FilteredDirections.FirstOrDefault();
        }
    }

    [RelayCommand]
    private void Navigate(PageId destination)
    {
        if (destination == PageId.Course)
            SelectedDirection ??= Directions.FirstOrDefault();

        if (destination == PageId.Directions && SelectedDirection is { } selected &&
            !FilteredDirections.Contains(selected))
        {
            SearchText = "";
            SelectedFilter = "Все";
            SelectedDirection = selected;
        }

        CurrentPage = destination;
    }
}
