using System.IO;
using System.Windows;

namespace LearningHub.Services;

internal static class ThemeService
{
    private static readonly Dictionary<string, string> Themes = new()
    {
        ["Тёмно-синяя"] = "Dark.xaml",
        ["Кофейная"] = "Coffee.xaml",
        ["Серая"] = "Gray.xaml"
    };

    public static IEnumerable<string> Names => Themes.Keys;
    private static string FilePath => Path.Combine(App.Services.DataDirectory, "theme.txt");

    public static string Restore()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var name = File.ReadAllText(FilePath).Trim();
                if (Themes.ContainsKey(name))
                {
                    Apply(name);
                    return name;
                }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLogger.LogError("Cannot read theme preference.", ex);
        }

        return "Тёмно-синяя";
    }

    public static void Select(string name)
    {
        if (string.IsNullOrEmpty(name) || !Themes.ContainsKey(name)) return;
        Apply(name);
        try
        {
            File.WriteAllText(FilePath, name);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            AppLogger.LogError("Cannot save theme preference.", ex);
        }
    }

    private static void Apply(string name)
    {
        var resources = Application.Current.Resources.MergedDictionaries;
        var current = resources.First(d =>
            d.Source?.OriginalString.Contains("Themes/", StringComparison.OrdinalIgnoreCase) == true);
        resources[resources.IndexOf(current)] = new ResourceDictionary
        {
            Source = new Uri($"/LearningHub;component/Resources/Themes/{Themes[name]}", UriKind.Relative)
        };
    }
}
