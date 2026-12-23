using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LearningHub.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

namespace LearningHub.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty] private string pageTitle = "Главная";
    public ObservableCollection<DirectionCardViewModel> Directions { get; } = new();

    public MainViewModel()
    {
        _ = LoadDirectionsAsync();
    }

    private async Task LoadDirectionsAsync()
    {
        try
        {
            if (App.Services is null) return;
            await using var db = await App.Services.DbFactory.CreateDbContextAsync();
            var items = await db.LearningDirections.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            Application.Current.Dispatcher.Invoke(() =>
            {
                Directions.Clear();
                foreach (var item in items) Directions.Add(new DirectionCardViewModel(item));
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Не удалось загрузить направления: {ex}");
        }
    }

    [RelayCommand]
    private void Navigate(string? destination)
    {
        if (!string.IsNullOrWhiteSpace(destination)) PageTitle = destination;
    }

    [RelayCommand]
    private void ToggleTheme()
    {
        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var current = dictionaries.FirstOrDefault(d => d.Source?.OriginalString.Contains("Themes/") == true);
        var isDark = current?.Source?.OriginalString.EndsWith("Dark.xaml", StringComparison.OrdinalIgnoreCase) == true;
        dictionaries.Clear();
        dictionaries.Add(new ResourceDictionary { Source = new Uri(isDark ? "Resources/Themes/Light.xaml" : "Resources/Themes/Dark.xaml", UriKind.Relative) });
    }
}
