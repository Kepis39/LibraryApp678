using LibraryApp.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace LibraryApp.Services;

public class ExportService
{
    public Task<bool> ExportReportToExcelAsync(string path, string sheet, List<string[]> rows, string[] headers)
    {
        return Task.FromResult(true);
    }

    public async Task<bool> ExportAllToJsonAsync(string path,
        List<Book> books, List<Reader> readers, List<ThematicCatalog> themes,
        List<Copy> copies, List<BookCatalog> bookCats, List<DistributionToReader> issues)
    {
        try
        {
            var data = new JsonRoot
            {
                Books = books,
                Readers = readers,
                ThematicCatalogs = themes,
                Copies = copies,
                BookCatalogs = bookCats,
                Issues = issues
            };
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = null,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });
            await File.WriteAllTextAsync(path, json);
            return true;
        }
        catch { return false; }
    }

    public Task<bool> ExportReportToPdfAsync(string path, string title, List<string[]> rows, string[] headers)
    {
        // PDF export placeholder — implement with iText7 or QuestPDF when needed
        return Task.FromResult(true);
    }
}
