using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Text;

namespace NuttX.Lvgl.XmlGen
{
    internal readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>
        where T : IEquatable<T>
    {
        private readonly ImmutableArray<T> _items;

        public EquatableArray(ImmutableArray<T> items)
        {
            _items = items.IsDefault ? ImmutableArray<T>.Empty : items;
        }

        public static EquatableArray<T> Empty => new EquatableArray<T>(ImmutableArray<T>.Empty);

        public ImmutableArray<T> Items => _items.IsDefault ? ImmutableArray<T>.Empty : _items;

        public int Length => Items.Length;

        public bool Equals(EquatableArray<T> other)
        {
            ImmutableArray<T> a = Items;
            ImmutableArray<T> b = other.Items;
            if (a.Length != b.Length)
            {
                return false;
            }

            for (int i = 0; i < a.Length; i++)
            {
                if (!a[i].Equals(b[i]))
                {
                    return false;
                }
            }

            return true;
        }

        public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                foreach (T item in Items)
                {
                    hash = (hash * 31) + item.GetHashCode();
                }

                return hash;
            }
        }
    }

    internal sealed class DiagnosticInfo : IEquatable<DiagnosticInfo>
    {
        public DiagnosticDescriptor Descriptor { get; }
        public string FilePath { get; }
        public string Message { get; }
        public int Line { get; }
        public int Column { get; }

        public DiagnosticInfo(DiagnosticDescriptor descriptor, string filePath, string message, int line = 0, int column = 0)
        {
            Descriptor = descriptor;
            FilePath = filePath;
            Message = message;
            Line = line;
            Column = column;
        }

        public Diagnostic ToDiagnostic()
        {
            Location location;
            if (Line > 0)
            {
                int zeroLine = Line - 1;
                int zeroCol = Column > 0 ? Column - 1 : 0;
                var pos = new LinePosition(zeroLine, zeroCol);
                location = Location.Create(FilePath, default, new LinePositionSpan(pos, pos));
            }
            else
            {
                location = Location.Create(FilePath, default, default);
            }

            return Diagnostic.Create(Descriptor, location, Path.GetFileName(FilePath), Message);
        }

        public bool Equals(DiagnosticInfo? other)
        {
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (other is null)
            {
                return false;
            }

            return string.Equals(Descriptor.Id, other.Descriptor.Id, StringComparison.Ordinal)
                && string.Equals(FilePath, other.FilePath, StringComparison.Ordinal)
                && string.Equals(Message, other.Message, StringComparison.Ordinal)
                && Line == other.Line
                && Column == other.Column;
        }

        public override bool Equals(object? obj) => Equals(obj as DiagnosticInfo);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = StringComparer.Ordinal.GetHashCode(Descriptor.Id);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(FilePath);
                hash = (hash * 31) + StringComparer.Ordinal.GetHashCode(Message);
                hash = (hash * 31) + Line;
                hash = (hash * 31) + Column;
                return hash;
            }
        }
    }

    internal sealed class ParseResult : IEquatable<ParseResult>
    {
        public string? HintName { get; }
        public string? GeneratedSource { get; }
        public EquatableArray<DiagnosticInfo> Diagnostics { get; }

        public ParseResult(string? hintName, string? generatedSource, EquatableArray<DiagnosticInfo> diagnostics)
        {
            HintName = hintName;
            GeneratedSource = generatedSource;
            Diagnostics = diagnostics;
        }

        public static ParseResult Empty { get; } = new ParseResult(null, null, EquatableArray<DiagnosticInfo>.Empty);

        public bool Equals(ParseResult? other)
        {
            if (ReferenceEquals(this, other))
            {
                return true;
            }

            if (other is null)
            {
                return false;
            }

            return string.Equals(HintName, other.HintName, StringComparison.Ordinal)
                && string.Equals(GeneratedSource, other.GeneratedSource, StringComparison.Ordinal)
                && Diagnostics.Equals(other.Diagnostics);
        }

        public override bool Equals(object? obj) => Equals(obj as ParseResult);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = HintName != null ? StringComparer.Ordinal.GetHashCode(HintName) : 0;
                hash = (hash * 31) + (GeneratedSource != null ? StringComparer.Ordinal.GetHashCode(GeneratedSource) : 0);
                hash = (hash * 31) + Diagnostics.GetHashCode();
                return hash;
            }
        }
    }

    internal enum WidgetKind
    {
        Obj,
        Label,
        Button,
        Slider,
        Bar,
        Switch,
        Checkbox,
        Arc,
        Textarea,
        Dropdown,
        Roller,
        Spinner,
    }

    internal static class LvglXmlParser
    {
        private const string DefaultNamespace = "Lvgl.Generated";

        private sealed class DeferredAttrs
        {
            public string? AlignEnum;
            public int? X;
            public int? Y;
            public int? MinValue;
            public int? MaxValue;
            public int? Value;
            public bool HasRangeOrValue;
        }

        public static ParseResult ParseAndGenerate(string filePath, string xmlContent, bool isExplicitLvglExtension)
        {
            var diagnostics = ImmutableArray.CreateBuilder<DiagnosticInfo>();
            XDocument doc;
            try
            {
                doc = XDocument.Parse(xmlContent, LoadOptions.SetLineInfo);
            }
            catch (XmlException ex)
            {
                if (isExplicitLvglExtension)
                {
                    diagnostics.Add(new DiagnosticInfo(
                        Diagnostics.InvalidXml,
                        filePath,
                        ex.Message,
                        ex.LineNumber,
                        ex.LinePosition));
                }

                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            XElement? root = doc.Root;
            if (root == null)
            {
                if (isExplicitLvglExtension)
                {
                    diagnostics.Add(new DiagnosticInfo(
                        Diagnostics.InvalidXml,
                        filePath,
                        "XML document has no root element."));
                }

                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            string rootTag = root.Name.LocalName.ToLowerInvariant();
            if (rootTag != "screen" && rootTag != "component")
            {
                if (isExplicitLvglExtension)
                {
                    AddDiag(diagnostics, Diagnostics.InvalidXml, filePath, root,
                        $"Unsupported root element '<{root.Name.LocalName}>'. Expected '<screen>' or '<component>'.");
                }

                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            if (!TryFindAttributeIgnoreCase(root, "name", filePath, diagnostics, out XAttribute? rootNameAttr))
            {
                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            string className = rootNameAttr != null ? rootNameAttr.Value.Trim() : DeriveNameFromPath(filePath);
            if (!IsValidTypeName(className))
            {
                AddDiag(diagnostics, Diagnostics.InvalidIdentifier, filePath, root,
                    $"Class name '{className}' is not a valid C# type identifier.");
                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            if (!TryFindAttributeIgnoreCase(root, "namespace", filePath, diagnostics, out XAttribute? rootNsAttr))
            {
                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            string ns = rootNsAttr != null ? rootNsAttr.Value.Trim() : DefaultNamespace;
            if (!IsValidNamespace(ns))
            {
                AddDiag(diagnostics, Diagnostics.InvalidIdentifier, filePath, root,
                    $"Namespace '{ns}' is not a valid C# namespace.");
                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            XElement viewElement;
            bool viewAllowName;
            bool viewAllowNamespace;
            if (rootTag == "component")
            {
                if (!TryResolveComponentView(filePath, root, diagnostics, out XElement? resolvedView))
                {
                    return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
                }

                viewElement = resolvedView!;
                viewAllowName = false;
                viewAllowNamespace = false;
            }
            else
            {
                viewElement = root;
                viewAllowName = true;
                viewAllowNamespace = true;
            }

            var namedMembers = new List<(string TypeName, string PropName)>();
            var usedNames = new HashSet<string>(StringComparer.Ordinal)
            {
                "Root",
                className,
                "Equals",
                "GetHashCode",
                "GetType",
                "ToString",
                "ReferenceEquals",
                "MemberwiseClone",
                "Finalize",
            };
            var body = new StringBuilder();
            int localCounter = 0;

            body.AppendLine("        this.Root = global::NuttX.Lvgl.LvObj.Create(parent);");
            EmitAttributes(
                filePath,
                viewElement,
                WidgetKind.Obj,
                "this.Root",
                allowNameAttr: viewAllowName,
                allowNamespaceAttr: viewAllowNamespace,
                diagnostics,
                body);

            foreach (XElement child in viewElement.Elements())
            {
                EmitWidgetTree(
                    filePath,
                    child,
                    parentExpr: "this.Root",
                    ref localCounter,
                    namedMembers,
                    usedNames,
                    diagnostics,
                    body);
            }

            if (diagnostics.Count > 0)
            {
                return new ParseResult(null, null, new EquatableArray<DiagnosticInfo>(diagnostics.ToImmutable()));
            }

            string source = BuildClassSource(ns, className, namedMembers, body);
            string hintName = $"{ns}.{className}.{ComputeShortPathHash(filePath)}.g.cs";
            return new ParseResult(hintName, source, EquatableArray<DiagnosticInfo>.Empty);
        }

        private static bool TryResolveComponentView(
            string filePath,
            XElement componentRoot,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            out XElement? view)
        {
            view = null;
            bool hasAttrError = false;

            foreach (XAttribute attr in componentRoot.Attributes())
            {
                if (attr.IsNamespaceDeclaration)
                {
                    continue;
                }

                string key = attr.Name.LocalName.ToLowerInvariant();
                if (key != "name" && key != "namespace")
                {
                    AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, componentRoot,
                        $"Unknown attribute '{attr.Name.LocalName}' on '<component>'. Only 'name' and 'namespace' are allowed.");
                    hasAttrError = true;
                }
            }

            foreach (XElement child in componentRoot.Elements())
            {
                if (child.Name.LocalName.Equals("view", StringComparison.OrdinalIgnoreCase))
                {
                    if (view != null)
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidXml, filePath, child,
                            "A '<component>' may contain only one '<view>' root element.");
                        return false;
                    }

                    view = child;
                }
                else
                {
                    AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, child,
                        $"Unexpected element '<{child.Name.LocalName}>' inside '<component>'. Expected '<view>'.");
                    return false;
                }
            }

            if (view == null)
            {
                AddDiag(diagnostics, Diagnostics.InvalidXml, filePath, componentRoot,
                    "A '<component>' element must contain a '<view>' child element.");
                return false;
            }

            return !hasAttrError;
        }

        private static string BuildClassSource(
            string ns,
            string className,
            List<(string TypeName, string PropName)> namedMembers,
            StringBuilder body)
        {
            var sb = new StringBuilder();
            sb.AppendLine("// <auto-generated/>");
            sb.AppendLine("#nullable enable");
            sb.AppendLine("#pragma warning disable CS8981");
            sb.AppendLine();
            sb.Append("namespace ").Append(ns).AppendLine(";");
            sb.AppendLine();
            sb.Append("public sealed partial class ").AppendLine(className);
            sb.AppendLine("{");
            sb.AppendLine("    public global::NuttX.Lvgl.LvObj Root { get; }");

            foreach (var (typeName, propName) in namedMembers)
            {
                sb.Append("    public ").Append(typeName).Append(' ').Append(propName).AppendLine(" { get; }");
            }

            sb.AppendLine();
            sb.Append("    public ").Append(className).AppendLine("(global::NuttX.Lvgl.LvObj parent)");
            sb.AppendLine("    {");
            sb.Append(body);
            sb.AppendLine("    }");
            sb.AppendLine("}");
            return sb.ToString();
        }

        private static void EmitWidgetTree(
            string filePath,
            XElement element,
            string parentExpr,
            ref int localCounter,
            List<(string TypeName, string PropName)> namedMembers,
            HashSet<string> usedNames,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            StringBuilder body)
        {
            if (!TryMapWidget(element.Name.LocalName, out WidgetKind kind, out string typeName, out string createExpr))
            {
                AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                    $"Unknown LVGL widget element '<{element.Name.LocalName}>'.");
                return;
            }

            if (!TryFindAttributeIgnoreCase(element, "name", filePath, diagnostics, out XAttribute? nameAttrNode))
            {
                return;
            }

            string varExpr;
            if (nameAttrNode != null)
            {
                string propName = nameAttrNode.Value.Trim();
                if (!IsValidCSharpIdentifier(propName))
                {
                    AddDiag(diagnostics, Diagnostics.InvalidIdentifier, filePath, element,
                        $"Widget name '{propName}' is not a valid C# identifier.");
                    return;
                }

                if (!usedNames.Add(propName))
                {
                    AddDiag(diagnostics, Diagnostics.InvalidIdentifier, filePath, element,
                        $"Duplicate or reserved widget name '{propName}' in the same view.");
                    return;
                }

                namedMembers.Add((typeName, propName));
                varExpr = $"this.{propName}";
                body.Append("        ").Append(varExpr).Append(" = ").Append(createExpr).Append('(').Append(parentExpr).AppendLine(");");
            }
            else
            {
                localCounter++;
                varExpr = $"_w{localCounter}";
                body.Append("        var ").Append(varExpr).Append(" = ").Append(createExpr).Append('(').Append(parentExpr).AppendLine(");");
            }

            EmitAttributes(filePath, element, kind, varExpr, allowNameAttr: true, allowNamespaceAttr: false, diagnostics, body);

            string childParentExpr = kind == WidgetKind.Obj ? varExpr : $"{varExpr}.Obj";
            foreach (XElement child in element.Elements())
            {
                EmitWidgetTree(filePath, child, childParentExpr, ref localCounter, namedMembers, usedNames, diagnostics, body);
            }
        }

        private static void EmitAttributes(
            string filePath,
            XElement element,
            WidgetKind kind,
            string varExpr,
            bool allowNameAttr,
            bool allowNamespaceAttr,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            StringBuilder body)
        {
            string objExpr = kind == WidgetKind.Obj ? varExpr : $"{varExpr}.Obj";
            var deferred = new DeferredAttrs();
            var seenKeys = new HashSet<string>(StringComparer.Ordinal);

            foreach (XAttribute attr in element.Attributes())
            {
                if (attr.IsNamespaceDeclaration)
                {
                    continue;
                }

                string key = attr.Name.LocalName.ToLowerInvariant();
                if (!seenKeys.Add(key))
                {
                    AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                        $"Duplicate attribute '{attr.Name.LocalName}' on '<{element.Name.LocalName}>'.");
                    continue;
                }

                if ((allowNameAttr && key == "name") || (allowNamespaceAttr && key == "namespace"))
                {
                    continue;
                }

                string val = attr.Value;
                if (TryHandleDeferredAttribute(filePath, element, key, val, deferred, diagnostics))
                {
                    continue;
                }

                if (TryEmitStyleAttribute(filePath, element, objExpr, key, val, diagnostics, body))
                {
                    continue;
                }

                if (TryEmitWidgetAttribute(filePath, element, kind, varExpr, objExpr, key, val, diagnostics, body))
                {
                    continue;
                }

                AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                    $"Unknown attribute '{attr.Name.LocalName}' on '<{element.Name.LocalName}>'.");
            }

            EmitPositionAndAlign(objExpr, deferred, body);
            EmitRangeAndValue(filePath, element, kind, varExpr, deferred, diagnostics, body);
        }

        private static bool TryHandleDeferredAttribute(
            string filePath,
            XElement element,
            string key,
            string val,
            DeferredAttrs deferred,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics)
        {
            switch (key)
            {
                case "x":
                    if (TryParseInt(val, out int x))
                    {
                        deferred.X = x;
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid x value '{val}'.");
                    }
                    return true;

                case "y":
                    if (TryParseInt(val, out int y))
                    {
                        deferred.Y = y;
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid y value '{val}'.");
                    }
                    return true;

                case "align":
                    if (TryParseAlign(val, out string alignEnum))
                    {
                        deferred.AlignEnum = alignEnum;
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid align value '{val}'.");
                    }
                    return true;

                case "min_value":
                    deferred.HasRangeOrValue = true;
                    if (TryParseInt(val, out int minVal))
                    {
                        deferred.MinValue = minVal;
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid min_value '{val}'.");
                    }
                    return true;

                case "max_value":
                    deferred.HasRangeOrValue = true;
                    if (TryParseInt(val, out int maxVal))
                    {
                        deferred.MaxValue = maxVal;
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid max_value '{val}'.");
                    }
                    return true;

                case "value":
                    deferred.HasRangeOrValue = true;
                    if (TryParseInt(val, out int parsedVal))
                    {
                        deferred.Value = parsedVal;
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid value '{val}'.");
                    }
                    return true;

                default:
                    return false;
            }
        }

        private static bool TryEmitStyleAttribute(
            string filePath,
            XElement element,
            string objExpr,
            string key,
            string val,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            StringBuilder body)
        {
            switch (key)
            {
                case "width":
                    EmitCoordCall(filePath, element, objExpr, "SetWidth", "width", val, diagnostics, body);
                    return true;
                case "height":
                    EmitCoordCall(filePath, element, objExpr, "SetHeight", "height", val, diagnostics, body);
                    return true;
                case "bg_color":
                    EmitColorCall(filePath, element, objExpr, "SetStyleBgColor", "bg_color", val, diagnostics, body);
                    return true;
                case "text_color":
                    EmitColorCall(filePath, element, objExpr, "SetStyleTextColor", "text_color", val, diagnostics, body);
                    return true;
                case "border_color":
                    EmitColorCall(filePath, element, objExpr, "SetStyleBorderColor", "border_color", val, diagnostics, body);
                    return true;
                case "radius":
                    EmitIntCall(filePath, element, objExpr, "SetStyleRadius", "radius", val, diagnostics, body);
                    return true;
                case "pad_all":
                    EmitIntCall(filePath, element, objExpr, "SetStylePadAll", "pad_all", val, diagnostics, body);
                    return true;
                case "pad_row":
                    EmitIntCall(filePath, element, objExpr, "SetStylePadRow", "pad_row", val, diagnostics, body);
                    return true;
                case "pad_column":
                    EmitIntCall(filePath, element, objExpr, "SetStylePadColumn", "pad_column", val, diagnostics, body);
                    return true;
                case "border_width":
                    EmitIntCall(filePath, element, objExpr, "SetStyleBorderWidth", "border_width", val, diagnostics, body);
                    return true;
                case "bg_opa":
                    if (TryParseOpa(val, out byte opaVal))
                    {
                        body.Append("        ").Append(objExpr).Append(".SetStyleBgOpa((byte)")
                            .Append(opaVal.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid bg_opa value '{val}'.");
                    }
                    return true;
                case "font_size":
                    if (uint.TryParse(val.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out uint fontSize) && fontSize > 0)
                    {
                        body.Append("        ").Append(objExpr).Append(".SetStyleTextFontSize(")
                            .Append(fontSize.ToString(CultureInfo.InvariantCulture)).AppendLine("u);");
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid font_size value '{val}'.");
                    }
                    return true;
                case "flex_flow":
                    if (TryParseFlexFlow(val, out string flexEnum))
                    {
                        body.Append("        ").Append(objExpr).Append(".SetFlexFlow(global::NuttX.Lvgl.LvFlexFlow.")
                            .Append(flexEnum).AppendLine(");");
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid flex_flow value '{val}'.");
                    }
                    return true;
                default:
                    return false;
            }
        }

        private static bool TryEmitWidgetAttribute(
            string filePath,
            XElement element,
            WidgetKind kind,
            string varExpr,
            string objExpr,
            string key,
            string val,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            StringBuilder body)
        {
            switch (key)
            {
                case "text":
                    if (kind == WidgetKind.Label || kind == WidgetKind.Checkbox || kind == WidgetKind.Textarea)
                    {
                        body.Append("        ").Append(varExpr).Append(".SetText(")
                            .Append(EscapeCSharpString(UnescapeXmlText(val))).AppendLine(");");
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                            $"Attribute 'text' is not supported on '<{element.Name.LocalName}>'.");
                    }
                    return true;

                case "placeholder_text":
                    if (kind == WidgetKind.Textarea)
                    {
                        body.Append("        ").Append(varExpr).Append(".SetPlaceholderText(")
                            .Append(EscapeCSharpString(UnescapeXmlText(val))).AppendLine(");");
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                            "Attribute 'placeholder_text' is only supported on '<lv_textarea>'.");
                    }
                    return true;

                case "options":
                    if (kind == WidgetKind.Dropdown || kind == WidgetKind.Roller)
                    {
                        body.Append("        ").Append(varExpr).Append(".SetOptions(")
                            .Append(EscapeCSharpString(UnescapeXmlText(val))).AppendLine(");");
                    }
                    else
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                            "Attribute 'options' is only supported on '<lv_dropdown>' and '<lv_roller>'.");
                    }
                    return true;

                case "checked":
                    if (!TryParseBool(val, out bool isChecked))
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                            $"Invalid checked value '{val}'. Expected 'true' or 'false'.");
                    }
                    else if (kind == WidgetKind.Switch || kind == WidgetKind.Checkbox)
                    {
                        body.Append("        ").Append(varExpr).Append(".SetChecked(")
                            .Append(isChecked ? "true" : "false").AppendLine(");");
                    }
                    else
                    {
                        body.Append("        ").Append(objExpr)
                            .Append(isChecked
                                ? ".AddState(global::NuttX.Lvgl.LvState.Checked);"
                                : ".RemoveState(global::NuttX.Lvgl.LvState.Checked);")
                            .AppendLine();
                    }
                    return true;

                default:
                    return false;
            }
        }

        private static void EmitPositionAndAlign(string objExpr, DeferredAttrs deferred, StringBuilder body)
        {
            if (deferred.AlignEnum != null)
            {
                int ox = deferred.X ?? 0;
                int oy = deferred.Y ?? 0;
                body.Append("        ").Append(objExpr).Append(".Align(global::NuttX.Lvgl.LvAlign.").Append(deferred.AlignEnum)
                    .Append(", ").Append(ox.ToString(CultureInfo.InvariantCulture))
                    .Append(", ").Append(oy.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
                return;
            }

            if (deferred.X.HasValue && deferred.Y.HasValue)
            {
                body.Append("        ").Append(objExpr).Append(".SetPos(")
                    .Append(deferred.X.Value.ToString(CultureInfo.InvariantCulture)).Append(", ")
                    .Append(deferred.Y.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
            else if (deferred.X.HasValue)
            {
                body.Append("        ").Append(objExpr).Append(".SetX(")
                    .Append(deferred.X.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
            else if (deferred.Y.HasValue)
            {
                body.Append("        ").Append(objExpr).Append(".SetY(")
                    .Append(deferred.Y.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
        }

        private static void EmitRangeAndValue(
            string filePath,
            XElement element,
            WidgetKind kind,
            string varExpr,
            DeferredAttrs deferred,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            StringBuilder body)
        {
            if (!deferred.HasRangeOrValue)
            {
                return;
            }

            bool supportsRange = kind == WidgetKind.Slider || kind == WidgetKind.Bar || kind == WidgetKind.Arc;
            if (!supportsRange)
            {
                AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                    $"Attributes 'min_value', 'max_value', and 'value' are not supported on '<{element.Name.LocalName}>'.");
                return;
            }

            if (deferred.MinValue.HasValue && deferred.MaxValue.HasValue)
            {
                body.Append("        ").Append(varExpr).Append(".SetRange(")
                    .Append(deferred.MinValue.Value.ToString(CultureInfo.InvariantCulture)).Append(", ")
                    .Append(deferred.MaxValue.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
            else if (deferred.MinValue.HasValue)
            {
                body.Append("        ").Append(varExpr).Append(".SetMinValue(")
                    .Append(deferred.MinValue.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
            else if (deferred.MaxValue.HasValue)
            {
                body.Append("        ").Append(varExpr).Append(".SetMaxValue(")
                    .Append(deferred.MaxValue.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }

            if (deferred.Value.HasValue)
            {
                body.Append("        ").Append(varExpr).Append(".SetValue(")
                    .Append(deferred.Value.Value.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
        }

        private static void EmitCoordCall(
            string filePath, XElement element, string objExpr, string method, string attrName, string val,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics, StringBuilder body)
        {
            if (TryParseCoord(val, out string expr))
            {
                body.Append("        ").Append(objExpr).Append('.').Append(method).Append('(').Append(expr).AppendLine(");");
            }
            else
            {
                AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid {attrName} value '{val}'.");
            }
        }

        private static void EmitColorCall(
            string filePath, XElement element, string objExpr, string method, string attrName, string val,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics, StringBuilder body)
        {
            if (TryParseHexColor(val, out uint hex))
            {
                body.Append("        ").Append(objExpr).Append('.').Append(method).Append("(0x")
                    .Append(hex.ToString("X6", CultureInfo.InvariantCulture)).AppendLine("u);");
            }
            else
            {
                AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                    $"Invalid {attrName} value '{val}'. Expected #RRGGBB or 0xRRGGBB.");
            }
        }

        private static void EmitIntCall(
            string filePath, XElement element, string objExpr, string method, string attrName, string val,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics, StringBuilder body)
        {
            if (TryParseInt(val, out int parsed))
            {
                body.Append("        ").Append(objExpr).Append('.').Append(method).Append('(')
                    .Append(parsed.ToString(CultureInfo.InvariantCulture)).AppendLine(");");
            }
            else
            {
                AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element, $"Invalid {attrName} value '{val}'.");
            }
        }

        private static bool TryMapWidget(string tagName, out WidgetKind kind, out string typeName, out string createExpr)
        {
            const string Prefix = "global::NuttX.Lvgl.";
            switch (tagName.ToLowerInvariant())
            {
                case "lv_obj":
                case "view":
                    kind = WidgetKind.Obj; typeName = Prefix + "LvObj"; createExpr = Prefix + "LvObj.Create"; return true;
                case "lv_label":
                    kind = WidgetKind.Label; typeName = Prefix + "LvLabel"; createExpr = Prefix + "LvLabel.Create"; return true;
                case "lv_button":
                case "lv_btn":
                    kind = WidgetKind.Button; typeName = Prefix + "LvButton"; createExpr = Prefix + "LvButton.Create"; return true;
                case "lv_slider":
                    kind = WidgetKind.Slider; typeName = Prefix + "LvSlider"; createExpr = Prefix + "LvSlider.Create"; return true;
                case "lv_bar":
                    kind = WidgetKind.Bar; typeName = Prefix + "LvBar"; createExpr = Prefix + "LvBar.Create"; return true;
                case "lv_switch":
                    kind = WidgetKind.Switch; typeName = Prefix + "LvSwitch"; createExpr = Prefix + "LvSwitch.Create"; return true;
                case "lv_checkbox":
                    kind = WidgetKind.Checkbox; typeName = Prefix + "LvCheckbox"; createExpr = Prefix + "LvCheckbox.Create"; return true;
                case "lv_arc":
                    kind = WidgetKind.Arc; typeName = Prefix + "LvArc"; createExpr = Prefix + "LvArc.Create"; return true;
                case "lv_textarea":
                    kind = WidgetKind.Textarea; typeName = Prefix + "LvTextarea"; createExpr = Prefix + "LvTextarea.Create"; return true;
                case "lv_dropdown":
                    kind = WidgetKind.Dropdown; typeName = Prefix + "LvDropdown"; createExpr = Prefix + "LvDropdown.Create"; return true;
                case "lv_roller":
                    kind = WidgetKind.Roller; typeName = Prefix + "LvRoller"; createExpr = Prefix + "LvRoller.Create"; return true;
                case "lv_spinner":
                    kind = WidgetKind.Spinner; typeName = Prefix + "LvSpinner"; createExpr = Prefix + "LvSpinner.Create"; return true;
                default:
                    kind = default; typeName = string.Empty; createExpr = string.Empty; return false;
            }
        }

        private static bool TryParseCoord(string raw, out string expr)
        {
            string s = raw.Trim();
            if (s.Equals("content", StringComparison.OrdinalIgnoreCase) ||
                s.Equals("size_content", StringComparison.OrdinalIgnoreCase))
            {
                expr = "global::NuttX.Lvgl.LvCoord.Content";
                return true;
            }

            if (s.EndsWith("%", StringComparison.Ordinal))
            {
                string numPart = s.Substring(0, s.Length - 1).Trim();
                if (int.TryParse(numPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out int pct))
                {
                    expr = $"global::NuttX.Lvgl.LvCoord.Percent({pct.ToString(CultureInfo.InvariantCulture)})";
                    return true;
                }

                expr = string.Empty;
                return false;
            }

            if (int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out int px))
            {
                expr = px.ToString(CultureInfo.InvariantCulture);
                return true;
            }

            expr = string.Empty;
            return false;
        }

        private static bool TryParseInt(string raw, out int value) =>
            int.TryParse(raw.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value);

        private static bool TryParseBool(string raw, out bool value)
        {
            string s = raw.Trim();
            if (s.Equals("true", StringComparison.OrdinalIgnoreCase) || s == "1")
            {
                value = true;
                return true;
            }

            if (s.Equals("false", StringComparison.OrdinalIgnoreCase) || s == "0")
            {
                value = false;
                return true;
            }

            value = false;
            return false;
        }

        private static bool TryParseHexColor(string raw, out uint hex)
        {
            string s = raw.Trim();
            if (s.StartsWith("#", StringComparison.Ordinal))
            {
                s = s.Substring(1);
            }
            else if (s.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                s = s.Substring(2);
            }
            else
            {
                hex = 0;
                return false;
            }

            if (s.Length != 6)
            {
                hex = 0;
                return false;
            }

            return uint.TryParse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out hex);
        }

        private static bool TryParseOpa(string raw, out byte opa)
        {
            string s = raw.Trim();
            if (s.Equals("transp", StringComparison.OrdinalIgnoreCase))
            {
                opa = 0;
                return true;
            }

            if (s.Equals("cover", StringComparison.OrdinalIgnoreCase))
            {
                opa = 255;
                return true;
            }

            if (s.EndsWith("%", StringComparison.Ordinal))
            {
                string numPart = s.Substring(0, s.Length - 1).Trim();
                if (int.TryParse(numPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out int pct) &&
                    pct >= 0 && pct <= 100)
                {
                    opa = (byte)((pct * 255 + 50) / 100);
                    return true;
                }

                opa = 0;
                return false;
            }

            return byte.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out opa);
        }

        private static bool TryParseAlign(string raw, out string alignEnum)
        {
            string normalized = raw.Trim().Replace("-", "_").ToLowerInvariant();
            switch (normalized)
            {
                case "default": alignEnum = "Default"; return true;
                case "top_left": case "topleft": alignEnum = "TopLeft"; return true;
                case "top_mid": case "topmid": alignEnum = "TopMid"; return true;
                case "top_right": case "topright": alignEnum = "TopRight"; return true;
                case "bottom_left": case "bottomleft": alignEnum = "BottomLeft"; return true;
                case "bottom_mid": case "bottommid": alignEnum = "BottomMid"; return true;
                case "bottom_right": case "bottomright": alignEnum = "BottomRight"; return true;
                case "left_mid": case "leftmid": alignEnum = "LeftMid"; return true;
                case "right_mid": case "rightmid": alignEnum = "RightMid"; return true;
                case "center": alignEnum = "Center"; return true;
                case "out_top_left": case "outtopleft": alignEnum = "OutTopLeft"; return true;
                case "out_top_mid": case "outtopmid": alignEnum = "OutTopMid"; return true;
                case "out_top_right": case "outtopright": alignEnum = "OutTopRight"; return true;
                case "out_bottom_left": case "outbottomleft": alignEnum = "OutBottomLeft"; return true;
                case "out_bottom_mid": case "outbottommid": alignEnum = "OutBottomMid"; return true;
                case "out_bottom_right": case "outbottomright": alignEnum = "OutBottomRight"; return true;
                case "out_left_top": case "outlefttop": alignEnum = "OutLeftTop"; return true;
                case "out_left_mid": case "outleftmid": alignEnum = "OutLeftMid"; return true;
                case "out_left_bottom": case "outleftbottom": alignEnum = "OutLeftBottom"; return true;
                case "out_right_top": case "outrighttop": alignEnum = "OutRightTop"; return true;
                case "out_right_mid": case "outrightmid": alignEnum = "OutRightMid"; return true;
                case "out_right_bottom": case "outrightbottom": alignEnum = "OutRightBottom"; return true;
                default:
                    alignEnum = string.Empty;
                    return false;
            }
        }

        private static bool TryParseFlexFlow(string raw, out string flexEnum)
        {
            string normalized = raw.Trim().Replace("-", "_").ToLowerInvariant();
            switch (normalized)
            {
                case "row": flexEnum = "Row"; return true;
                case "column": flexEnum = "Column"; return true;
                case "row_wrap": case "rowwrap": flexEnum = "RowWrap"; return true;
                case "column_wrap": case "columnwrap": flexEnum = "ColumnWrap"; return true;
                case "row_reverse": case "rowreverse": flexEnum = "RowReverse"; return true;
                case "column_reverse": case "columnreverse": flexEnum = "ColumnReverse"; return true;
                case "row_wrap_reverse": case "rowwrapreverse": flexEnum = "RowWrapReverse"; return true;
                case "column_wrap_reverse": case "columnwrapreverse": flexEnum = "ColumnWrapReverse"; return true;
                default:
                    flexEnum = string.Empty;
                    return false;
            }
        }

        private static string DeriveNameFromPath(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            if (fileName.EndsWith(".lvgl.xml", StringComparison.OrdinalIgnoreCase))
            {
                return fileName.Substring(0, fileName.Length - ".lvgl.xml".Length);
            }

            return Path.GetFileNameWithoutExtension(fileName);
        }

        private static string ComputeShortPathHash(string filePath)
        {
            string normalized = filePath.Replace('\\', '/').ToLowerInvariant();
            uint hash = 2166136261u;
            for (int i = 0; i < normalized.Length; i++)
            {
                hash ^= normalized[i];
                hash *= 16777619u;
            }

            return hash.ToString("x8", CultureInfo.InvariantCulture);
        }

        private static bool IsValidTypeName(string name)
        {
            if (!IsValidCSharpIdentifier(name))
            {
                return false;
            }

            return name != "file"
                && name != "nint"
                && name != "nuint"
                && name != "var"
                && name != "dynamic";
        }

        private static bool IsValidCSharpIdentifier(string identifier)
        {
            if (string.IsNullOrEmpty(identifier))
            {
                return false;
            }

            if (!SyntaxFacts.IsValidIdentifier(identifier))
            {
                return false;
            }

            return SyntaxFacts.GetKeywordKind(identifier) == SyntaxKind.None;
        }

        private static bool IsValidNamespace(string ns)
        {
            if (string.IsNullOrWhiteSpace(ns))
            {
                return false;
            }

            string[] parts = ns.Split('.');
            foreach (string part in parts)
            {
                if (!IsValidCSharpIdentifier(part))
                {
                    return false;
                }
            }

            return true;
        }

        private static string UnescapeXmlText(string raw)
        {
            var sb = new StringBuilder(raw.Length);
            for (int i = 0; i < raw.Length; i++)
            {
                if (raw[i] == '\\' && i + 1 < raw.Length)
                {
                    char next = raw[i + 1];
                    if (next == 'n') { sb.Append('\n'); i++; continue; }
                    if (next == 'r') { sb.Append('\r'); i++; continue; }
                    if (next == 't') { sb.Append('\t'); i++; continue; }
                    if (next == '\\') { sb.Append('\\'); i++; continue; }
                }

                sb.Append(raw[i]);
            }

            return sb.ToString();
        }

        private static string EscapeCSharpString(string value)
        {
            var sb = new StringBuilder(value.Length + 2);
            sb.Append('"');
            foreach (char c in value)
            {
                switch (c)
                {
                    case '\\': sb.Append("\\\\"); break;
                    case '"': sb.Append("\\\""); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    case '\0': sb.Append("\\0"); break;
                    case '\u2028': sb.Append("\\u2028"); break;
                    case '\u2029': sb.Append("\\u2029"); break;
                    default:
                        if (char.IsControl(c))
                        {
                            sb.Append("\\u").Append(((int)c).ToString("X4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            sb.Append(c);
                        }
                        break;
                }
            }

            sb.Append('"');
            return sb.ToString();
        }

        private static bool TryFindAttributeIgnoreCase(
            XElement element,
            string lowerName,
            string filePath,
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            out XAttribute? found)
        {
            found = null;
            foreach (XAttribute attr in element.Attributes())
            {
                if (attr.IsNamespaceDeclaration)
                {
                    continue;
                }

                if (attr.Name.LocalName.Equals(lowerName, StringComparison.OrdinalIgnoreCase))
                {
                    if (found != null)
                    {
                        AddDiag(diagnostics, Diagnostics.InvalidElementOrAttribute, filePath, element,
                            $"Duplicate attribute '{attr.Name.LocalName}' on '<{element.Name.LocalName}>'.");
                        return false;
                    }

                    found = attr;
                }
            }

            return true;
        }

        private static void AddDiag(
            ImmutableArray<DiagnosticInfo>.Builder diagnostics,
            DiagnosticDescriptor descriptor,
            string filePath,
            XObject node,
            string message)
        {
            var info = (IXmlLineInfo)node;
            int line = info.HasLineInfo() ? info.LineNumber : 0;
            int col = info.HasLineInfo() ? info.LinePosition : 0;
            diagnostics.Add(new DiagnosticInfo(descriptor, filePath, message, line, col));
        }
    }
}
