// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text.RegularExpressions;
using AngleSharp.Dom;

namespace Temml.Dom;

/// <summary>Finds delimited math in the text of a document and renders it. Maps to src/auto-render.js.</summary>
internal static class AutoRender
{
    private static readonly Regex AmsRegex = new(
        @"^\\(?:begin|(?:eq)?ref){",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private static readonly string[] DefaultIgnoredTags =
    [
        "script",
        "noscript",
        "style",
        "textarea",
        "pre",
        "code",
        "option",
    ];

    private static readonly TemmlDelimiter[] AmsDelimiters =
    [
        new("\\begin{equation}", "\\end{equation}", true),
        new("\\begin{equation*}", "\\end{equation*}", true),
        new("\\begin{align}", "\\end{align}", true),
        new("\\begin{align*}", "\\end{align*}", true),
        new("\\begin{alignat}", "\\end{alignat}", true),
        new("\\begin{alignat*}", "\\end{alignat*}", true),
        new("\\begin{gather}", "\\end{gather}", true),
        new("\\begin{gather*}", "\\end{gather*}", true),
        new("\\begin{CD}", "\\end{CD}", true),
        new("\\ref{", "}", false),
        new("\\eqref{", "}", false),
    ];

    // $ must come after $$
    private static readonly TemmlDelimiter[] DollarDelimiters =
    [
        new("$$", "$$", true),
        new("$`", "`$", false),
        new("$", "$", false),
    ];

    private static readonly TemmlDelimiter[] ParenDelimiters =
    [
        new("\\[", "\\]", true),
        new("\\(", "\\)", false),
    ];

    // LaTeX uses $…$, but it ruins the display of normal `$` in text, so it is not a default.
    // The AMS environments and references are rendered even outside $$…$$ delimiters.
    private static readonly TemmlDelimiter[] DefaultDelimiters =
    [
        new("$$", "$$", true),
        new("\\(", "\\)", false),
        .. AmsDelimiters,
        new("\\[", "\\]", true),
    ];

    internal static void RenderMathInElement(IElement block, TemmlAutoRenderOptions? options)
    {
        var optionsCopy = (TemmlAutoRenderOptions)(
            options?.Clone() ?? new TemmlAutoRenderOptions()
        );
        optionsCopy.Delimiters = !string.IsNullOrEmpty(optionsCopy.Fences)
            ? DelimitersFromKey(optionsCopy.Fences!)
            : optionsCopy.Delimiters ?? DefaultDelimiters;
        optionsCopy.IgnoredTags ??= DefaultIgnoredTags;
        optionsCopy.IgnoredClasses ??= [];
        optionsCopy.ErrorCallback ??= (message, error) => Console.Error.WriteLine(message + error);

        // Enable sharing of global macros defined via `\gdef` between different
        // math elements within a single call to `RenderMathInElement`.
        optionsCopy.Macros ??= new TemmlMacroDictionary();

        RenderElem(block, optionsCopy);
        ReferencePostProcess.Run(block);
    }

    internal static IReadOnlyList<TemmlDelimiter> DelimitersFromKey(string key) =>
        key switch
        {
            "$" => DollarDelimiters,
            "(" => ParenDelimiters,
            "$+" => [.. DollarDelimiters, .. AmsDelimiters],
            "(+" => [.. ParenDelimiters, .. AmsDelimiters],
            "ams" => AmsDelimiters,
            "all" => [.. ParenDelimiters, .. DollarDelimiters, .. AmsDelimiters],
            _ => DefaultDelimiters,
        };

    internal static int FindEndOfMath(string delimiter, string text, int startIndex)
    {
        // Adapted from
        // https://github.com/Khan/perseus/blob/master/src/perseus-markdown.jsx
        var index = startIndex;
        var braceLevel = 0;

        while (index < text.Length)
        {
            var character = text[index];

            if (
                braceLevel <= 0
                && index + delimiter.Length <= text.Length
                && string.CompareOrdinal(text, index, delimiter, 0, delimiter.Length) == 0
            )
            {
                return index;
            }
            else if (character == '\\')
            {
                index++;
            }
            else if (character == '{')
            {
                braceLevel++;
            }
            else if (character == '}')
            {
                braceLevel--;
            }

            index++;
        }

        return -1;
    }

    internal static List<Segment> SplitAtDelimiters(
        string text,
        IReadOnlyList<TemmlDelimiter> delimiters
    )
    {
        var data = new List<Segment>();

        // Where each left delimiter occurs next. It is searched for again only once passed, so that a text with
        // many formulas is not scanned once per formula.
        var next = new int[delimiters.Count];
        for (var d = 0; d < next.Length; d++)
        {
            next[d] = text.IndexOf(delimiters[d].Left, StringComparison.Ordinal);
        }

        var position = 0;
        while (true)
        {
            // The leftmost delimiter; at the same place, the first one in the list.
            var found = -1;
            for (var d = 0; d < next.Length; d++)
            {
                if (next[d] >= 0 && next[d] < position)
                {
                    next[d] = text.IndexOf(delimiters[d].Left, position, StringComparison.Ordinal);
                }

                if (next[d] >= 0 && (found < 0 || next[d] < next[found]))
                {
                    found = d;
                }
            }

            if (found < 0)
            {
                break;
            }

            var start = next[found];
            if (start > position)
            {
                data.Add(Segment.Text(text.Substring(position, start - position)));
                position = start;
            }

            var delimiter = delimiters[found];
            var end = FindEndOfMath(delimiter.Right, text, start + delimiter.Left.Length);
            if (end == -1)
            {
                break;
            }

            var rawData = text.Substring(start, end + delimiter.Right.Length - start);
            var math = AmsRegex.IsMatch(rawData)
                ? rawData
                : text.Substring(
                    start + delimiter.Left.Length,
                    end - start - delimiter.Left.Length
                );
            data.Add(new Segment(true, math, rawData, delimiter.Display));
            position = end + delimiter.Right.Length;
        }

        if (position < text.Length)
        {
            data.Add(Segment.Text(text.Substring(position)));
        }

        return data;
    }

    // Returns null when there is no formula in the text, so the text node need not be replaced.
    private static IDocumentFragment? RenderMathInText(
        string text,
        IDocument document,
        TemmlAutoRenderOptions optionsCopy
    )
    {
        var data = SplitAtDelimiters(text, optionsCopy.Delimiters!);
        if (data.Count == 1 && !data[0].IsMath)
        {
            return null;
        }

        var nodes = new List<INode>();

        foreach (var segment in data)
        {
            if (!segment.IsMath)
            {
                nodes.Add(document.CreateTextNode(segment.Data));
                continue;
            }

            var span = document.CreateElement("span");
            var math = segment.Data;
            // Override any display mode defined in the settings with that
            // defined by the text itself
            optionsCopy.DisplayMode = segment.Display;
            try
            {
                if (optionsCopy.PreProcess is not null)
                {
                    math = optionsCopy.PreProcess(math);
                }

                TemmlDom.Render(math, span, optionsCopy);
            }
            catch (ParseError error)
            {
                optionsCopy.ErrorCallback!(
                    "Temml auto-render: Failed to parse `" + segment.Data + "` with ",
                    error
                );
                nodes.Add(document.CreateTextNode(segment.RawData));
                continue;
            }

            nodes.Add(span);
        }

        // Appended together: in AngleSharp, appending elements to a fragment one at a time takes quadratic time.
        var fragment = document.CreateDocumentFragment();
        fragment.Append(nodes.ToArray());
        return fragment;
    }

    // Maps to renderElem. It keeps its own stack, because a document can nest deeper than the thread's.
    private static void RenderElem(IElement root, TemmlAutoRenderOptions optionsCopy)
    {
        var open = new Stack<(IElement Element, int Index)>();
        open.Push((root, 0));
        while (open.Count > 0)
        {
            var (element, i) = open.Pop();
            if (i >= element.ChildNodes.Length)
            {
                continue;
            }

            var childNode = element.ChildNodes[i];
            if (childNode.NodeType == NodeType.Text)
            {
                var fragment = RenderMathInText(childNode.TextContent, element.Owner!, optionsCopy);
                if (fragment is not null)
                {
                    i += fragment.ChildNodes.Length - 1;
                    element.ReplaceChild(fragment, childNode);
                }

                open.Push((element, i + 1));
                continue;
            }

            open.Push((element, i + 1));
            if (childNode is IElement child && ShouldRender(child, optionsCopy))
            {
                open.Push((child, 0));
            }
        }
    }

    private static bool ShouldRender(IElement element, TemmlAutoRenderOptions optionsCopy)
    {
        var tag = element.NodeName.ToLowerInvariant();
        var className = " " + (element.GetAttribute("class") ?? string.Empty) + " ";
        return !optionsCopy.IgnoredTags!.Contains(tag, StringComparer.Ordinal)
            && optionsCopy.IgnoredClasses!.All(ignored =>
                className.IndexOf(" " + ignored + " ", StringComparison.Ordinal) == -1
            );
    }

    /// <summary>A run of text, or a formula with its delimiters. Maps to the objects of splitAtDelimiters.</summary>
    internal readonly struct Segment
    {
        internal Segment(bool isMath, string data, string rawData, bool display)
        {
            IsMath = isMath;
            Data = data;
            RawData = rawData;
            Display = display;
        }

        internal bool IsMath { get; }

        internal string Data { get; }

        internal string RawData { get; }

        internal bool Display { get; }

        internal static Segment Text(string data) => new(false, data, data, false);
    }
}
