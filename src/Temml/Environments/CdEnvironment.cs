// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/environments/cd.js.</summary>
internal static class CdEnvironment
{
    /// <summary>Parses the body of a {CD} environment. Maps to parseCD.</summary>
    internal static ParseNode ParseCD(Parser parser)
    {
        // Get the array's parse nodes with \\ temporarily mapped to \cr.
        var parsedRows = new List<List<ParseNode>>();
        parser.Gullet.BeginGroup();
        parser.Gullet.Macros.Set("\\cr", "\\\\\\relax");
        parser.Gullet.BeginGroup();
        while (true)
        {
            // Get the parse nodes for the next row.
            parsedRows.Add(parser.ParseExpression(false, "\\\\"));
            parser.Gullet.EndGroup();
            parser.Gullet.BeginGroup();
            var next = parser.Fetch().Text;
            if (next is "&" or "\\\\")
            {
                parser.Consume();
            }
            else if (next == "\\end")
            {
                if (parsedRows[parsedRows.Count - 1].Count == 0)
                {
                    parsedRows.RemoveAt(parsedRows.Count - 1); // final row ended in \\
                }

                break;
            }
            else
            {
                throw new ParseError("Expected \\\\ or \\cr or \\end", parser.NextToken);
            }
        }

        var body = new List<List<ParseNode>>();

        // Loop thru the parse nodes. Collect them into cells and arrows.
        for (var i = 0; i < parsedRows.Count; i++)
        {
            // Start a new row.
            var row = new List<ParseNode>();
            var rowNodes = parsedRows[i];
            // Create the first cell.
            var cell = NewCell();

            for (var j = 0; j < rowNodes.Count; j++)
            {
                if (!IsStartOfArrow(rowNodes[j]))
                {
                    // If a parseNode is not an arrow, it goes into a cell.
                    cell.Body.Add(rowNodes[j]);
                    continue;
                }

                // Parse node j is an "@", the start of an arrow.
                // Before starting on the arrow, push the cell into `row`.
                row.Add(cell);

                // Now collect parseNodes into an arrow.
                // The character after "@" defines the arrow type.
                j += 1;
                var arrowChar = ParseNodeAsserts
                    .AssertSymbolNodeType(j < rowNodes.Count ? rowNodes[j] : null)
                    .Text
                    ?? "undefined";

                // Create two empty label nodes. We may or may not use them.
                OrdGroupParseNode[] labels =
                [
                    new() { Mode = TemmlMode.Math },
                    new() { Mode = TemmlMode.Math },
                ];

                // Process the arrow.
                if ("=|.".IndexOf(arrowChar, StringComparison.Ordinal) > -1)
                {
                    // Three "arrows", `@=`, `@|`, and `@.`, do not take labels.
                    // Do nothing here.
                }
                else if ("<>AV".IndexOf(arrowChar, StringComparison.Ordinal) > -1)
                {
                    // Four arrows, `@>>>`, `@<<<`, `@AAA`, and `@VVV`, each take
                    // two optional labels. E.g. the right-point arrow syntax is
                    // really:  @>{optional label}>{optional label}>
                    // Collect parseNodes into labels.
                    for (var labelNum = 0; labelNum < 2; labelNum++)
                    {
                        var inLabel = true;
                        for (var k = j + 1; k < rowNodes.Count; k++)
                        {
                            if (IsLabelEnd(rowNodes[k], arrowChar))
                            {
                                inLabel = false;
                                j = k;
                                break;
                            }

                            if (IsStartOfArrow(rowNodes[k]))
                            {
                                throw MissingArrowCharacter(arrowChar, rowNodes[k]);
                            }

                            labels[labelNum].Body.Add(rowNodes[k]);
                        }

                        if (inLabel)
                        {
                            // isLabelEnd never returned a true.
                            throw MissingArrowCharacter(arrowChar, rowNodes[j]);
                        }
                    }
                }
                else
                {
                    throw new ParseError("Expected one of \"<>AV=|.\" after @.");
                }

                // Now join the arrow to its labels.
                var arrow = CdArrow(arrowChar, labels, parser);

                // Wrap the arrow in a styling node
                row.Add(arrow);
                // In CD's syntax, cells are implicit. That is, everything that
                // is not an arrow gets collected into a cell. So create an empty
                // cell now. It will collect upcoming parseNodes.
                cell = NewCell();
            }

            if (i % 2 == 0)
            {
                // Even-numbered rows consist of: cell, arrow, cell, arrow, ... cell
                // The last cell is not yet pushed into `row`, so:
                row.Add(cell);
            }
            else if (row.Count > 0)
            {
                // Odd-numbered rows consist of: vert arrow, empty cell, ... vert arrow
                // Remove the empty cell that was placed at the beginning of `row`.
                row.RemoveAt(0);
            }

            body.Add(row);
        }

        // End row group
        parser.Gullet.EndGroup();
        // End array group defining \\
        parser.Gullet.EndGroup();

        return new ArrayParseNode
        {
            Mode = TemmlMode.Math,
            Body = body,
            Tags = null,
            Labels = Enumerable.Repeat(string.Empty, body.Count + 1).ToList(),
            EnvClasses = ["jot", "cd"],
            Cols = [],
            HLinesBeforeRow = Enumerable.Repeat(new List<bool>(), body.Count + 1).ToList(),
        };
    }

    internal static void Register(BuiltinRegistrar registrar)
    {
        // The functions below are not available for general use.
        // They are here only for internal use by the {CD} environment in placing labels
        // next to vertical arrows.

        // We don't need any such functions for horizontal arrows because we can reuse
        // the functionality that already exists for extensible arrows.
        registrar.DefineFunction<CdLabelParseNode>(
            "cdlabel",
            ["\\\\cdleft", "\\\\cdright"],
            new FunctionProps { NumArgs = 1 },
            (context, args, optArgs) =>
                new CdLabelParseNode
                {
                    Mode = context.Parser.Mode,
                    Side = JsString.Slice(context.FuncName, 4),
                    Label = args[0],
                },
            LabelBuilder
        );

        registrar.DefineFunction<CdLabelParentParseNode>(
            "cdlabelparent",
            ["\\\\cdparent"],
            new FunctionProps { NumArgs = 1 },
            (context, args, optArgs) =>
                new CdLabelParentParseNode { Mode = context.Parser.Mode, Fragment = args[0] },
            (group, style) => new MathNode("mrow", [BuildMathML.BuildGroup(group.Fragment, style)])
        );
    }

    private static MathDomNode LabelBuilder(CdLabelParseNode group, Style style)
    {
        if (group.Label.BodyList is { Count: 0 })
        {
            return new MathNode("mrow"); // empty label
        }

        // Abuse an <mtable> to create vertically centered content.
        var mrow = BuildMathML.BuildGroup(group.Label, style);
        if (group.Side == "left")
        {
            mrow.Classes.Add("tml-shift-left");
        }

        var mtd = new MathNode("mtd", [mrow]);
        mtd.Style["padding"] = "0";
        var mtr = new MathNode("mtr", [mtd]);
        var mtable = new MathNode("mtable", [mtr]);
        var label = new MathNode("mpadded", [mtable]);
        // Set the label width to zero so that the arrow will be centered under the corner cell.
        label.SetAttribute("width", "0.1px"); // Don't use 0. WebKit would hide it.
        label.SetAttribute("displaystyle", "false");
        label.SetAttribute("scriptlevel", "1");
        return label;
    }

    // Create an empty cell, to be filled with parse nodes.
    private static StylingParseNode NewCell() =>
        new()
        {
            Body = [],
            Mode = TemmlMode.Math,
            ScriptLevel = "display",
        };

    private static bool IsStartOfArrow(ParseNode node) =>
        node is TextOrdParseNode && node.Text == "@";

    private static bool IsLabelEnd(ParseNode node, string endChar) =>
        node is MathOrdParseNode or AtomParseNode && node.Text == endChar;

    private static ParseError MissingArrowCharacter(string arrowChar, ParseNode node) =>
        new("Missing a " + arrowChar + " character to complete a CD arrow.", node);

    // Return a parse tree of an arrow and its labels.
    // This acts in a way similar to a macro expansion.
    private static ParseNode CdArrow(string arrowChar, OrdGroupParseNode[] labels, Parser parser)
    {
        switch (arrowChar)
        {
            case ">":
                return parser.CallFunction("\\\\cdrightarrow", [labels[0]], [labels[1]]);
            case "<":
                return parser.CallFunction("\\\\cdleftarrow", [labels[0]], [labels[1]]);
            case "A":
            case "V":
            {
                var leftLabel = parser.CallFunction("\\\\cdleft", [labels[0]], []);
                var bareArrow = new AtomParseNode
                {
                    Text = arrowChar == "A" ? "\\uparrow" : "\\downarrow",
                    Mode = TemmlMode.Math,
                    Family = "rel",
                };
                var sizedArrow = parser.CallFunction("\\Big", [bareArrow], []);
                var rightLabel = parser.CallFunction("\\\\cdright", [labels[1]], []);
                var arrowGroup = new OrdGroupParseNode
                {
                    Mode = TemmlMode.Math,
                    Body = [leftLabel, sizedArrow, rightLabel],
                    Semisimple = true,
                };
                return parser.CallFunction("\\\\cdparent", [arrowGroup], []);
            }

            case "=":
                return parser.CallFunction("\\\\cdlongequal", [], []);
            case "|":
            {
                var arrow = new TextOrdParseNode { Text = "\\Vert", Mode = TemmlMode.Math };
                return parser.CallFunction("\\Big", [arrow], []);
            }

            default:
                return new TextOrdParseNode { Text = " ", Mode = TemmlMode.Math };
        }
    }
}
