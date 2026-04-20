namespace TxSanitization.Sanitization;

internal static class SanitizationReportPrinter
{
    public static void Print(SanitizationReport report, string valueHeader = "Removed")
    {
        var rows = new (string Category, string Item, string Value)[]
        {
            ("Metadata", "Author", report.MetadataAuthorCleared ? "Yes" : "No"),
            ("Metadata", "CreationDate", report.MetadataCreationDateCleared ? "Yes" : "No"),
            ("Metadata", "CreatorApplication", report.MetadataCreatorApplicationCleared ? "Yes" : "No"),
            ("Metadata", "DocumentBasePath", report.MetadataDocumentBasePathCleared ? "Yes" : "No"),
            ("Metadata", "DocumentKeywords", report.MetadataDocumentKeywordsCleared.ToString()),
            ("Metadata", "DocumentSubject", report.MetadataDocumentSubjectCleared ? "Yes" : "No"),
            ("Metadata", "DocumentTitle", report.MetadataDocumentTitleCleared ? "Yes" : "No"),
            ("Metadata", "UserDefinedProperties", report.MetadataUserDefinedPropertiesCleared.ToString()),
            ("Metadata", "EmbeddedFiles", report.MetadataEmbeddedFilesCleared.ToString()),
            ("Form fields", "TextFormField values", report.TextFormFieldValuesCleared.ToString()),
            ("Form fields", "CheckFormField values", report.CheckFormFieldValuesCleared.ToString()),
            ("Form fields", "SelectionFormField values", report.SelectionFormFieldValuesCleared.ToString()),
            ("Form fields", "DateFormField values", report.DateFormFieldValuesCleared.ToString()),
            ("Review", "Comments", report.CommentsRemoved.ToString()),
            ("Review", "Tracked changes", report.TrackedChangesRemoved.ToString())
        };

        const int categoryWidth = 12;
        const int itemWidth = 26;
        const int valueWidth = 12;

        var separator = $"+{new string('-', categoryWidth + 2)}+{new string('-', itemWidth + 2)}+{new string('-', valueWidth + 2)}+";

        Console.WriteLine();
        Console.WriteLine("Sanitization report");
        Console.WriteLine(separator);
        Console.WriteLine($"| {"Category",-categoryWidth} | {"Item",-itemWidth} | {valueHeader,-valueWidth} |");
        Console.WriteLine(separator);

        foreach (var row in rows)
        {
            Console.WriteLine($"| {row.Category,-categoryWidth} | {row.Item,-itemWidth} | {row.Value,-valueWidth} |");
        }

        Console.WriteLine(separator);
    }
}
