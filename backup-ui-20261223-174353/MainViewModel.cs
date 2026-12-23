using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearningHub.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;

namespace LearningHub.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string pageTitle = "Главная";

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

    public ObservableCollection<string> ThemeOptions { get; } = new()
    {
        "Тёмно-синяя",
        "Светло-серая",
        "Кофейная"
    };

    public MainViewModel()
    {
        _ = LoadDirectionsAsync();
    }

    partial void OnSearchTextChanged(string value)
    {
        RefreshFilteredDirections();
    }

    partial void OnSelectedFilterChanged(string value)
    {
        RefreshFilteredDirections();
    }

    partial void OnSelectedThemeChanged(string value)
    {
        ApplyTheme(value);
    }

    private void ApplyTheme(string theme)
    {
        string file = theme switch
        {
            "Светло-серая" => "Light.xaml",
            "Кофейная" => "Coffee.xaml",
            _ => "Dark.xaml"
        };

        var dictionaries = Application.Current.Resources.MergedDictionaries;

        var index = -1;

        for (int i = 0; i < dictionaries.Count; i++)
        {
            if (dictionaries[i].Source?.OriginalString.Contains("Themes/") == true)
            {
                index = i;
                break;
            }
        }

        var dictionary = new ResourceDictionary
        {
            Source = new Uri($"Resources/Themes/{file}", UriKind.Relative)
        };

        if (index >= 0)
            dictionaries[index] = dictionary;
        else
            dictionaries.Add(dictionary);
    }

    private async Task LoadDirectionsAsync()
    {
        try
        {
            if (App.Services is null)
                return;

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
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Не удалось загрузить направления: {ex}");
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
    private void SelectDirection(DirectionCardViewModel? direction)
    {
        if (direction is not null &&
            FilteredDirections.Contains(direction))
        {
            SelectedDirection = direction;
        }
    }

    [RelayCommand]
    private void Navigate(string? destination)
    {
        if (!string.IsNullOrWhiteSpace(destination))
            PageTitle = destination;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        int index = ThemeOptions.IndexOf(SelectedTheme);
        SelectedTheme = ThemeOptions[(index + 1) % ThemeOptions.Count];
    }
}
