// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

// Maps to src/mathMLTree.js.

/// <summary>A MathML element, such as mo or mspace. Maps to MathNode.</summary>
public sealed class MathNode : MathDomNode
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MathNode"/> class. The lists and the style are used as
    /// they are, not copied, as in upstream.
    /// </summary>
    public MathNode(
        string type,
        List<MathDomNode>? children = null,
        List<string>? classes = null,
        DomPropertyMap? style = null
    )
    {
        Type = type;
        Children = children ?? [];
        Classes = classes ?? [];
        Style = style ?? new DomPropertyMap();
    }

    /// <summary>The label set by \label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <inheritdoc/>
    public override void SetAttribute(string name, string? value) => Attributes[name] = value;

    internal override void AppendMarkup(StringBuilder markup)
    {
        markup.Append('<').Append(Type);
        foreach (var attribute in Attributes)
        {
            markup
                .Append(' ')
                .Append(attribute.Key)
                .Append("=\"")
                .Append(Utils.Escape(attribute.Value))
                .Append('"');
        }

        if (Classes.Count > 0)
        {
            markup.Append(" class=\"").Append(Utils.Escape(CreateClass(Classes))).Append('"');
        }

        var styles = StyleText(Style);
        if (styles.Length > 0)
        {
            markup.Append(" style=\"").Append(styles).Append('"');
        }

        markup.Append('>');
        AppendChildren(markup);
        markup.Append("</").Append(Type).Append('>');
    }
}

/// <summary>A piece of text in the MathML tree. Maps to TextNode.</summary>
public sealed class TextNode : MathDomNode
{
    /// <summary>Initializes a new instance of the <see cref="TextNode"/> class. Null prints as "undefined".</summary>
    public TextNode(string? text)
    {
        Text = text ?? "undefined";
    }

    /// <summary>The text.</summary>
    public string Text { get; set; }

    /// <inheritdoc/>
    public override string ToText() => Text;

    internal override void AppendMarkup(StringBuilder markup) => markup.Append(Utils.Escape(Text));
}

/// <summary>The functions of src/mathMLTree.js.</summary>
internal static class MathMLTree
{
    internal static DocumentFragment NewDocumentFragment(List<MathDomNode> children) =>
        new(children);

    /// <summary>
    /// Wraps an expression in an mstyle element, without making an mrow its only child. Maps to
    /// wrapWithMstyle.
    /// </summary>
    internal static MathDomNode WrapWithMstyle(List<MathDomNode> expression)
    {
        if (expression.Count == 1 && expression[0].Type == "mrow")
        {
            var node = expression[0];
            expression.RemoveAt(0);
            node.Type = "mstyle";
            return node;
        }

        return new MathNode("mstyle", expression);
    }
}
