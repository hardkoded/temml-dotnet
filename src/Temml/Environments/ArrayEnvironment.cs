// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;

namespace Temml;

/// <summary>Maps to src/environments/array.js.</summary>
internal static class ArrayEnvironment
{
    private static readonly Regex SizeRegEx = JsRegex.Create(
        @"([-+]?) *([0-9]+(?:\.[0-9]*)?|\.[0-9]+) *([a-z]{2})"
    );

    internal static void Register(BuiltinRegistrar registrar)
    {
        // Arrays are part of LaTeX, defined in lttab.dtx so its documentation
        // is part of the source2e.pdf file of LaTeX2e source documentation.
        // {darray} is an {array} environment where cells are set in \displaystyle,
        // as defined in nccmath.sty.
        Define(registrar, ["array", "darray"], 1, ArrayHandler);

        // The matrix environments of amsmath build on the array environment
        // of LaTeX, which is discussed above.
        // The mathtools package adds starred versions of the same environments.
        // These have an optional argument to choose left|center|right justification.
        Define(
            registrar,
            [
                "matrix",
                "pmatrix",
                "bmatrix",
                "Bmatrix",
                "vmatrix",
                "Vmatrix",
                "matrix*",
                "pmatrix*",
                "bmatrix*",
                "Bmatrix*",
                "vmatrix*",
                "Vmatrix*",
            ],
            0,
            MatrixHandler
        );

        Define(registrar, ["bordermatrix"], 0, BordermatrixHandler);

        Define(registrar, ["smallmatrix"], 0, (context, args, optArgs) =>
            ParseArray(context.Parser, new ArrayOptions { EnvClasses = ["small"] }, "script")
        );

        Define(registrar, ["subarray"], 1, SubarrayHandler);

        // A cases environment (in amsmath.sty) is almost equivalent to
        // \def
        // \left\{\begin{array}{@{}l@{\quad}l@{}} … \end{array}\right.
        // {dcases} is a {cases} environment where cells are set in \displaystyle,
        // as defined in mathtools.sty.
        // {rcases} is another mathtools environment. It's brace is on the right side.
        Define(registrar, ["cases", "dcases", "rcases", "drcases"], 0, CasesHandler);

        // In the align environment, one uses ampersands, &, to specify number of
        // columns in each row, and to locate spacing between each column.
        // align gets automatic numbering. align* and aligned do not.
        // The alignedat environment can be used in math mode.
        Define(registrar, ["align", "align*", "aligned", "split"], 0, AlignedHandler);

        // alignat environment is like an align environment, but one must explicitly
        // specify maximum number of columns in each row, and can adjust where spacing occurs.
        Define(registrar, ["alignat", "alignat*", "alignedat"], 1, AlignedHandler);

        // A gathered environment is like an array environment with one centered
        // column, but where rows are considered lines so get \jot line spacing
        // and contents are set in \displaystyle.
        Define(registrar, ["gathered", "gather", "gather*"], 0, GatheredHandler);

        Define(registrar, ["equation", "equation*"], 0, EquationHandler);

        Define(registrar, ["multline", "multline*"], 0, MultlineHandler);

        Define(registrar, ["CD"], 0, (context, args, optArgs) =>
        {
            ValidateAmsEnvironmentContext(context);
            return CdEnvironment.ParseCD(context.Parser);
        });

        // Catch \hline outside array environment
        registrar.DefineFunction(
            "text", // Doesn't matter what this is.
            ["\\hline", "\\hdashline"],
            new FunctionProps
            {
                NumArgs = 0,
                AllowedInText = true,
                AllowedInMath = true,
            },
            (context, args, optArgs) =>
                throw new ParseError(context.FuncName + " valid only within array environment")
        );
    }

    private static void Define(
        BuiltinRegistrar registrar,
        string[] names,
        int numArgs,
        EnvironmentHandler handler
    ) =>
        registrar.DefineEnvironment<ArrayParseNode>(
            "array",
            names,
            numArgs,
            handler,
            MathmlBuilder
        );

    // Return a list. Its length = number of hlines.
    // Each element tells if the line is dashed.
    private static List<bool> GetHLines(Parser parser)
    {
        var hlineInfo = new List<bool>();
        parser.ConsumeSpaces();
        var nxt = parser.Fetch().Text;
        if (nxt == "\\relax")
        {
            parser.Consume();
            parser.ConsumeSpaces();
            nxt = parser.Fetch().Text;
        }

        while (nxt is "\\hline" or "\\hdashline")
        {
            parser.Consume();
            hlineInfo.Add(nxt == "\\hdashline");
            parser.ConsumeSpaces();
            nxt = parser.Fetch().Text;
        }

        return hlineInfo;
    }

    private static void ValidateAmsEnvironmentContext(EnvironmentContext context)
    {
        if (!context.Parser.Settings.DisplayMode)
        {
            throw new ParseError("{" + context.EnvName + "} can be used only in display mode.");
        }
    }

    private static (double? Arraystretch, Measurement? Arraycolsep) ArrayGaps(Namespace macros)
    {
        var arraystretchStr = MacroText(macros.Get("\\arraystretch"));
        double? arraystretch = JsNumber.IsNaN(arraystretchStr)
            ? null
            : JsNumber.Parse(arraystretchStr);
        var match = SizeRegEx.Match(MacroText(macros.Get("\\arraycolsep")));
        var arraycolsep = match.Success
            ? new Measurement(
                JsNumber.Parse(match.Groups[1].Value + match.Groups[2].Value),
                match.Groups[3].Value
            )
            : null;
        return (arraystretch, arraycolsep);
    }

    // Upstream throws a TypeError for a function macro or an undefined one.
    private static string MacroText(TemmlMacro? macro) =>
        macro?.Body
        ?? MacroDefinitions.StringFromArg(
            macro?.Expansion?.Tokens
                ?? throw new InvalidOperationException(
                    "Cannot read properties of undefined (reading 'length')"
                )
        );

    private static string CheckCellForLabels(List<ParseNode> cell)
    {
        // Check if the author wrote a \tag{} inside this cell.
        var rowLabel = string.Empty;
        foreach (var node in cell)
        {
            if (node is LabelParseNode label)
            {
                if (rowLabel.Length > 0)
                {
                    throw new ParseError("Multiple \\labels in one row");
                }

                rowLabel = label.String;
            }
        }

        return rowLabel;
    }

    // autoTag (an argument to parseArray) can be one of three values:
    // * null: Regular (not-top-level) array; no tags on each row
    // * true: Automatic equation numbering, overridable by \tag
    // * false: Tags allowed on each row, but no automatic numbering
    // This function *doesn't* work with the "split" environment name.
    private static bool? GetAutoTag(string name) =>
        name.IndexOf("ed", StringComparison.Ordinal) == -1 ? name.IndexOf('*') == -1 : null;

    /// <summary>
    /// Parses the body of the environment, with rows delimited by \\ and columns delimited by &amp;, into
    /// a list of rows with one group per cell. Maps to parseArray.
    /// </summary>
    private static ArrayParseNode ParseArray(
        Parser parser,
        ArrayOptions options,
        string scriptLevel
    )
    {
        var endToken = options.EnvClasses.Contains("bordermatrix") ? "}" : "\\end";
        parser.Gullet.BeginGroup();
        if (!options.SingleRow)
        {
            // \cr is equivalent to \\ without the optional size argument (see below)
            // TODO: provide helpful error when \cr is used outside array environment
            parser.Gullet.Macros.Set("\\cr", "\\\\\\relax");
        }

        // Start group for first cell
        parser.Gullet.BeginGroup();

        var row = new List<ParseNode>();
        var body = new List<List<ParseNode>> { row };
        var rowGaps = new List<Measurement?>();
        var labels = new List<string>();
        var hLinesBeforeRow = new List<List<bool>>();
        var tags = options.AutoTag is null ? null : new List<ArrayTag>();

        // amsmath uses \global\@eqnswtrue and \global\@eqnswfalse to represent
        // whether this row should have an equation number.  Simulate this with
        // a \@eqnsw macro set to 1 or 0.
        void BeginRow()
        {
            if (options.AutoTag == true)
            {
                parser.Gullet.Macros.Set("\\@eqnsw", "1", true);
            }
        }

        void EndRow()
        {
            if (tags is null)
            {
                return;
            }

            if (parser.Gullet.Macros.Get("\\df@tag") is { IsTruthy: true })
            {
                tags.Add(new ArrayTag(parser.Subparse([new TemmlToken("\\df@tag")])));
                parser.Gullet.Macros.Set("\\df@tag", null, true);
            }
            else
            {
                tags.Add(
                    new ArrayTag(
                        options.AutoTag == true && parser.Gullet.Macros.Get("\\@eqnsw")?.Body == "1"
                    )
                );
            }
        }

        BeginRow();

        // Test for \hline at the top of the array.
        hLinesBeforeRow.Add(GetHLines(parser));

        while (true)
        {
            // Parse each cell in its own group (namespace)
            var expression = parser.ParseExpression(false, options.SingleRow ? "\\end" : "\\\\");
            parser.Gullet.EndGroup();
            parser.Gullet.BeginGroup();

            var cell = new OrdGroupParseNode
            {
                Mode = parser.Mode,
                Body = expression,
                Semisimple = true,
            };
            row.Add(cell);
            var next = parser.Fetch().Text;
            if (next == "&")
            {
                if (options.MaxNumCols != 0 && row.Count == options.MaxNumCols)
                {
                    if (options.EnvClasses.Contains("array"))
                    {
                        if (parser.Settings.Strict)
                        {
                            throw new ParseError(
                                "Too few columns specified in the {array} column argument.",
                                parser.NextToken
                            );
                        }
                    }
                    else if (options.MaxNumCols == 2)
                    {
                        throw new ParseError(
                            "The split environment accepts no more than two columns",
                            parser.NextToken
                        );
                    }
                    else
                    {
                        throw new ParseError(
                            "The equation environment accepts only one column",
                            parser.NextToken
                        );
                    }
                }

                parser.Consume();
            }
            else if (next == endToken)
            {
                EndRow();
                // Arrays terminate newlines with `\crcr` which consumes a `\cr` if
                // the last line is empty.  However, AMS environments keep the
                // empty row if it's the only one.
                // NOTE: Currently, `cell` is the last item added into `row`.
                if (
                    row.Count == 1
                    && cell.Body.Count == 0
                    && (body.Count > 1 || !options.EmptySingleRow)
                )
                {
                    body.RemoveAt(body.Count - 1);
                }

                labels.Add(CheckCellForLabels(cell.Body));
                if (hLinesBeforeRow.Count < body.Count + 1)
                {
                    hLinesBeforeRow.Add([]);
                }

                break;
            }
            else if (next == "\\\\")
            {
                parser.Consume();
                SizeParseNode? size = null;
                // \def\Let@{\let\\\math@cr}
                // \def\math@cr{...\math@cr@}
                // \def\math@cr@{\new@ifnextchar[\math@cr@@{\math@cr@@[\z@]}}
                // \def\math@cr@@[#1]{...\math@cr@@@...}
                // \def\math@cr@@@{\cr}
                if (parser.Gullet.Future().Text != " ")
                {
                    size = parser.ParseSizeGroup(true);
                }

                rowGaps.Add(size?.Value);
                EndRow();

                labels.Add(CheckCellForLabels(cell.Body));

                // check for \hline(s) following the row separator
                hLinesBeforeRow.Add(GetHLines(parser));

                row = [];
                body.Add(row);
                BeginRow();
            }
            else
            {
                throw new ParseError("Expected & or \\\\ or \\cr or " + endToken, parser.NextToken);
            }
        }

        // End cell group
        parser.Gullet.EndGroup();
        // End array group defining \cr
        parser.Gullet.EndGroup();

        return new ArrayParseNode
        {
            Mode = parser.Mode,
            Body = body,
            Cols = options.Cols,
            RowGaps = rowGaps,
            HLinesBeforeRow = hLinesBeforeRow,
            EnvClasses = options.EnvClasses,
            AutoTag = options.AutoTag,
            ScriptLevel = scriptLevel,
            Tags = tags,
            Labels = labels,
            Leqno = options.Leqno,
            Arraystretch = options.Arraystretch,
            Arraycolsep = options.Arraycolsep,
        };
    }

    // Decides on a scriptLevel for cells in an array according to whether the given
    // environment name starts with the letter 'd'.
    private static string DCellStyle(string envName) =>
        JsString.Slice(envName, 0, 1) == "d" ? "display" : "text";

    private static string AlignClass(string? align) =>
        align switch
        {
            "c" => "center",
            "l" => "left",
            "r" => "right",
            _ => throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'trim')"
            ),
        };

    private static MathNode Glue(ArrayParseNode group)
    {
        var width = group.EnvClasses.Contains("multline") ? "7.5%" : "50%";
        return new MathNode(
            "mtd",
            [],
            [],
            new DomPropertyMap { ["padding"] = "0", ["width"] = width }
        );
    }

    // JavaScript reads a missing child as undefined and throws a TypeError when it is used.
    private static MathDomNode Child(MathDomNode node, int index) =>
        index >= 0 && index < node.Children.Count
            ? node.Children[index]
            : throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'style')"
            );

    private static MathDomNode ManualTag(List<ParseNode> tag, Style style)
    {
        var node = tag.Count > 0 ? tag[0] : null;
        // A \df@tag defined by hand need not be a \text. A single node as a body builds an empty row.
        var body = node?.BodyList
            ?? (
                node?.BodyNode is null
                    ? throw new InvalidOperationException(
                        "Cannot read properties of undefined (reading 'body')"
                    )
                    : []
            );
        return BuildMathML.ConsolidateText(BuildMathML.BuildExpressionRow(body, style, true));
    }

    private static MathDomNode MathmlBuilder(ArrayParseNode group, Style style)
    {
        var tbl = new List<MathDomNode>();
        var numRows = group.Body.Count;
        var hlines = group.HLinesBeforeRow;
        var tagIsPresent = group.Tags is not null && group.Tags.Any(tag => tag.IsTruthy);

        for (var i = 0; i < numRows; i++)
        {
            var rw = group.Body[i];
            var row = new List<MathDomNode>();
            var cellLevel =
                group.ScriptLevel == "text" ? StyleLevel.Text
                : group.ScriptLevel == "script" ? StyleLevel.Script
                : StyleLevel.Display;

            for (var j = 0; j < rw.Count; j++)
            {
                var mtd = new MathNode(
                    "mtd",
                    [BuildMathML.BuildGroup(rw[j], style.WithLevel(cellLevel))]
                );

                if (group.EnvClasses.Contains("multline"))
                {
                    var side =
                        i == 0 ? "left"
                        : i == numRows - 1 ? "right"
                        : "center";
                    if (side != "center")
                    {
                        mtd.Classes.Add("tml-" + side);
                    }
                }

                row.Add(mtd);
            }

            var numColumns = group.Body[0].Count;
            // Fill out a short row with empty <mtd> elements.
            for (var k = 0; k < numColumns - rw.Count; k++)
            {
                row.Add(new MathNode("mtd", [], [], style.AsDomStyle()));
            }

            if (tagIsPresent)
            {
                var tag = group.Tags![i];
                MathDomNode tagElement;
                if (tag.Body is not null)
                {
                    // manual \tag
                    tagElement = ManualTag(tag.Body, style.WithLevel(cellLevel));
                    tagElement.Classes = ["tml-tag"];
                }
                else if (tag.Automatic)
                {
                    // automatic numbering
                    tagElement = new MathNode("mtext", [new Span(["tml-eqn"])]);
                }
                else
                {
                    // \nonumber/\notag or starred environment
                    tagElement = new MathNode("mtext", [], []);
                }

                row.Insert(0, Glue(group));
                row.Add(Glue(group));
                row[group.Leqno ? 0 : row.Count - 1].Children.Add(tagElement);
            }

            var mtr = new MathNode("mtr", row, []);
            string? label = null;
            if (group.Labels.Count > 0)
            {
                label = group.Labels[0];
                group.Labels.RemoveAt(0);
            }

            if (!string.IsNullOrEmpty(label) && group.Tags is not null && group.Tags[i].IsTruthy)
            {
                mtr.SetAttribute("id", label);
                if (group.Tags[i].Body is not null)
                {
                    mtr.Classes.Add("tml-tageqn");
                }
            }

            // Write horizontal rules
            if (i == 0 && hlines[0].Count > 0)
            {
                var border =
                    hlines[0].Count == 2 ? "0.15em double"
                    : hlines[0][0] ? "0.06em dashed"
                    : "0.06em solid";
                foreach (var cell in mtr.Children)
                {
                    cell.Style["borderTop"] = border;
                }
            }

            if (hlines[i + 1].Count > 0)
            {
                var border =
                    hlines[i + 1].Count == 2 ? "0.15em double"
                    : hlines[i + 1][0] ? "0.06em dashed"
                    : "0.06em solid";
                foreach (var cell in mtr.Children)
                {
                    cell.Style["borderBottom"] = border;
                }
            }

            // Check for \hphantom \from \bordermatrix
            var mustSquashRow = mtr.Children.All(cell =>
                cell.Children.Count > 0
                && cell.Children[0] is { Type: "mpadded" } child
                && child.Attributes["height"] == "0px"
            );
            if (mustSquashRow)
            {
                // All the cell contents are \hphantom. Squash the cell.
                // TODO: Remove the next line when Firefox no longer needs it.
                mtr.Classes.Add("ff-squash"); // necessary in Firefox only.
                foreach (var cell in mtr.Children)
                {
                    cell.Style["paddingTop"] = "0";
                    cell.Style["paddingBottom"] = "0";
                }
            }

            tbl.Add(mtr);
        }

        if (group.Arraystretch is { } stretch && stretch != 0 && stretch != 1)
        {
            // In LaTeX, \arraystretch is a factor applied to a 12pt strut height.
            // It defines a baseline to baseline distance.
            // Here, we do an approximation of that approach.
            var pad = JsNumber.ToString((1.4 * stretch) - 0.8) + "ex";
            foreach (var mtr in tbl)
            {
                foreach (var cell in mtr.Children)
                {
                    cell.Style["paddingTop"] = pad;
                    cell.Style["paddingBottom"] = pad;
                }
            }
        }

        string? sidePadding = null;
        string? sidePadUnit = null;
        if (group.EnvClasses.Count > 0)
        {
            sidePadding =
                group.EnvClasses.Contains("abut") ? "0"
                : group.EnvClasses.Contains("cases") ? "0"
                : group.EnvClasses.Contains("small") ? "0.1389"
                : group.EnvClasses.Contains("cd") ? "0.25"
                : "0.4"; // default side padding
            sidePadUnit = "em";
        }

        if (group.Arraycolsep is not null)
        {
            var arraySidePad = Units.CalculateSize(group.Arraycolsep, style);
            sidePadding = JsNumber.ToFixed(arraySidePad.Number, 4);
            sidePadUnit = arraySidePad.Unit;
        }

        if (sidePadding is not null)
        {
            var numCols = tbl.Count == 0 ? 0 : tbl[0].Children.Count;

            string SidePad(int j, int hand)
            {
                if (j == 0 && hand == 0)
                {
                    return "0";
                }

                if (j == numCols - 1 && hand == 1)
                {
                    return "0";
                }

                if (group.EnvClasses.Count == 0 || group.EnvClasses[0] != "align")
                {
                    return sidePadding;
                }

                if (hand == 1)
                {
                    return "0";
                }

                if (tagIsPresent)
                {
                    return j % 2 != 0 ? "1" : "0";
                }

                return j % 2 != 0 ? "0" : "1";
            }

            // Side padding
            foreach (var mtr in tbl)
            {
                for (var j = 0; j < mtr.Children.Count; j++)
                {
                    mtr.Children[j].Style["paddingLeft"] = SidePad(j, 0) + sidePadUnit;
                    mtr.Children[j].Style["paddingRight"] = SidePad(j, 1) + sidePadUnit;
                }
            }
        }

        if (group.EnvClasses.Count == 0)
        {
            // Set zero padding on side of the matrix
            foreach (var mtr in tbl)
            {
                Child(mtr, 0).Style["paddingLeft"] = "0em";
                if (mtr.Children.Count == tbl[0].Children.Count)
                {
                    Child(mtr, mtr.Children.Count - 1).Style["paddingRight"] = "0em";
                }
            }
        }

        if (group.EnvClasses.Count > 0)
        {
            // Justification
            var justify =
                group.EnvClasses.Contains("align") || group.EnvClasses.Contains("alignat");
            foreach (var row in tbl)
            {
                if (justify)
                {
                    for (var j = 0; j < row.Children.Count; j++)
                    {
                        // Chromium does not recognize text-align: left. Use -webkit-
                        // TODO: Remove -webkit- when Chromium no longer needs it.
                        row.Children[j].Classes = [j % 2 != 0 ? "tml-left" : "tml-right"];
                    }

                    if (tagIsPresent)
                    {
                        var k = group.Leqno ? 0 : row.Children.Count - 1;
                        Child(row, k).Classes = []; // Default is center.
                    }
                }

                if (row.Children.Count > 1 && group.EnvClasses.Contains("cases"))
                {
                    row.Children[1].Style["paddingLeft"] = "1em";
                }

                if (group.EnvClasses.Contains("cases") || group.EnvClasses.Contains("subarray"))
                {
                    foreach (var cell in row.Children)
                    {
                        cell.Classes.Add("tml-left");
                    }
                }
            }
        }

        var table = new MathNode("mtable", tbl);
        if (group.EnvClasses.Count > 0)
        {
            // Top & bottom padding
            if (group.EnvClasses.Contains("jot"))
            {
                table.Classes.Add("tml-jot");
            }
            else if (group.EnvClasses.Contains("small"))
            {
                table.Classes.Add("tml-small");
            }
        }

        if (group.ScriptLevel == "display")
        {
            table.SetAttribute("displaystyle", "true");
        }

        if (group.AutoTag == true || group.EnvClasses.Contains("multline"))
        {
            table.Style["width"] = "100%";
        }

        // Column separator lines and column alignment
        if (group.Cols is { Count: > 0 } cols)
        {
            SetColumns(table, cols, tagIsPresent);
        }

        if (group.EnvClasses.Contains("small"))
        {
            // A small array. Wrap in scriptstyle.
            var mstyle = new MathNode("mstyle", [table]);
            mstyle.SetAttribute("scriptlevel", "1");
            return mstyle;
        }

        return table;
    }

    // The part of upstream's mathmlBuilder that applies the column list.
    private static void SetColumns(MathNode table, List<ArrayColumn> cols, bool tagIsPresent)
    {
        ArrayColumn Column(int index) =>
            index >= 0 && index < cols.Count
                ? cols[index]
                : throw new InvalidOperationException(
                    "Cannot read properties of undefined (reading 'type')"
                );

        var prevTypeWasAlign = false;
        var iStart = 0;
        var iEnd = cols.Count;

        while (Column(iStart).Type == "separator")
        {
            iStart += 1;
        }

        while (Column(iEnd - 1).Type == "separator")
        {
            iEnd -= 1;
        }

        if (cols[0].Type == "separator")
        {
            var sep =
                Column(1).Type == "separator" ? "0.15em double"
                : cols[0].Separator == "|" ? "0.06em solid "
                : "0.06em dashed ";
            foreach (var row in table.Children)
            {
                Child(row, 0).Style["borderLeft"] = sep;
            }
        }

        var iCol = tagIsPresent ? 0 : -1;
        for (var i = iStart; i < iEnd; i++)
        {
            if (cols[i].Type == "align")
            {
                var colAlign = AlignClass(cols[i].Align);
                iCol += 1;
                if (colAlign != "center")
                {
                    foreach (var row in table.Children)
                    {
                        if (iCol < row.Children.Count)
                        {
                            row.Children[iCol].Classes = ["tml-" + colAlign];
                        }
                    }
                }

                prevTypeWasAlign = true;
            }
            else if (cols[i].Type == "separator")
            {
                // MathML accepts only single lines between cells.
                // So we read only the first of consecutive separators.
                if (prevTypeWasAlign)
                {
                    var sep =
                        cols[i + 1].Type == "separator" ? "0.15em double"
                        : cols[i].Separator == "|" ? "0.06em solid"
                        : "0.06em dashed";
                    foreach (var row in table.Children)
                    {
                        if (iCol < row.Children.Count)
                        {
                            row.Children[iCol].Style["borderRight"] = sep;
                        }
                    }
                }

                prevTypeWasAlign = false;
            }
        }

        if (cols[cols.Count - 1].Type == "separator")
        {
            var sep =
                Column(cols.Count - 2).Type == "separator" ? "0.15em double"
                : cols[cols.Count - 1].Separator == "|" ? "0.06em solid"
                : "0.06em dashed";
            foreach (var row in table.Children)
            {
                var last = Child(row, row.Children.Count - 1);
                last.Style["borderRight"] = sep;
                last.Style["paddingRight"] = "0.4em";
            }
        }
    }

    // Convenience function for align, align*, aligned, alignat, alignat*, alignedat, split.
    private static ParseNode AlignedHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var envName = context.EnvName;
        if (envName.IndexOf("ed", StringComparison.Ordinal) == -1)
        {
            ValidateAmsEnvironmentContext(context);
        }

        var isSplit = envName == "split";
        var cols = new List<ArrayColumn>();
        var res = ParseArray(
            context.Parser,
            new ArrayOptions
            {
                Cols = cols,
                EmptySingleRow = true,
                AutoTag = isSplit ? null : GetAutoTag(envName),
                EnvClasses = ["abut", "jot"], // set row spacing & provisional column spacing
                MaxNumCols = isSplit ? 2 : 0,
                Leqno = context.Parser.Settings.Leqno,
            },
            "display"
        );

        // Determining number of columns.
        // 1. If the first argument is given, we use it as a number of columns,
        //    and makes sure that each row doesn't exceed that number.
        // 2. Otherwise, just count number of columns = maximum number
        //    of cells in each row ("aligned" mode -- isAligned will be true).
        //
        // At the same time, prepend empty group {} at beginning of every second
        // cell in each row (starting with second cell) so that operators become
        // binary.  This behavior is implemented in amsmath's \start@aligned.
        double? numMaths = null;
        double numCols = 0;
        var isAlignedAt = envName.IndexOf("at", StringComparison.Ordinal) > -1;
        if (args.Length > 0 && args[0] is not null && isAlignedAt)
        {
            // alignat environment takes an argument w/ number of columns
            var arg0 = new System.Text.StringBuilder();
            foreach (var node in ParseNodeAsserts.AssertNodeType<OrdGroupParseNode>(args[0]).Body)
            {
                arg0.Append(ParseNodeAsserts.AssertNodeType<TextOrdParseNode>(node).Text);
            }

            var number = JsNumber.Parse(arg0.ToString());
            if (double.IsNaN(number))
            {
                throw new ParseError("The alignat enviroment requires a numeric first argument.");
            }

            numMaths = number;
            numCols = number * 2;
        }

        var longestRow = 0;
        foreach (var row in res.Body)
        {
            longestRow = Math.Max(longestRow, row.Count);
            if (isAlignedAt)
            {
                // Case 1
                var curMaths = row.Count / 2.0;
                if (numMaths < curMaths)
                {
                    throw new ParseError(
                        "Too many math in a row: expected "
                            + JsNumber.ToString(numMaths.Value)
                            + ", but got "
                            + JsNumber.ToString(curMaths),
                        row[0]
                    );
                }
            }
            else if (numCols < row.Count)
            {
                // Case 2
                numCols = row.Count;
            }
        }

        // Adjusting alignment.
        // In aligned mode, we add one \qquad between columns;
        // otherwise we add nothing.
        // The argument of alignat can ask for billions of columns. Those past the longest row, and the
        // two tag cells, have no effect on the output, so they are not made.
        numCols = Math.Min(numCols, longestRow + 2);
        for (var i = 0; i < numCols; ++i)
        {
            cols.Add(new ArrayColumn { Type = "align", Align = i % 2 == 1 ? "l" : "r" });
        }

        if (isSplit)
        {
            // Append no more classes
        }
        else if (isAlignedAt)
        {
            res.EnvClasses.Add("alignat"); // Sets justification
        }
        else
        {
            res.EnvClasses[0] = "align"; // Sets column spacing & justification
        }

        return res;
    }

    // The column letters of {array} and {subarray}.
    private static List<ArrayColumn> ParseColumns(ParseNode arg, string aligns, bool separators)
    {
        // Since no types are specified above, the two possibilities are
        // - The argument is wrapped in {} or [], in which case Parser's
        //   parseGroup() returns an "ordgroup" wrapping some symbol node.
        // - The argument is a bare symbol node.
        var colalign = ParseNodeAsserts.CheckSymbolNodeType(arg) is not null
            ? [arg]
            : ParseNodeAsserts.AssertNodeType<OrdGroupParseNode>(arg).Body;
        var cols = new List<ArrayColumn>(colalign.Count);
        foreach (var nde in colalign)
        {
            var ca = ParseNodeAsserts.AssertSymbolNodeType(nde).Text ?? "undefined";
            if (aligns.IndexOf(ca, StringComparison.Ordinal) != -1)
            {
                cols.Add(new ArrayColumn { Type = "align", Align = ca });
            }
            else if (separators && ca is "|" or ":")
            {
                cols.Add(new ArrayColumn { Type = "separator", Separator = ca });
            }
            else
            {
                throw new ParseError("Unknown column alignment: " + ca, nde);
            }
        }

        return cols;
    }

    private static ParseNode ArrayHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var cols = ParseColumns(args[0], "lcr", true);
        var (arraystretch, arraycolsep) = ArrayGaps(context.Parser.Gullet.Macros);
        var options = new ArrayOptions
        {
            Cols = cols,
            EnvClasses = ["array"],
            MaxNumCols = cols.Count,
            Arraystretch = arraystretch,
            Arraycolsep = arraycolsep,
        };
        return ParseArray(context.Parser, options, DCellStyle(context.EnvName));
    }

    private static ParseNode MatrixHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        (string Left, string Right)? delimiters = context.EnvName.Replace("*", string.Empty) switch
        {
            "pmatrix" => ("(", ")"),
            "bmatrix" => ("[", "]"),
            "Bmatrix" => ("\\{", "\\}"),
            "vmatrix" => ("|", "|"),
            "Vmatrix" => ("\\Vert", "\\Vert"),
            _ => null,
        };
        // \hskip -\arraycolsep in amsmath
        var colAlign = "c";
        var payload = new ArrayOptions { EnvClasses = [], Cols = [] };
        if (context.EnvName.EndsWith("*", StringComparison.Ordinal))
        {
            // It's one of the mathtools starred functions.
            // Parse the optional alignment argument.
            var parser = context.Parser;
            parser.ConsumeSpaces();
            if (parser.Fetch().Text == "[")
            {
                parser.Consume();
                parser.ConsumeSpaces();
                colAlign = parser.Fetch().Text;
                if ("lcr".IndexOf(colAlign, StringComparison.Ordinal) == -1)
                {
                    throw new ParseError("Expected l or c or r", parser.NextToken);
                }

                parser.Consume();
                parser.ConsumeSpaces();
                parser.Expect("]");
                parser.Consume();
            }
        }

        var res = ParseArray(context.Parser, payload, "text");
        res.Cols = FillColumns(res, colAlign);
        var (arraystretch, arraycolsep) = ArrayGaps(context.Parser.Gullet.Macros);
        res.Arraystretch = arraystretch;
        if (arraycolsep is not null)
        {
            res.Arraycolsep = arraycolsep;
        }

        return delimiters is { } pair
            ? new LeftRightParseNode
            {
                Mode = context.Mode,
                Body = [res],
                Left = pair.Left,
                Right = pair.Right,
                RightColor = null, // \right uninfluenced by \color in array
            }
            : res;
    }

    // One column of the alignment for each cell of the first row.
    private static List<ArrayColumn> FillColumns(ArrayParseNode res, string align)
    {
        var column = new ArrayColumn { Type = "align", Align = align };
        return res.Body.Count > 0 ? Enumerable.Repeat(column, res.Body[0].Count).ToList() : [];
    }

    private static ParseNode BordermatrixHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var payload = new ArrayOptions { Cols = [], EnvClasses = ["bordermatrix"] };
        var res = ParseArray(context.Parser, payload, "text");
        res.Cols = FillColumns(res, "c");
        res.EnvClasses = [];
        res.Arraystretch = 1;
        if (context.EnvName == "matrix")
        {
            return res;
        }

        return BorderTree.BordermatrixParseTree(res, context.Delimiters);
    }

    private static ParseNode SubarrayHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        // Parsing of {subarray} is similar to {array}
        // {subarray} only recognizes "l" & "c"
        var cols = ParseColumns(args[0], "lc", false);
        if (cols.Count > 1)
        {
            throw new ParseError("{subarray} can contain only one column");
        }

        var res = ParseArray(
            context.Parser,
            new ArrayOptions { Cols = cols, EnvClasses = ["small"] },
            "script"
        );
        if (res.Body.Count > 0 && res.Body[0].Count > 1)
        {
            throw new ParseError("{subarray} can contain only one column");
        }

        return res;
    }

    private static ParseNode CasesHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        var payload = new ArrayOptions { Cols = [], EnvClasses = ["cases"] };
        var res = ParseArray(context.Parser, payload, DCellStyle(context.EnvName));
        var isRight = context.EnvName.IndexOf('r') > -1;
        return new LeftRightParseNode
        {
            Mode = context.Mode,
            Body = [res],
            Left = isRight ? "." : "\\{",
            Right = isRight ? "\\}" : ".",
            RightColor = null,
        };
    }

    private static ParseNode GatheredHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        if (context.EnvName != "gathered")
        {
            ValidateAmsEnvironmentContext(context);
        }

        var options = new ArrayOptions
        {
            Cols = [],
            EnvClasses = ["abut", "jot"],
            AutoTag = GetAutoTag(context.EnvName),
            EmptySingleRow = true,
            Leqno = context.Parser.Settings.Leqno,
        };
        return ParseArray(context.Parser, options, "display");
    }

    private static ParseNode EquationHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        ValidateAmsEnvironmentContext(context);
        var options = new ArrayOptions
        {
            AutoTag = GetAutoTag(context.EnvName),
            EmptySingleRow = true,
            SingleRow = true,
            MaxNumCols = 1,
            EnvClasses = ["align"],
            Leqno = context.Parser.Settings.Leqno,
        };
        return ParseArray(context.Parser, options, "display");
    }

    private static ParseNode MultlineHandler(
        EnvironmentContext context,
        ParseNode[] args,
        ParseNode?[] optArgs
    )
    {
        ValidateAmsEnvironmentContext(context);
        var options = new ArrayOptions
        {
            AutoTag = context.EnvName == "multline",
            MaxNumCols = 1,
            EnvClasses = ["jot", "multline"],
            Leqno = context.Parser.Settings.Leqno,
        };
        return ParseArray(context.Parser, options, "display");
    }

    /// <summary>The options object of parseArray.</summary>
    private sealed class ArrayOptions
    {
        internal List<ArrayColumn>? Cols { get; set; }

        /// <summary>align(ed|at|edat) | array | cases | cd | small | multline.</summary>
        internal List<string> EnvClasses { get; set; } = [];

        internal bool? AutoTag { get; set; }

        internal bool SingleRow { get; set; }

        internal bool EmptySingleRow { get; set; }

        /// <summary>The most columns a row may have; 0 for no limit.</summary>
        internal int MaxNumCols { get; set; }

        internal bool Leqno { get; set; }

        internal double? Arraystretch { get; set; }

        internal Measurement? Arraycolsep { get; set; }
    }
}
