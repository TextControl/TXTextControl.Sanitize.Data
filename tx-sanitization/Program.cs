using TXTextControl;
using TxSanitization.Sanitization;

using var textControl = new ServerTextControl();
textControl.Create();
textControl.Load("pre_sanitizing.tx", StreamType.InternalUnicodeFormat);

// Check for sanitizable data and print the report before sanitization
var checkReport = DocumentSanitizer.CheckForSanitizableData(textControl);

SanitizationReportPrinter.Print(checkReport, "Exists");

// Sanitize the document if needed, then print the report after sanitization
var report = checkReport.HasSanitizableData
    ? DocumentSanitizer.SanitizeBeforeExport(textControl)
    : checkReport;

// Save the sanitized document
textControl.Save("post_sanitizing.tx", StreamType.InternalUnicodeFormat);

// Print the sanitization report after sanitization
SanitizationReportPrinter.Print(report, "Removed");
