using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;
using NuttX.Lvgl.XmlGen;
using Xunit;

namespace NuttX.Lvgl.Tests;

public sealed class XmlGeneratorTests
{
    private sealed class InMemoryAdditionalText : AdditionalText
    {
        private readonly SourceText _text;

        public InMemoryAdditionalText(string path, string content)
        {
            Path = path;
            _text = SourceText.From(content, Encoding.UTF8);
        }

        public override string Path { get; }

        public override SourceText GetText(CancellationToken cancellationToken = default) => _text;
    }

    private static CSharpCompilation CreateCompilation(params SyntaxTree[] syntaxTrees)
    {
        var references = new List<MetadataReference>
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(LvObj).Assembly.Location),
        };

        string? runtimeDir = Path.GetDirectoryName(typeof(object).Assembly.Location);
        if (runtimeDir != null)
        {
            string sysRuntime = Path.Combine(runtimeDir, "System.Runtime.dll");
            if (File.Exists(sysRuntime))
            {
                references.Add(MetadataReference.CreateFromFile(sysRuntime));
            }
        }

        return CSharpCompilation.Create(
            assemblyName: "TestAssembly",
            syntaxTrees: syntaxTrees,
            references: references,
            options: new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary,
                nullableContextOptions: NullableContextOptions.Enable));
    }

    private static void AssertNoWarningsOrErrors(Compilation compilation)
    {
        Diagnostic[] problems = compilation.GetDiagnostics()
            .Where(d => d.Severity >= DiagnosticSeverity.Warning)
            .ToArray();
        Assert.Empty(problems);
    }

    private static (ImmutableArray<Diagnostic> Diagnostics, ImmutableArray<GeneratedSourceResult> Sources, Compilation OutputCompilation)
        RunGenerator(params (string Path, string Content)[] files)
    {
        CSharpCompilation compilation = CreateCompilation();
        var additionalTexts = files.Select(f => (AdditionalText)new InMemoryAdditionalText(f.Path, f.Content)).ToImmutableArray();

        var generator = new LvglXmlGenerator();
        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [generator.AsSourceGenerator()],
            additionalTexts: additionalTexts);

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation, out Compilation outputCompilation, out _);
        GeneratorDriverRunResult runResult = driver.GetRunResult();
        return (runResult.Diagnostics, runResult.Results[0].GeneratedSources, outputCompilation);
    }

    [Fact]
    public void ScreenFormat_GeneratesExpectedCodeWithEscapingAndStyles()
    {
        const string xml = """
            <screen name="DashboardView" namespace="App.Ui" bg_color="#0F172A" flex_flow="column" pad_all="16">
              <lv_label name="Header" text="Line 1\n&quot;Quoted&quot; \\ Path" text_color="0xF8FAFC" align="top_mid" x="4" y="10" font_size="20" />
              <lv_obj width="content" height="50%" radius="6" bg_opa="80%">
                <lv_slider name="TempSlider" min_value="-10" max_value="85" value="25" />
              </lv_obj>
            </screen>
            """;

        var (diags, sources, outputCompilation) = RunGenerator(("DashboardView.lvgl.xml", xml));

        Assert.Empty(diags);
        AssertNoWarningsOrErrors(outputCompilation);
        Assert.Single(sources);
        Assert.StartsWith("App.Ui.DashboardView.", sources[0].HintName);
        Assert.EndsWith(".g.cs", sources[0].HintName);

        string code = sources[0].SourceText.ToString();
        Assert.Contains("namespace App.Ui;", code);
        Assert.Contains("public sealed partial class DashboardView", code);
        Assert.Contains("public global::NuttX.Lvgl.LvObj Root { get; }", code);
        Assert.Contains("public global::NuttX.Lvgl.LvLabel Header { get; }", code);
        Assert.Contains("public global::NuttX.Lvgl.LvSlider TempSlider { get; }", code);
        Assert.Contains("this.Root.SetStyleBgColor(0x0F172Au);", code);
        Assert.Contains("this.Root.SetFlexFlow(global::NuttX.Lvgl.LvFlexFlow.Column);", code);
        Assert.Contains("this.Header.SetText(\"Line 1\\n\\\"Quoted\\\" \\\\ Path\");", code);
        Assert.Contains("this.Header.Obj.Align(global::NuttX.Lvgl.LvAlign.TopMid, 4, 10);", code);
        Assert.Contains("_w1.SetWidth(global::NuttX.Lvgl.LvCoord.Content);", code);
        Assert.Contains("_w1.SetHeight(global::NuttX.Lvgl.LvCoord.Percent(50));", code);
        Assert.Contains("this.TempSlider.SetRange(-10, 85);", code);
        Assert.Contains("this.TempSlider.SetValue(25);", code);
    }

    [Fact]
    public void ComponentViewFormat_AndShortTags_GenerateExpectedCode()
    {
        const string xml = """
            <component name="StatusCard" xmlns="http://lvgl.io/xml">
              <view width="200" height="100" bg_color="#222222" radius="12">
                <lv_btn name="ConfirmBtn" align="bottom_right" x="-8" y="-8">
                  <lv_label text="OK" align="center" />
                </lv_btn>
              </view>
            </component>
            """;

        var (diags, sources, outputCompilation) = RunGenerator(("StatusCard.xml", xml));

        Assert.Empty(diags);
        AssertNoWarningsOrErrors(outputCompilation);
        Assert.Single(sources);
        Assert.StartsWith("Lvgl.Generated.StatusCard.", sources[0].HintName);

        string code = sources[0].SourceText.ToString();
        Assert.Contains("namespace Lvgl.Generated;", code);
        Assert.Contains("public sealed partial class StatusCard", code);
        Assert.Contains("public global::NuttX.Lvgl.LvButton ConfirmBtn { get; }", code);
        Assert.Contains("this.ConfirmBtn = global::NuttX.Lvgl.LvButton.Create(this.Root);", code);
        Assert.Contains("this.ConfirmBtn.Obj.Align(global::NuttX.Lvgl.LvAlign.BottomRight, -8, -8);", code);
        Assert.Contains("var _w1 = global::NuttX.Lvgl.LvLabel.Create(this.ConfirmBtn.Obj);", code);
    }

    [Fact]
    public void IncrementalCaching_HitsCacheOnUnrelatedCompilationChange()
    {
        const string xml = """
            <screen name="CachedScreen" namespace="App.Cache">
              <lv_label name="Status" text="Ready" />
            </screen>
            """;

        CSharpCompilation comp1 = CreateCompilation(CSharpSyntaxTree.ParseText("public class A {}"));
        var additionalTexts = ImmutableArray.Create<AdditionalText>(
            new InMemoryAdditionalText("CachedScreen.lvgl.xml", xml));

        var generator = new LvglXmlGenerator();
        var options = new GeneratorDriverOptions(
            disabledOutputs: IncrementalGeneratorOutputKind.None,
            trackIncrementalGeneratorSteps: true);

        GeneratorDriver driver = CSharpGeneratorDriver.Create(
            generators: [generator.AsSourceGenerator()],
            additionalTexts: additionalTexts,
            driverOptions: options);

        driver = driver.RunGenerators(comp1);
        GeneratorRunResult run1 = driver.GetRunResult().Results[0];
        Assert.Empty(run1.Diagnostics);
        Assert.Equal(IncrementalStepRunReason.New,
            run1.TrackedSteps["ParseLvglXml"][0].Outputs[0].Reason);

        CSharpCompilation comp2 = comp1.AddSyntaxTrees(CSharpSyntaxTree.ParseText("public class B {}"));
        driver = driver.RunGenerators(comp2);
        GeneratorRunResult run2 = driver.GetRunResult().Results[0];
        Assert.Empty(run2.Diagnostics);
        Assert.Equal(IncrementalStepRunReason.Cached,
            run2.TrackedSteps["ParseLvglXml"][0].Outputs[0].Reason);
        Assert.All(run2.TrackedOutputSteps.SelectMany(kv => kv.Value).SelectMany(s => s.Outputs),
            o => Assert.Equal(IncrementalStepRunReason.Cached, o.Reason));
    }

    [Fact]
    public void SameClassNameInDifferentNamespaces_GeneratesDistinctHintNamesAndCompiles()
    {
        const string xmlA = "<screen name=\"MainView\" namespace=\"App.ModuleA\"><lv_label name=\"Title\" text=\"A\" /></screen>";
        const string xmlB = "<screen name=\"MainView\" namespace=\"App.ModuleB\"><lv_label name=\"Title\" text=\"B\" /></screen>";

        var (diags, sources, outputCompilation) = RunGenerator(
            ("ModuleA/MainView.lvgl.xml", xmlA),
            ("ModuleB/MainView.lvgl.xml", xmlB));

        Assert.Empty(diags);
        Assert.Equal(2, sources.Length);
        Assert.NotEqual(sources[0].HintName, sources[1].HintName);
        AssertNoWarningsOrErrors(outputCompilation);
    }

    [Fact]
    public void ShadowingNamesAndUnicodeLineSeparators_CompileWithoutErrors()
    {
        string xml =
            "<screen name=\"EdgeScreen\" namespace=\"App.Edge\" xmlns:x=\"http://example.com/ns\">" +
            "<lv_obj width=\"100\" />" +
            "<lv_label name=\"parent\" text=\"Hello\u2028Line\u2029End\" />" +
            "<lv_button name=\"_w1\"><lv_label text=\"Inside\" /></lv_button>" +
            "</screen>";

        var (diags, sources, outputCompilation) = RunGenerator(("EdgeScreen.lvgl.xml", xml));

        Assert.Empty(diags);
        Assert.Single(sources);
        string code = sources[0].SourceText.ToString();
        Assert.Contains("this.parent = global::NuttX.Lvgl.LvLabel.Create(this.Root);", code);
        Assert.Contains("this._w1 = global::NuttX.Lvgl.LvButton.Create(this.Root);", code);
        Assert.Contains("\\u2028", code);
        Assert.Contains("\\u2029", code);
        AssertNoWarningsOrErrors(outputCompilation);
    }

    [Fact]
    public void GlobalQualification_PreventsShadowingByWidgetNamesOrNamespace_AndRejectsReservedTypeNames()
    {
        const string shadowXml = """
            <screen name="Dash" namespace="MyApp.NuttX">
              <lv_button name="LvLabel" />
              <lv_label name="Title" text="Hi" width="50%" align="center" />
            </screen>
            """;

        var (shadowDiags, shadowSources, shadowComp) = RunGenerator(("Dash.lvgl.xml", shadowXml));
        Assert.Empty(shadowDiags);
        Assert.Single(shadowSources);
        AssertNoWarningsOrErrors(shadowComp);

        var (fileDiags, fileSources, _) = RunGenerator(("file.lvgl.xml", "<screen name=\"file\" />"));
        Assert.Empty(fileSources);
        Assert.Contains(fileDiags, d => d.Id == "LVXML003");
    }

    [Fact]
    public void LowercaseSnakeCaseFileName_AndCaseInsensitiveRootAttrs_CompileWithZeroWarnings()
    {
        const string snakeXml = "<screen><lv_label name=\"status_lbl\" text=\"OK\" /></screen>";
        var (snakeDiags, snakeSources, snakeComp) = RunGenerator(("home_screen.lvgl.xml", snakeXml));
        Assert.Empty(snakeDiags);
        Assert.Single(snakeSources);
        Assert.Contains("public sealed partial class home_screen", snakeSources[0].SourceText.ToString());
        AssertNoWarningsOrErrors(snakeComp);

        const string upperAttrXml = "<screen Name=\"Dash\" Namespace=\"App.Ui\"><lv_label Name=\"Title\" text=\"Hi\" /></screen>";
        var (upperDiags, upperSources, upperComp) = RunGenerator(("Dash.lvgl.xml", upperAttrXml));
        Assert.Empty(upperDiags);
        Assert.Single(upperSources);
        string upperCode = upperSources[0].SourceText.ToString();
        Assert.Contains("namespace App.Ui;", upperCode);
        Assert.Contains("public sealed partial class Dash", upperCode);
        Assert.Contains("public global::NuttX.Lvgl.LvLabel Title { get; }", upperCode);
        AssertNoWarningsOrErrors(upperComp);
    }

    [Fact]
    public void ComponentViewNameAttr_AndObjectMemberCollision_ReportDiagnostics()
    {
        const string badViewNameXml = "<component name=\"Card\"><view name=\"Bad\" /></component>";
        var (viewDiags, viewSources, _) = RunGenerator(("Card.lvgl.xml", badViewNameXml));
        Assert.Empty(viewSources);
        Assert.Contains(viewDiags, d => d.Id == "LVXML002");

        const string objMemberXml = "<screen name=\"ObjCheck\"><lv_label name=\"ToString\" /></screen>";
        var (objDiags, objSources, _) = RunGenerator(("ObjCheck.lvgl.xml", objMemberXml));
        Assert.Empty(objSources);
        Assert.Contains(objDiags, d => d.Id == "LVXML003");
    }

    [Fact]
    public void ComponentWithInvalidAttributes_AndViewNamespace_ReportLvXml002()
    {
        const string badCompXml = """
            <component name="BadComp" bg_color="#112233">
              <view width="100" />
            </component>
            """;

        var (compDiags, compSources, _) = RunGenerator(("BadComp.lvgl.xml", badCompXml));
        Assert.Empty(compSources);
        Assert.Contains(compDiags, d => d.Id == "LVXML002");

        const string badViewNsXml = """
            <component name="BadViewNs">
              <view namespace="ShouldNotBeAllowed" width="100" />
            </component>
            """;

        var (viewDiags, viewSources, _) = RunGenerator(("BadViewNs.lvgl.xml", badViewNsXml));
        Assert.Empty(viewSources);
        Assert.Contains(viewDiags, d => d.Id == "LVXML002");
    }

    [Fact]
    public void MalformedXml_ReportsLvXml001()
    {
        var (diags, sources, _) = RunGenerator(("Broken.lvgl.xml", "<screen name=\"Broken\"><lv_label></screen>"));

        Assert.Empty(sources);
        Diagnostic diag = Assert.Single(diags);
        Assert.Equal("LVXML001", diag.Id);
    }

    [Fact]
    public void ComponentWithoutView_ReportsLvXml001()
    {
        var (diags, sources, _) = RunGenerator(("EmptyComp.lvgl.xml", "<component name=\"EmptyComp\" />"));

        Assert.Empty(sources);
        Diagnostic diag = Assert.Single(diags);
        Assert.Equal("LVXML001", diag.Id);
    }

    [Fact]
    public void UnknownWidgetAndInvalidAttributes_ReportLvXml002()
    {
        const string xml = """
            <screen name="BadAttrs" bg_color="not_a_color" unknown_prop="1">
              <lv_unknown_widget />
            </screen>
            """;

        var (diags, sources, _) = RunGenerator(("BadAttrs.lvgl.xml", xml));

        Assert.Empty(sources);
        Assert.Equal(3, diags.Length);
        Assert.All(diags, d => Assert.Equal("LVXML002", d.Id));
    }

    [Fact]
    public void InvalidDuplicateClassNameOrEmptyWidgetNames_ReportLvXml003()
    {
        const string dupXml = """
            <screen name="DupView">
              <lv_label name="Item" />
              <lv_button name="Item" />
            </screen>
            """;
        var (dupDiags, dupSources, _) = RunGenerator(("DupView.lvgl.xml", dupXml));
        Assert.Empty(dupSources);
        Assert.Contains(dupDiags, d => d.Id == "LVXML003");

        const string sameAsClassXml = """
            <screen name="MyPanel">
              <lv_label name="MyPanel" />
            </screen>
            """;
        var (sameDiags, sameSources, _) = RunGenerator(("MyPanel.lvgl.xml", sameAsClassXml));
        Assert.Empty(sameSources);
        Assert.Contains(sameDiags, d => d.Id == "LVXML003");

        const string emptyNameXml = """
            <screen name="EmptyWidgetName">
              <lv_label name="   " />
            </screen>
            """;
        var (emptyDiags, emptySources, _) = RunGenerator(("EmptyWidgetName.lvgl.xml", emptyNameXml));
        Assert.Empty(emptySources);
        Assert.Contains(emptyDiags, d => d.Id == "LVXML003");

        const string badClassXml = "<screen name=\"123Invalid\" />";
        var (badDiags, badSources, _) = RunGenerator(("Bad.lvgl.xml", badClassXml));
        Assert.Empty(badSources);
        Assert.Contains(badDiags, d => d.Id == "LVXML003");
    }

    [Fact]
    public void NonLvglXmlFile_IsIgnoredWithoutDiagnostics()
    {
        var (diags, sources, _) = RunGenerator(("app.config.xml", "<configuration><appSettings /></configuration>"));

        Assert.Empty(diags);
        Assert.Empty(sources);
    }
}
