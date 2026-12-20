using Microsoft.CodeAnalysis;

namespace NuttX.Lvgl.XmlGen
{
    internal static class Diagnostics
    {
        private const string Category = "NuttX.Lvgl.XmlGen";

        public static readonly DiagnosticDescriptor InvalidXml = new DiagnosticDescriptor(
            id: "LVXML001",
            title: "Invalid LVGL XML document",
            messageFormat: "Invalid LVGL XML in '{0}': {1}",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor InvalidElementOrAttribute = new DiagnosticDescriptor(
            id: "LVXML002",
            title: "Unknown or invalid LVGL XML element or attribute",
            messageFormat: "Invalid LVGL XML element or attribute in '{0}': {1}",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);

        public static readonly DiagnosticDescriptor InvalidIdentifier = new DiagnosticDescriptor(
            id: "LVXML003",
            title: "Invalid or duplicate C# identifier in LVGL XML",
            messageFormat: "Invalid or duplicate identifier in '{0}': {1}",
            category: Category,
            defaultSeverity: DiagnosticSeverity.Error,
            isEnabledByDefault: true);
    }
}
