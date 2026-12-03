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

        Shift(body[0]); // dispose of top left cell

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
        var leftColumn = NewArray(
            leftColumnBody,
            [new ArrayColumn { Type = "align", Align = "c" }],
            new Measurement(0.04, "em")
        );

        var topRow = NewArray(
            topRowBody,
            Enumerable
                .Repeat(new ArrayColumn { Type = "align", Align = "c" }, topRowBody.Count)
                .ToList(),
            null
        );

        var topWrapper = new StylingParseNode
        {
            Mode = TemmlMode.Math,
            ScriptLevel = "text", // Must set this explicitly.
            Body = [topRow], // Default level is "script".
        };

        var container = new LeftRightParseNode
        {
            Mode = TemmlMode.Math,
            Body = [matrix],
            Left = delimiters is null ? "(" : delimiters[0],
            Right = delimiters is null ? ")" : delimiters[1],
            RightColor = null,
        };

        var opBase = new OpParseNode // The base of a TeX \overset
        {
            Mode = TemmlMode.Math,
            Limits = true,
            AlwaysHandleSupSub = true,
            ParentIsSupSub = true,
            Symbol = false,
            SuppressBaseShift = true,
            Body = [container],
        };

        var mover = new SupSubParseNode // We're using the MathML equivalent
        {
            Mode = TemmlMode.Math, // of TeX \overset.
            Stack = true,
            Base = opBase, // That keeps the {pmatrix} aligned with
            Sup = topWrapper, // the math centerline.
            Sub = null,
        };

        return OrdGroup([leftColumn, mover]);
    }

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
        List<ArrayColumn> cols,
        Measurement? arraycolsep
    ) =>
        new()
        {
            Mode = TemmlMode.Math,
            Body = body,
            Cols = cols,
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
