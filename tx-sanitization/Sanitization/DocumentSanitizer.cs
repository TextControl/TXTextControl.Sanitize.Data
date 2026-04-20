using TXTextControl;

namespace TxSanitization.Sanitization;

internal static class DocumentSanitizer
{
    public static SanitizationReport CheckForSanitizableData(ServerTextControl textControl)
    {
        ArgumentNullException.ThrowIfNull(textControl);
        return Analyze(textControl);
    }

    public static SanitizationReport SanitizeBeforeExport(ServerTextControl textControl)
    {
        ArgumentNullException.ThrowIfNull(textControl);

        var report = Analyze(textControl);
        if (!report.HasSanitizableData)
        {
            return report;
        }

        var documentSettings = textControl.DocumentSettings;
        documentSettings.Author = string.Empty;
        documentSettings.CreationDate = DateTime.MinValue;
        documentSettings.CreatorApplication = string.Empty;
        documentSettings.DocumentBasePath = string.Empty;
        documentSettings.DocumentKeywords = Array.Empty<string>();
        documentSettings.DocumentSubject = string.Empty;
        documentSettings.DocumentTitle = string.Empty;
        documentSettings.UserDefinedDocumentProperties = null;
        documentSettings.EmbeddedFiles = null;

        foreach (FormField formField in textControl.FormFields)
        {
            switch (formField)
            {
                case TextFormField textFormField:
                    textFormField.Text = string.Empty;
                    break;
                case CheckFormField checkFormField:
                    checkFormField.Checked = false;
                    break;
                case SelectionFormField selectionFormField:
                    selectionFormField.SelectedIndex = -1;
                    selectionFormField.Text = string.Empty;
                    break;
                case DateFormField dateFormField:
                    dateFormField.Date = null;
                    break;
            }
        }

        foreach (IFormattedText textPart in textControl.TextParts)
        {
            while (textPart.Comments.Count > 0)
            {
                textPart.Comments.Remove(textPart.Comments[1]);
            }

            while (textPart.TrackedChanges.Count > 0)
            {
                textPart.TrackedChanges.Remove(textPart.TrackedChanges[1], true);
            }
        }

        return report;
    }

    private static SanitizationReport Analyze(ServerTextControl textControl)
    {
        var report = new SanitizationReport();
        var documentSettings = textControl.DocumentSettings;

        if (!string.IsNullOrWhiteSpace(documentSettings.Author)) report.MetadataAuthorCleared = true;
        if (documentSettings.CreationDate != DateTime.MinValue) report.MetadataCreationDateCleared = true;
        if (!string.IsNullOrWhiteSpace(documentSettings.CreatorApplication)) report.MetadataCreatorApplicationCleared = true;
        if (!string.IsNullOrWhiteSpace(documentSettings.DocumentBasePath)) report.MetadataDocumentBasePathCleared = true;
        if (documentSettings.DocumentKeywords.Length > 0) report.MetadataDocumentKeywordsCleared = documentSettings.DocumentKeywords.Length;
        if (!string.IsNullOrWhiteSpace(documentSettings.DocumentSubject)) report.MetadataDocumentSubjectCleared = true;
        if (!string.IsNullOrWhiteSpace(documentSettings.DocumentTitle)) report.MetadataDocumentTitleCleared = true;
        if (documentSettings.UserDefinedDocumentProperties is not null) report.MetadataUserDefinedPropertiesCleared = documentSettings.UserDefinedDocumentProperties.Count;
        if (documentSettings.EmbeddedFiles is not null) report.MetadataEmbeddedFilesCleared = documentSettings.EmbeddedFiles.Length;

        foreach (FormField formField in textControl.FormFields)
        {
            switch (formField)
            {
                case TextFormField textFormField when !string.IsNullOrEmpty(textFormField.Text):
                    report.TextFormFieldValuesCleared++;
                    break;
                case CheckFormField checkFormField when checkFormField.Checked:
                    report.CheckFormFieldValuesCleared++;
                    break;
                case SelectionFormField selectionFormField when selectionFormField.SelectedIndex != -1 || !string.IsNullOrEmpty(selectionFormField.Text):
                    report.SelectionFormFieldValuesCleared++;
                    break;
                case DateFormField dateFormField when dateFormField.Date.HasValue:
                    report.DateFormFieldValuesCleared++;
                    break;
            }
        }

        foreach (IFormattedText textPart in textControl.TextParts)
        {
            report.CommentsRemoved += textPart.Comments.Count;
            report.TrackedChangesRemoved += textPart.TrackedChanges.Count;
        }

        return report;
    }
}
