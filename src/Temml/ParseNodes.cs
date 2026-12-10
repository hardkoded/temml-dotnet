// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

// One class per upstream parse node type. Maps to the object literals created by Parser.js, the functions
// and the environments. JavaScript reads some properties from any node; those are the virtual members
// Text, BodyList and BodyNode.

/// <summary>The base of every parse node.</summary>
internal abstract class ParseNode : ISourceLocatable
{
    /// <summary>The upstream type string.</summary>
    internal abstract string Type { get; }

    internal TemmlMode Mode { get; set; }

    public SourceLocation? Loc { get; set; }

    /// <summary>node.text, for a symbol node; otherwise null (undefined).</summary>
    internal virtual string? Text
    {
        get => null;
        set => throw new InvalidOperationException("A " + Type + " node has no text");
    }

    /// <summary>node.body when it is a list of nodes; otherwise null.</summary>
    internal virtual List<ParseNode>? BodyList => null;

    /// <summary>node.body when it is a single node; otherwise null.</summary>
    internal virtual ParseNode? BodyNode => null;
}

/// <summary>A node made from a symbol table entry. Its text is the source text of the symbol.</summary>
internal abstract class SymbolParseNode : ParseNode
{
    private string _text = string.Empty;

    internal override string? Text
    {
        get => _text;
        set => _text = value ?? "undefined";
    }
}

/// <summary>"atom": a symbol of one of the families bin, close, inner, open, punct or rel.</summary>
internal sealed class AtomParseNode : SymbolParseNode
{
    internal override string Type => "atom";

    internal string Family { get; set; } = string.Empty;

    internal bool NeedsSpacing { get; set; }
}

/// <summary>"mathord".</summary>
internal sealed class MathOrdParseNode : SymbolParseNode
{
    internal override string Type => "mathord";
}

/// <summary>"textord".</summary>
internal sealed class TextOrdParseNode : SymbolParseNode
{
    internal override string Type => "textord";
}

/// <summary>"spacing".</summary>
internal sealed class SpacingParseNode : SymbolParseNode
{
    internal override string Type => "spacing";
}

/// <summary>"accent-token".</summary>
internal sealed class AccentTokenParseNode : SymbolParseNode
{
    internal override string Type => "accent-token";
}

/// <summary>"op-token".</summary>
internal sealed class OpTokenParseNode : SymbolParseNode
{
    internal override string Type => "op-token";
}

/// <summary>A symbol whose group, added with DefineSymbol, is none of the known ones.</summary>
internal sealed class OtherSymbolParseNode(string group) : SymbolParseNode
{
    internal override string Type => group;
}

/// <summary>"ordgroup".</summary>
internal sealed class OrdGroupParseNode : ParseNode
{
    internal override string Type => "ordgroup";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    /// <summary>A group that does not affect spacing, as made by \begingroup.</summary>
    internal bool Semisimple { get; set; }

    // \stackrel, \overset and \underset set these on an ordgroup base, as they do on an op base.
    internal bool Limits { get; set; }

    internal bool AlwaysHandleSupSub { get; set; }

    internal bool ParentIsSupSub { get; set; }

    internal bool Symbol { get; set; }

    internal bool SuppressBaseShift { get; set; }
}

/// <summary>"toggle": made by the parser for \toggle ... \endtoggle. Upstream 0.14.1 registers no builder.</summary>
internal sealed class ToggleParseNode : ParseNode
{
    internal override string Type => "toggle";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal bool Semisimple { get; set; }
}

/// <summary>"internal": a command such as \relax or \def that leaves nothing in the tree.</summary>
internal sealed class InternalParseNode : ParseNode
{
    internal override string Type => "internal";
}

/// <summary>"supsub".</summary>
internal sealed class SupSubParseNode : ParseNode
{
    internal override string Type => "supsub";

    internal ParseNode? Base { get; set; }

    internal ParseNode? Sup { get; set; }

    internal ParseNode? Sub { get; set; }

    /// <summary>Set only when the base is an op or operatorname.</summary>
    internal bool IsFollowedByDelimiter { get; set; }

    /// <summary>Set by \stackrel, \overset, \underset and \bordermatrix.</summary>
    internal bool Stack { get; set; }
}

/// <summary>"multiscript": \sideset and \prescript.</summary>
internal sealed class MultiscriptParseNode : ParseNode
{
    internal override string Type => "multiscript";

    internal bool IsSideset { get; set; }

    /// <summary>The prescripts. Only Sup and Sub are used.</summary>
    internal SupSubParseNode Prescripts { get; set; } = null!;

    /// <summary>The postscripts, possibly added later by the parser. Only Sup and Sub are used.</summary>
    internal SupSubParseNode? Postscripts { get; set; }

    internal ParseNode Base { get; set; } = null!;
}

/// <summary>"op".</summary>
internal sealed class OpParseNode : ParseNode
{
    internal override string Type => "op";

    internal bool Limits { get; set; }

    internal bool AlwaysHandleSupSub { get; set; }

    internal bool SuppressBaseShift { get; set; }

    internal bool ParentIsSupSub { get; set; }

    internal bool Symbol { get; set; }

    internal bool Stack { get; set; }

    internal bool FromMathOp { get; set; }

    internal bool IsFollowedByDelimiter { get; set; }

    internal bool NeedsLeadingSpace { get; set; }

    internal string? Name { get; set; }

    internal List<ParseNode>? Body { get; set; }

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"operatorname".</summary>
internal sealed class OperatorNameParseNode : ParseNode
{
    internal override string Type => "operatorname";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal bool AlwaysHandleSupSub { get; set; }

    internal bool Limits { get; set; }

    internal bool ParentIsSupSub { get; set; }

    internal bool IsFollowedByDelimiter { get; set; }

    internal bool NeedsLeadingSpace { get; set; }
}

/// <summary>"verb".</summary>
internal sealed class VerbParseNode : ParseNode
{
    internal override string Type => "verb";

    internal string Body { get; set; } = string.Empty;

    internal bool Star { get; set; }
}

/// <summary>"accent".</summary>
internal sealed class AccentParseNode : ParseNode
{
    internal override string Type => "accent";

    internal string Label { get; set; } = string.Empty;

    internal bool IsStretchy { get; set; }

    internal ParseNode Base { get; set; } = null!;
}

/// <summary>"accentUnder".</summary>
internal sealed class AccentUnderParseNode : ParseNode
{
    internal override string Type => "accentUnder";

    internal string Label { get; set; } = string.Empty;

    internal ParseNode Base { get; set; } = null!;
}

/// <summary>"font".</summary>
internal sealed class FontParseNode : ParseNode
{
    internal override string Type => "font";

    internal string Font { get; set; } = string.Empty;

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"text".</summary>
internal sealed class TextParseNode : ParseNode
{
    internal override string Type => "text";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    /// <summary>The command, such as \textbf, or null.</summary>
    internal string? Font { get; set; }
}

/// <summary>"color".</summary>
internal sealed class ColorParseNode : ParseNode
{
    internal override string Type => "color";

    internal string Color { get; set; } = string.Empty;

    internal bool IsTextColor { get; set; }

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"infix": \over and friends. The parser rewrites it.</summary>
internal sealed class InfixParseNode : ParseNode
{
    internal override string Type => "infix";

    internal string ReplaceWith { get; set; } = string.Empty;

    internal TemmlToken? Token { get; set; }

    /// <summary>The size of \above.</summary>
    internal Measurement? BarSize { get; set; }
}

/// <summary>"size".</summary>
internal sealed class SizeParseNode : ParseNode
{
    internal override string Type => "size";

    internal Measurement Value { get; set; } = null!;

    internal bool IsBlank { get; set; }
}

/// <summary>"url".</summary>
internal sealed class UrlParseNode : ParseNode
{
    internal override string Type => "url";

    internal string Url { get; set; } = string.Empty;
}

/// <summary>"raw".</summary>
internal sealed class RawParseNode : ParseNode
{
    internal override string Type => "raw";

    internal string String { get; set; } = string.Empty;
}

/// <summary>"styling".</summary>
internal sealed class StylingParseNode : ParseNode
{
    internal override string Type => "styling";

    /// <summary>"display", "text", "script" or "scriptscript".</summary>
    internal string ScriptLevel { get; set; } = string.Empty;

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"sizing".</summary>
internal sealed class SizingParseNode : ParseNode
{
    internal override string Type => "sizing";

    internal string FuncName { get; set; } = string.Empty;

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>An entry of the column list of an array: { type: "align" } or { type: "separator" }.</summary>
internal sealed class ArrayColumn
{
    internal string Type { get; set; } = "align";

    /// <summary>"l", "c" or "r".</summary>
    internal string? Align { get; set; }

    /// <summary>"|" or ":".</summary>
    internal string? Separator { get; set; }
}

/// <summary>An entry of the tag list of an array: a boolean (automatic number or none) or a manual tag.</summary>
internal sealed class ArrayTag
{
    internal ArrayTag(bool automatic)
    {
        Automatic = automatic;
    }

    internal ArrayTag(List<ParseNode> body)
    {
        Body = body;
    }

    internal bool Automatic { get; }

    /// <summary>The parse tree of a manual tag, or null for a boolean entry.</summary>
    internal List<ParseNode>? Body { get; }

    /// <summary>Whether the upstream value is truthy.</summary>
    internal bool IsTruthy => Body is not null || Automatic;
}

/// <summary>"array".</summary>
internal sealed class ArrayParseNode : ParseNode
{
    internal override string Type => "array";

    /// <summary>The rows of cells.</summary>
    internal List<List<ParseNode>> Body { get; set; } = [];

    internal List<ArrayColumn>? Cols { get; set; }

    internal List<Measurement?>? RowGaps { get; set; }

    /// <summary>For each row, one entry per \hline, true when dashed.</summary>
    internal List<List<bool>> HLinesBeforeRow { get; set; } = [];

    internal List<string> EnvClasses { get; set; } = [];

    internal bool? AutoTag { get; set; }

    internal string? ScriptLevel { get; set; }

    internal List<ArrayTag>? Tags { get; set; }

    /// <summary>One label per row. The builder removes entries, as upstream's shift() does.</summary>
    internal List<string> Labels { get; set; } = [];

    internal bool Leqno { get; set; }

    internal double? Arraystretch { get; set; }

    internal Measurement? Arraycolsep { get; set; }

    /// <summary>Read by parseTree; nothing in upstream 0.14.1 sets it.</summary>
    internal bool AddEqnNum { get; set; }
}

/// <summary>"cr".</summary>
internal sealed class CrParseNode : ParseNode
{
    internal override string Type => "cr";

    internal bool NewLine { get; set; }

    internal Measurement? Size { get; set; }
}

/// <summary>"delimiter": a wrapped pair of delimiters, without \left and \right.</summary>
internal sealed class DelimiterParseNode : ParseNode
{
    internal override string Type => "delimiter";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal string Left { get; set; } = string.Empty;

    internal string Right { get; set; } = string.Empty;

    /// <summary>The size of a sized left delimiter, e.g. \big(a). 0 when it has none.</summary>
    internal int LeftSize { get; set; }

    /// <summary>The size of a sized right delimiter. 0 when it has none.</summary>
    internal int RightSize { get; set; }
}

/// <summary>"delimsizing".</summary>
internal sealed class DelimSizingParseNode : ParseNode
{
    internal override string Type => "delimsizing";

    internal int Size { get; set; }

    internal string Mclass { get; set; } = string.Empty;

    internal string Delim { get; set; } = string.Empty;
}

/// <summary>"leftright".</summary>
internal sealed class LeftRightParseNode : ParseNode
{
    internal override string Type => "leftright";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal string Left { get; set; } = string.Empty;

    internal string Right { get; set; } = string.Empty;

    internal string? RightColor { get; set; }

    internal bool IsStretchy { get; set; }
}

/// <summary>"leftright-right".</summary>
internal sealed class LeftRightRightParseNode : ParseNode
{
    internal override string Type => "leftright-right";

    internal string Delim { get; set; } = string.Empty;
}

/// <summary>"middle".</summary>
internal sealed class MiddleParseNode : ParseNode
{
    internal override string Type => "middle";

    internal string Delim { get; set; } = string.Empty;
}

/// <summary>"genfrac".</summary>
internal sealed class GenfracParseNode : ParseNode
{
    internal override string Type => "genfrac";

    internal bool Continued { get; set; }

    internal ParseNode Numer { get; set; } = null!;

    internal ParseNode Denom { get; set; } = null!;

    internal bool HasBarLine { get; set; }

    internal string? LeftDelim { get; set; }

    internal string? RightDelim { get; set; }

    /// <summary>"auto" or a style name; null where \genfrac got an out of range number.</summary>
    internal string? ScriptLevel { get; set; }

    internal Measurement? BarSize { get; set; }
}

/// <summary>"mclass".</summary>
internal sealed class MclassParseNode : ParseNode
{
    internal override string Type => "mclass";

    internal string Mclass { get; set; } = string.Empty;

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal bool IsCharacterBox { get; set; }

    internal bool MustPromote { get; set; }
}

/// <summary>"not".</summary>
internal sealed class NotParseNode : ParseNode
{
    internal override string Type => "not";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal bool IsCharacterBox { get; set; }
}

/// <summary>"lap".</summary>
internal sealed class LapParseNode : ParseNode
{
    internal override string Type => "lap";

    /// <summary>"llap", "rlap" or "clap".</summary>
    internal string Alignment { get; set; } = string.Empty;

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"phantom".</summary>
internal sealed class PhantomParseNode : ParseNode
{
    internal override string Type => "phantom";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"hphantom".</summary>
internal sealed class HPhantomParseNode : ParseNode
{
    internal override string Type => "hphantom";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"vphantom".</summary>
internal sealed class VPhantomParseNode : ParseNode
{
    internal override string Type => "vphantom";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"smash".</summary>
internal sealed class SmashParseNode : ParseNode
{
    internal override string Type => "smash";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;

    internal bool SmashHeight { get; set; }

    internal bool SmashDepth { get; set; }
}

/// <summary>"sqrt".</summary>
internal sealed class SqrtParseNode : ParseNode
{
    internal override string Type => "sqrt";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;

    internal ParseNode? Index { get; set; }
}

/// <summary>"rule".</summary>
internal sealed class RuleParseNode : ParseNode
{
    internal override string Type => "rule";

    internal Measurement? Shift { get; set; }

    internal Measurement Width { get; set; } = null!;

    internal Measurement Height { get; set; } = null!;
}

/// <summary>"raise".</summary>
internal sealed class RaiseParseNode : ParseNode
{
    internal override string Type => "raise";

    internal Measurement Dy { get; set; } = null!;

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"kern".</summary>
internal sealed class KernParseNode : ParseNode
{
    internal override string Type => "kern";

    internal Measurement Dimension { get; set; } = null!;
}

/// <summary>"includegraphics".</summary>
internal sealed class IncludeGraphicsParseNode : ParseNode
{
    internal override string Type => "includegraphics";

    internal string Alt { get; set; } = string.Empty;

    internal Measurement Width { get; set; } = null!;

    internal Measurement Height { get; set; } = null!;

    internal Measurement Totalheight { get; set; } = null!;

    internal string Src { get; set; } = string.Empty;
}

/// <summary>"html": \class, \id, \style and \data.</summary>
internal sealed class HtmlParseNode : ParseNode
{
    internal override string Type => "html";

    internal DomPropertyMap Attributes { get; set; } = new();

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"label".</summary>
internal sealed class LabelParseNode : ParseNode
{
    internal override string Type => "label";

    internal string String { get; set; } = string.Empty;
}

/// <summary>"ref".</summary>
internal sealed class RefParseNode : ParseNode
{
    internal override string Type => "ref";

    internal string FuncName { get; set; } = string.Empty;

    internal string String { get; set; } = string.Empty;
}

/// <summary>"enclose".</summary>
internal sealed class EncloseParseNode : ParseNode
{
    internal override string Type => "enclose";

    internal string Label { get; set; } = string.Empty;

    internal string? BackgroundColor { get; set; }

    internal string? BorderColor { get; set; }

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"envTag": \env@tag.</summary>
internal sealed class EnvTagParseNode : ParseNode
{
    internal override string Type => "envTag";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"noTag": \env@notag.</summary>
internal sealed class NoTagParseNode : ParseNode
{
    internal override string Type => "noTag";
}

/// <summary>"tag": made by parseTree to wrap the tree of a tagged equation.</summary>
internal sealed class TagParseNode : ParseNode
{
    internal override string Type => "tag";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;

    internal List<ParseNode> Tag { get; set; } = [];
}

/// <summary>"environment": \end{name}.</summary>
internal sealed class EnvironmentParseNode : ParseNode
{
    internal override string Type => "environment";

    internal string Name { get; set; } = string.Empty;

    internal ParseNode NameGroup { get; set; } = null!;
}

/// <summary>"hbox".</summary>
internal sealed class HBoxParseNode : ParseNode
{
    internal override string Type => "hbox";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"horizBracket".</summary>
internal sealed class HorizBracketParseNode : ParseNode
{
    internal override string Type => "horizBracket";

    internal string Label { get; set; } = string.Empty;

    internal bool IsOver { get; set; }

    internal ParseNode Base { get; set; } = null!;
}

/// <summary>"xArrow".</summary>
internal sealed class XArrowParseNode : ParseNode
{
    internal override string Type => "xArrow";

    internal string Name { get; set; } = string.Empty;

    /// <summary>Null for \\cdlongequal, which the CD environment calls without arguments.</summary>
    internal ParseNode? Body { get; set; }

    internal override ParseNode? BodyNode => Body;

    internal ParseNode? Below { get; set; }
}

/// <summary>"stackedArrow".</summary>
internal sealed class StackedArrowParseNode : ParseNode
{
    internal override string Type => "stackedArrow";

    internal string Name { get; set; } = string.Empty;

    internal ParseNode? Body { get; set; }

    internal override ParseNode? BodyNode => Body;

    internal ParseNode? UpperArrowBelow { get; set; }

    internal ParseNode? LowerArrowBody { get; set; }

    internal ParseNode? Below { get; set; }
}

/// <summary>"cancelto".</summary>
internal sealed class CancelToParseNode : ParseNode
{
    internal override string Type => "cancelto";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;

    internal ParseNode To { get; set; } = null!;

    internal bool IsCharacterBox { get; set; }
}

/// <summary>"mathchoice".</summary>
internal sealed class MathChoiceParseNode : ParseNode
{
    internal override string Type => "mathchoice";

    internal List<ParseNode> Display { get; set; } = [];

    internal List<ParseNode> TextStyle { get; set; } = [];

    internal List<ParseNode> Script { get; set; } = [];

    internal List<ParseNode> ScriptScript { get; set; } = [];
}

/// <summary>"pmb".</summary>
internal sealed class PmbParseNode : ParseNode
{
    internal override string Type => "pmb";

    internal List<ParseNode> Body { get; set; } = [];

    internal override List<ParseNode>? BodyList => Body;
}

/// <summary>"vcenter".</summary>
internal sealed class VCenterParseNode : ParseNode
{
    internal override string Type => "vcenter";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"reflect": \reflectbox.</summary>
internal sealed class ReflectParseNode : ParseNode
{
    internal override string Type => "reflect";

    internal ParseNode Body { get; set; } = null!;

    internal override ParseNode? BodyNode => Body;
}

/// <summary>"sfrac".</summary>
internal sealed class SfracParseNode : ParseNode
{
    internal override string Type => "sfrac";

    internal string Numerator { get; set; } = string.Empty;

    internal string Denominator { get; set; } = string.Empty;
}

/// <summary>"cdlabel": a label beside a vertical arrow of a CD diagram.</summary>
internal sealed class CdLabelParseNode : ParseNode
{
    internal override string Type => "cdlabel";

    /// <summary>"left" or "right".</summary>
    internal string Side { get; set; } = string.Empty;

    internal ParseNode Label { get; set; } = null!;
}

/// <summary>"cdlabelparent".</summary>
internal sealed class CdLabelParentParseNode : ParseNode
{
    internal override string Type => "cdlabelparent";

    internal ParseNode Fragment { get; set; } = null!;
}
