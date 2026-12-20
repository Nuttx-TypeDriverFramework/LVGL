using System;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace NuttX.Lvgl.XmlGen
{
    [Generator(LanguageNames.CSharp)]
    public sealed class LvglXmlGenerator : IIncrementalGenerator
    {
        internal const string ParseStepTrackingName = "ParseLvglXml";

        public void Initialize(IncrementalGeneratorInitializationContext context)
        {
            IncrementalValuesProvider<AdditionalText> xmlFiles = context.AdditionalTextsProvider
                .Where(static file =>
                    file.Path.EndsWith(".lvgl.xml", StringComparison.OrdinalIgnoreCase) ||
                    file.Path.EndsWith(".xml", StringComparison.OrdinalIgnoreCase));

            IncrementalValuesProvider<ParseResult> parsed = xmlFiles
                .Select(static (file, ct) =>
                {
                    SourceText? text = file.GetText(ct);
                    if (text == null)
                    {
                        return ParseResult.Empty;
                    }

                    bool isExplicit = file.Path.EndsWith(".lvgl.xml", StringComparison.OrdinalIgnoreCase);
                    return LvglXmlParser.ParseAndGenerate(file.Path, text.ToString(), isExplicit);
                })
                .WithTrackingName(ParseStepTrackingName);

            context.RegisterSourceOutput(parsed, static (spc, result) =>
            {
                foreach (DiagnosticInfo diag in result.Diagnostics.Items)
                {
                    spc.ReportDiagnostic(diag.ToDiagnostic());
                }

                if (result.HintName != null && result.GeneratedSource != null)
                {
                    spc.AddSource(result.HintName, SourceText.From(result.GeneratedSource, Encoding.UTF8));
                }
            });
        }
    }
}
