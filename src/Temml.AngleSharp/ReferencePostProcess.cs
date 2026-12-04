// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Globalization;
using AngleSharp.Dom;

namespace Temml.Dom;

/// <summary>
/// Populates the text of each \ref and \eqref. Maps to src/postProcess.js. It walks the document
/// itself, because AngleSharp's getElementsByClassName recurses and a deep document ends the process.
/// </summary>
internal static class ReferencePostProcess
{
    internal static void Run(IElement block)
    {
        var document = block.Owner!;
        var labelMap = new Dictionary<string, string>(StringComparer.Ordinal);
        var i = 0;

        // Get a collection of the parents of each \tag & auto-numbered equation
        foreach (
            var equation in ByClassName(document.DocumentElement, "tml-eqn", includeRoot: true)
        )
        {
            // AMS automatically numbered equation.
            // Assign an id.
            i += 1;
            equation.SetAttribute("id", "tml-eqn-" + i.ToString(CultureInfo.InvariantCulture));
            // No need to write a number into the text content of the element.
            // A CSS counter has done that even if this method is not used.

            // Find any \label that refers to an AMS automatic eqn number.
            for (var parent = equation; parent is not null; parent = parent.ParentElement)
            {
                if (parent.TagName == "mtable")
                {
                    break;
                }

                if (ByClassName(parent, "tml-label").Any())
                {
                    labelMap[IdOf(parent)] = i.ToString(CultureInfo.InvariantCulture);
                    break;
                }
            }
        }

        // Find \labels associated with \tag
        foreach (
            var parent in ByClassName(document.DocumentElement, "tml-tageqn", includeRoot: true)
        )
        {
            if (ByClassName(parent, "tml-label").Any())
            {
                var tag = ByClassName(parent, "tml-tag").FirstOrDefault();
                if (tag is not null)
                {
                    labelMap[IdOf(parent)] = tag.TextContent;
                }
            }
        }

        // Populate \ref & \eqref text content
        foreach (var reference in ByClassName(block, "tml-ref").ToList())
        {
            var href = reference.GetAttribute("href")
                ?? throw new InvalidOperationException("A tml-ref element has no href attribute.");
            var label = href.Length > 0 ? href.Substring(1) : href;
            if (!labelMap.TryGetValue(label, out var str))
            {
                throw new InvalidOperationException(
                    "There is no \\label for the reference to \"" + label + "\"."
                );
            }

            if (reference.ClassName!.IndexOf("tml-eqref", StringComparison.Ordinal) == -1)
            {
                // \ref. Omit parens.
                if (str.StartsWith("(", StringComparison.Ordinal))
                {
                    str = str.Substring(1);
                }

                if (str.EndsWith(")", StringComparison.Ordinal))
                {
                    str = str.Substring(0, str.Length - 1);
                }
            }
            else
            {
                // \eqref. Include parens
                if (!str.StartsWith("(", StringComparison.Ordinal))
                {
                    str = "(" + str;
                }

                if (!str.EndsWith(")", StringComparison.Ordinal))
                {
                    str += ")";
                }
            }

            var mtext = document.CreateElement(DomNodeBuilder.MathMLNamespace, "mtext");
            mtext.AppendChild(document.CreateTextNode(str));
            var math = document.CreateElement(DomNodeBuilder.MathMLNamespace, "math");
            math.AppendChild(mtext);
            reference.TextContent = string.Empty;
            reference.AppendChild(math);
        }
    }

    private static string IdOf(IElement element) =>
        element.GetAttribute("id")
        ?? throw new InvalidOperationException(
            "A \\label is in an equation that has no id, so it cannot be referenced."
        );

    // The elements with the class, in document order.
    private static IEnumerable<IElement> ByClassName(
        IElement? root,
        string className,
        bool includeRoot = false
    )
    {
        if (root is null)
        {
            yield break;
        }

        var pending = new Stack<IElement>();
        pending.Push(root);
        while (pending.Count > 0)
        {
            var element = pending.Pop();
            if ((includeRoot || element != root) && element.ClassList.Contains(className))
            {
                yield return element;
            }

            // ChildNodes, because each access to Children walks all of them again.
            for (var index = element.ChildNodes.Length - 1; index >= 0; index--)
            {
                if (element.ChildNodes[index] is IElement child)
                {
                    pending.Push(child);
                }
            }
        }
    }
}
