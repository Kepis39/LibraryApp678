using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Models;
using LibraryApp.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.ViewModels;

public partial class ImportExportViewModel : ViewModelBase
{
    private readonly DataService _data = new();
    private readonly ImportService _import = new();
    private readonly ExportService _export = new();

    [ObservableProperty] private string _status = "Select operation";
    [ObservableProperty] private ObservableCollection<Book> _books = new();
    [ObservableProperty] private ObservableCollection<Copy> _copies = new();
    [ObservableProperty] private ObservableCollection<Reader> _readers = new();
    [ObservableProperty] private ObservableCollection<ThematicCatalog> _themes = new();
    [ObservableProperty] private ObservableCollection<BookCatalog> _bookCatalogs = new();
    [ObservableProperty] private ObservableCollection<DistributionToReader> _issues = new();

    public ImportExportViewModel()
    {
        _ = LoadAllAsync();
    }

    [RelayCommand]
    private async Task LoadAllAsync()
    {
        Books = new ObservableCollection<Book>(await _data.GetBooksAsync());
        Copies = new ObservableCollection<Copy>(await _data.GetCopiesAsync());
        Readers = new ObservableCollection<Reader>(await _data.GetReadersAsync());
        Themes = new ObservableCollection<ThematicCatalog>(await _data.GetThemesAsync());
        await using var ctx = new LibraryabonementContext();
        BookCatalogs = new ObservableCollection<BookCatalog>(await ctx.BookCatalogs.AsNoTracking().ToListAsync());
        Issues = new ObservableCollection<DistributionToReader>(await ctx.Issues.AsNoTracking().ToListAsync());
        Status = $"Loaded: {Books.Count} books, {Copies.Count} copies, {Readers.Count} readers, {Themes.Count} themes, {BookCatalogs.Count} book-catalogs, {Issues.Count} issues";
    }

    [RelayCommand]
    private async Task ImportCsv()
    {
        var w = GetWindow(); if (w == null) return;
        var files = await w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = new[] { new FilePickerFileType("CSV") { Patterns = new[] { "*.csv" } } }
        });
        if (files.Count == 0) return;
        var path = files[0].TryGetLocalPath();
        if (string.IsNullOrEmpty(path)) { Status = "No path"; return; }
        if (await _import.ImportCsvAutoAsync(path)) { await LoadAllAsync(); Status = "Import OK"; }
        else Status = $"Import failed: {string.Join(", ", _import.ImportErrors)}";
    }

    [RelayCommand]
    private async Task ImportExcel()
    {
        var w = GetWindow(); if (w == null) return;
        var files = await w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = new[] { new FilePickerFileType("Excel") { Patterns = new[] { "*.xlsx" } } }
        });
        if (files.Count == 0) return;
        var path = files[0].TryGetLocalPath();
        if (string.IsNullOrEmpty(path)) { Status = "No path"; return; }
        if (await _import.ImportExcelAutoAsync(path)) { await LoadAllAsync(); Status = "Import OK"; }
        else Status = $"Import failed: {string.Join(", ", _import.ImportErrors)}";
    }

    [RelayCommand]
    private async Task ImportJson()
    {
        var w = GetWindow(); if (w == null) return;
        var files = await w.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } }
        });
        if (files.Count == 0) return;
        var path = files[0].TryGetLocalPath();
        if (string.IsNullOrEmpty(path)) { Status = "No path"; return; }
        if (await _import.ImportJsonAutoAsync(path)) { await LoadAllAsync(); Status = "Import OK"; }
        else Status = $"Import failed: {string.Join(", ", _import.ImportErrors)}";
    }

    [RelayCommand]
    private async Task ExportJsonAll()
    {
        var w = GetWindow(); if (w == null) return;
        var file = await w.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            DefaultExtension = "json",
            FileTypeChoices = new[] { new FilePickerFileType("JSON") { Patterns = new[] { "*.json" } } }
        });
        if (file == null) return;
        var path = file.TryGetLocalPath(); if (string.IsNullOrEmpty(path)) { Status = "No path"; return; }
        bool r = await _export.ExportAllToJsonAsync(path, Books.ToList(), Readers.ToList(), Themes.ToList(), Copies.ToList(), BookCatalogs.ToList(), Issues.ToList());
        Status = r ? "Export JSON OK" : "Export failed";
    }

    private static Avalonia.Controls.Window? GetWindow() =>
        (Avalonia.Application.Current?.ApplicationLifetime as Avalonia.Controls.ApplicationLifetimes.ClassicDesktopStyleApplicationLifetime)?.MainWindow;
}