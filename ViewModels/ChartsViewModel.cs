using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LibraryApp.Models;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace LibraryApp.ViewModels;

public partial class ChartsViewModel : ViewModelBase
{
    [ObservableProperty] private string _status = "Select a chart to load";

    // Bar Chart
    [ObservableProperty] private ISeries[] _barSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _barXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _barYAxes = Array.Empty<Axis>();

    // Pie Chart
    [ObservableProperty] private ISeries[] _pieSeries = Array.Empty<ISeries>();

    // Line Chart
    [ObservableProperty] private ISeries[] _lineSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _lineXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _lineYAxes = Array.Empty<Axis>();

    // Histogram
    [ObservableProperty] private ISeries[] _histSeries = Array.Empty<ISeries>();
    [ObservableProperty] private Axis[] _histXAxes = Array.Empty<Axis>();
    [ObservableProperty] private Axis[] _histYAxes = Array.Empty<Axis>();

    [RelayCommand]
    private async Task LoadBarChart()
    {
        await using var ctx = new LibraryabonementContext();
        var books = await ctx.Books.AsNoTracking().ToListAsync();
        var copies = await ctx.Copies.AsNoTracking().ToListAsync();

        var data = books.Select(b => new
        {
            Label = b.Title?.Length > 12 ? b.Title[..12] + "..." : b.Title ?? "",
            Count = copies.Count(c => c.BookId == b.BookId)
        }).Where(x => x.Count > 0).ToList();

        BarSeries = new ISeries[]
        {
            new ColumnSeries<int>
            {
                Name = "Copies",
                Values = data.Select(d => d.Count).ToArray(),
                Fill = new SolidColorPaint(SKColor.Parse("#007ACC")),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 12,
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString()
            }
        };

        BarXAxes = new Axis[]
        {
            new Axis
            {
                Labels = data.Select(d => d.Label).ToArray(),
                LabelsPaint = new SolidColorPaint(SKColors.LightGray),
                TextSize = 10
            }
        };

        BarYAxes = new Axis[]
        {
            new Axis
            {
                Name = "Count",
                NamePaint = new SolidColorPaint(SKColors.LightGray),
                LabelsPaint = new SolidColorPaint(SKColors.LightGray),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#33334D"))
            }
        };

        Status = $"Bar: {data.Count} books";
    }

    [RelayCommand]
    private async Task LoadPieChart()
    {
        await using var ctx = new LibraryabonementContext();
        var themes = await ctx.ThematicCatalogs.AsNoTracking().ToListAsync();
        var copies = await ctx.Copies.AsNoTracking().ToListAsync();
        var loans = await ctx.Issues.AsNoTracking().Where(l => !l.ReturnDate.HasValue).ToListAsync();

        var data = themes.Select(t => new
        {
            Label = t.ThemeName?.Length > 12 ? t.ThemeName[..12] + "..." : t.ThemeName ?? "",
            Count = loans.Count(l => l.InventoryNumber != null && copies.Any(c => c.InventoryNumber == l.InventoryNumber && c.ThemeCode == t.ThemeCode))
        }).ToList();

        if (data.Sum(d => d.Count) == 0)
        {
            data = themes.Select(t => new
            {
                Label = t.ThemeName?.Length > 12 ? t.ThemeName[..12] + "..." : t.ThemeName ?? "",
                Count = copies.Count(c => c.ThemeCode == t.ThemeCode)
            }).ToList();
        }

        var colors = new[] { "#007ACC", "#4CAF50", "#FF9800", "#F44336", "#9C27B0", "#00BCD4" };

        PieSeries = data.Select((d, i) => new PieSeries<ObservableValue>
        {
            Name = d.Label,
            Values = new ObservableCollection<ObservableValue> { new(d.Count) },
            Fill = new SolidColorPaint(SKColor.Parse(colors[i % colors.Length])),
            DataLabelsPaint = new SolidColorPaint(SKColors.White),
            DataLabelsSize = 12,
            DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Outer,
            DataLabelsFormatter = point => $"{point.Context.Series.Name}: {point.Coordinate.PrimaryValue}",
            InnerRadius = 50
        }).ToArray<ISeries>();

        Status = $"Pie: {data.Count} themes";
    }

    [RelayCommand]
    private async Task LoadLineChart()
    {
        await using var ctx = new LibraryabonementContext();
        var loans = await ctx.Issues.AsNoTracking().Where(l => l.IssueDate.HasValue).ToListAsync();

        var monthly = loans.GroupBy(l => l.IssueDate.Value.ToString("yyyy-MM"))
                           .Select(g => new { Month = g.Key, Count = g.Count() })
                           .OrderBy(x => x.Month)
                           .ToList();

        // Исправлено Alpha - используем WithAlpha
        var fillColor = SKColor.Parse("#007ACC");
        fillColor = fillColor.WithAlpha(80);

        LineSeries = new ISeries[]
        {
            new LineSeries<int>
            {
                Name = "Loans",
                Values = monthly.Select(m => m.Count).ToArray(),
                Fill = new SolidColorPaint(fillColor),
                Stroke = new SolidColorPaint(SKColor.Parse("#007ACC")),
                GeometryFill = new SolidColorPaint(SKColors.White),
                GeometryStroke = new SolidColorPaint(SKColor.Parse("#007ACC")),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 12,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString()
            }
        };

        LineXAxes = new Axis[]
        {
            new Axis
            {
                Labels = monthly.Select(m => m.Month).ToArray(),
                LabelsPaint = new SolidColorPaint(SKColors.LightGray),
                TextSize = 10
            }
        };

        LineYAxes = new Axis[]
        {
            new Axis
            {
                Name = "Loans",
                NamePaint = new SolidColorPaint(SKColors.LightGray),
                LabelsPaint = new SolidColorPaint(SKColors.LightGray),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#33334D"))
            }
        };

        Status = $"Line: {monthly.Count} months";
    }

    [RelayCommand]
    private async Task LoadHistChart()
    {
        await using var ctx = new LibraryabonementContext();
        var books = await ctx.Books.AsNoTracking().Where(b => b.YearOfPublication.HasValue).ToListAsync();

        var byYear = books.GroupBy(b => b.YearOfPublication.Value)
                          .Select(g => new { Year = g.Key.ToString(), Count = g.Count() })
                          .OrderBy(x => x.Year)
                          .ToList();

        HistSeries = new ISeries[]
        {
            new ColumnSeries<int>
            {
                Name = "Books",
                Values = byYear.Select(y => y.Count).ToArray(),
                Fill = new SolidColorPaint(SKColor.Parse("#4CAF50")),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 12,
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsFormatter = point => point.Coordinate.PrimaryValue.ToString()
            }
        };

        HistXAxes = new Axis[]
        {
            new Axis
            {
                Labels = byYear.Select(y => y.Year).ToArray(),
                LabelsPaint = new SolidColorPaint(SKColors.LightGray),
                TextSize = 10
            }
        };

        HistYAxes = new Axis[]
        {
            new Axis
            {
                Name = "Books",
                NamePaint = new SolidColorPaint(SKColors.LightGray),
                LabelsPaint = new SolidColorPaint(SKColors.LightGray),
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#33334D"))
            }
        };

        Status = $"Hist: {byYear.Count} years";
    }
}