// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Maps to src/environments/borderTree.js.</summary>
internal static class BorderTree
{
    /// <summary>
    /// A helper for \bordermatrix. parseArray has parsed the tokens as if the environment was
    /// \begin{matrix}. This rearranges that tree into a {pmatrix} with the headings above it, as the
    /// bottom half of an mover, and a left column beside it. Hidden copies of the cells keep the column
    /// widths and the row heights equal. Maps to bordermatrixParseTree.
    /// </summary>
    internal static ParseNode BordermatrixParseTree(ArrayParseNode matrix, string[]? delimiters)
    {
        var body = matrix.Body;
        if (body.Count == 0)
        {
            throw new InvalidOperationException(
                "Cannot read properties of undefined (reading 'shift')"
            );
        }

        var topLeft = Shift(body[0]); // TeX places this cell left of the headings.
        var hasTopLeft = BodyOf(topLeft).Count > 0;

        // Upstream's new Array(body.length - 2) throws a RangeError for a single row.
        if (body.Count < 2)
        {
            throw new InvalidOperationException("Invalid array length");
        }

        // Create an array for the left column
        var leftColumnBody = new List<List<ParseNode>>(body.Count - 1);
        for (var i = 1; i < body.Count; i++)
        {
            // The visible part of the cell
            var visible = Shift(body[i]);
            // A vphantom with contents from the pmatrix, to set minimum cell height
            var phantomBody = new List<ParseNode>(body[i]);
            leftColumnBody.Add([
                visible!,
                new VPhantomParseNode { Mode = TemmlMode.Math, Body = OrdGroup(phantomBody) },
            ]);
        }

        // Create an array for the top row
        var topRowBody = new List<List<ParseNode>>(body.Count) { new(body[0]) };

        // Create a top section for the left column. It holds the top left cell
        // plus a \vphantom of the headings, to match the heading row height.
        // Its \hphantom rows match the row count of the right top section and
        // make it at least as wide as the left column.
        var leftTopBody = new List<List<ParseNode>>(body.Count);
        for (var i = 0; i < body.Count; i++)
        {
            leftTopBody.Add([]);
        }

        if (hasTopLeft)
        {
            leftTopBody[0].Add(topLeft!);
            leftTopBody[0].Add(VPhantom(new List<ParseNode>(topRowBody[0])));
            for (var i = 1; i < body.Count; i++)
            {
                var label = leftColumnBody[i - 1][0];
                leftTopBody[i].Add(HPhantom(BodyOf(label)));
                leftTopBody[i].Add(HPhantom([]));
            }

            if (topRowBody[0].Count > 0)
            {
                // Make the heading row at least as tall as the top left cell.
                topRowBody[0][0] = OrdGroup([topRowBody[0][0], VPhantom([topLeft!])]);
            }
        }

        // Copy the rest of the pmatrix, but squashed via \hphantom
        for (var i = 1; i < body.Count; i++)
        {
            var row = new List<ParseNode>(body[0].Count);
            for (var j = 0; j < body[0].Count; j++)
            {
                row.Add(HPhantom(body[i], j));
            }

            topRowBody.Add(row);
        }

        // Squash the top row of the main {pmatrix}
        for (var j = 0; j < body[0].Count; j++)
        {
            body[0][j] = HPhantom(body[0], j);
        }

        // Now wrap the arrays in the proper parse nodes.
        var leftColumn = NewArray(leftColumnBody, 1, new Measurement(0.04, "em"));
        var topRow = NewArray(topRowBody, topRowBody.Count, null);

        var container = new LeftRightParseNode
        {
            Mode = TemmlMode.Math,
            Body = [matrix],
            Left = delimiters is null ? "(" : delimiters[0],
            Right = delimiters is null ? ")" : delimiters[1],
            RightColor = null,
        };

        var mover = Overset([container], topRow);

        if (!hasTopLeft)
        {
            return OrdGroup([leftColumn, mover]);
        }

        // Stack the top left cell over the left column, the same way the headings
        // are stacked over the {pmatrix}. The base includes a \vphantom of the
        // delimited {pmatrix}, so both stacks have the same base height and thus
        // the same gap between base and top section.
        // Keep the base body to a single node. Otherwise supsub.js builds the
        // base as an <mo>, and an HTML parser turns the <mo>'s children into HTML.
        var leftTop = NewArray(leftTopBody, 1, new Measurement(0.04, "em"));
        var leftBase = OrdGroup([leftColumn, VPhantom([container])]);
        var leftMover = Overset([leftBase], leftTop);

        return OrdGroup([leftMover, mover]);
    }

    // The MathML equivalent of TeX \overset.
    // It keeps the base aligned with the math centerline.
    private static SupSubParseNode Overset(List<ParseNode> baseBody, ParseNode sup) =>
        new()
        {
            Mode = TemmlMode.Math,
            Stack = true,
            Base = new OpParseNode // The base of a TeX \overset
            {
                Mode = TemmlMode.Math,
                Limits = true,
                AlwaysHandleSupSub = true,
                ParentIsSupSub = true,
                Symbol = false,
                SuppressBaseShift = true,
                Body = baseBody,
            },
            Sup = new StylingParseNode
            {
                Mode = TemmlMode.Math,
                ScriptLevel = "text", // Must set this explicitly.
                Body = [sup], // Default level is "script".
            },
            Sub = null,
        };

    private static List<ParseNode> BodyOf(ParseNode? node) =>
        node is OrdGroupParseNode group ? group.Body : [];

    private static VPhantomParseNode VPhantom(List<ParseNode> body) =>
        new() { Mode = TemmlMode.Math, Body = OrdGroup(body) };

    private static HPhantomParseNode HPhantom(List<ParseNode> body) =>
        new() { Mode = TemmlMode.Math, Body = OrdGroup(body) };

    private static OrdGroupParseNode OrdGroup(List<ParseNode> body) =>
        new()
        {
            Mode = TemmlMode.Math,
            Body = body,
            Semisimple = true,
        };

    private static HPhantomParseNode HPhantom(List<ParseNode> row, int index)
    {
        var cell =
            index < row.Count
                ? row[index]
                : throw new InvalidOperationException(
                    "Cannot read properties of undefined (reading 'body')"
                );
        return new HPhantomParseNode
        {
            Mode = TemmlMode.Math,
            Body = OrdGroup(ParseNodeAsserts.AssertNodeType<OrdGroupParseNode>(cell).Body),
        };
    }

    // Maps to Array.prototype.shift. An empty row gives null, which builds as an empty mrow.
    private static ParseNode? Shift(List<ParseNode> row)
    {
        if (row.Count == 0)
        {
            return null;
        }

        var first = row[0];
        row.RemoveAt(0);
        return first;
    }

    private static ArrayParseNode NewArray(
        List<List<ParseNode>> body,
        int numCols,
        Measurement? arraycolsep
    ) =>
        new()
        {
            Mode = TemmlMode.Math,
            Body = body,
            Cols = Enumerable
                .Repeat(new ArrayColumn { Type = "align", Align = "c" }, numCols)
                .ToList(),
            RowGaps = Enumerable.Repeat<Measurement?>(null, body.Count - 1).ToList(),
            HLinesBeforeRow = Enumerable
                .Range(0, body.Count + 1)
                .Select(_ => new List<bool>())
                .ToList(),
            EnvClasses = [],
            ScriptLevel = "text",
            Arraystretch = 1,
            Labels = Enumerable.Repeat(string.Empty, body.Count).ToList(),
            Arraycolsep = arraycolsep,
        };
}
