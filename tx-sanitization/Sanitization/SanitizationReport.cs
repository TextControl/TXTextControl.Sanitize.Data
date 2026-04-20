namespace TxSanitization.Sanitization;

internal sealed class SanitizationReport
{
    public bool MetadataAuthorCleared { get; set; }
    public bool MetadataCreationDateCleared { get; set; }
    public bool MetadataCreatorApplicationCleared { get; set; }
    public bool MetadataDocumentBasePathCleared { get; set; }
    public int MetadataDocumentKeywordsCleared { get; set; }
    public bool MetadataDocumentSubjectCleared { get; set; }
    public bool MetadataDocumentTitleCleared { get; set; }
    public int MetadataUserDefinedPropertiesCleared { get; set; }
    public int MetadataEmbeddedFilesCleared { get; set; }

    public int TextFormFieldValuesCleared { get; set; }
    public int CheckFormFieldValuesCleared { get; set; }
    public int SelectionFormFieldValuesCleared { get; set; }
    public int DateFormFieldValuesCleared { get; set; }

    public int CommentsRemoved { get; set; }
    public int TrackedChangesRemoved { get; set; }

    public bool HasSanitizableData =>
        MetadataAuthorCleared ||
        MetadataCreationDateCleared ||
        MetadataCreatorApplicationCleared ||
        MetadataDocumentBasePathCleared ||
        MetadataDocumentKeywordsCleared > 0 ||
        MetadataDocumentSubjectCleared ||
        MetadataDocumentTitleCleared ||
        MetadataUserDefinedPropertiesCleared > 0 ||
        MetadataEmbeddedFilesCleared > 0 ||
        TextFormFieldValuesCleared > 0 ||
        CheckFormFieldValuesCleared > 0 ||
        SelectionFormFieldValuesCleared > 0 ||
        DateFormFieldValuesCleared > 0 ||
        CommentsRemoved > 0 ||
        TrackedChangesRemoved > 0;
}
