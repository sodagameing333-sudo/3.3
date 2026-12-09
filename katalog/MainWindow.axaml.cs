using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace katalog;

public partial class MainWindow : Window
{
    private const string DataRelativePath = "dane/pozycje.txt";

    public MainWindow()
    {
        InitializeComponent();
        LoadItems();
    }

    private void OnRefreshClick(object? sender, RoutedEventArgs e)
    {
        LoadItems();
    }

    private void LoadItems()
    {
        ItemsListBox.Items.Clear();
        string? path = ResolveDataPath();

        if (path is null)
        {
            StatusText.Text = "Nie znaleziono pliku dane/pozycje.txt.";
            return;
        }

        List<string> formatted = ReadFormattedItems(path);
        foreach (string entry in formatted)
        {
            ItemsListBox.Items.Add(entry);
        }

        StatusText.Text = $"Wczytano pozycji: {formatted.Count}";
    }

    private static string? ResolveDataPath()
    {
        if (File.Exists(DataRelativePath))
        {
            return DataRelativePath;
        }

        string parentPath = Path.Combine("..", DataRelativePath);
        return File.Exists(parentPath) ? parentPath : null;
    }

    private static List<string> ReadFormattedItems(string path)
    {
        var result = new List<string>();
        foreach (string rawLine in File.ReadAllLines(path, Encoding.UTF8))
        {
            string? formatted = FormatItemLine(rawLine);
            if (formatted is not null)
            {
                result.Add(formatted);
            }
        }
        return result;
    }

    private static string? FormatItemLine(string rawLine)
    {
        if (string.IsNullOrWhiteSpace(rawLine))
        {
            return null;
        }

        string[] parts = rawLine.Split(';');
        if (parts.Length < 3)
        {
            return rawLine.Trim();
        }

        string title = parts[0].Trim();
        string year = parts[1].Trim();
        string rating = parts[2].Trim();
        return $"{title} ({year}) — ocena: {rating}";
    }
}
