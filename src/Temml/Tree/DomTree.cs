// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

// Maps to src/domTree.js. The MathML nodes are in MathMLTree.cs.

/// <summary>A span element. Maps to Span in src/domTree.js.</summary>
public sealed class Span : MathDomNode
{
    /// <summary>Initializes a new instance of the <see cref="Span"/> class.</summary>
    public Span(
        List<string>? classes = null,
        List<MathDomNode>? children = null,
        DomPropertyMap? style = null
    )
    {
        Classes = classes ?? [];
        Children = children ?? [];
        Style = style ?? new DomPropertyMap();
    }

    /// <inheritdoc/>
    public override void SetAttribute(string name, string? value) => Attributes[name] = value;

    internal override void AppendMarkup(StringBuilder markup)
    {
        markup.Append("<span");
        if (Classes.Count > 0)
        {
            markup.Append(" class=\"").Append(Utils.Escape(CreateClass(Classes))).Append('"');
        }

        var styles = StyleText(Style);
        if (styles.Length > 0)
        {
            markup.Append(" style=\"").Append(styles).Append('"');
        }

        foreach (var attribute in Attributes)
        {
            markup
                .Append(' ')
                .Append(attribute.Key)
                .Append("=\"")
                .Append(Utils.Escape(attribute.Value))
                .Append('"');
        }

        markup.Append('>');
        AppendChildren(markup);
        markup.Append("</span>");
    }
}

/// <summary>A text node of the HTML tree. Maps to TextNode in src/domTree.js.</summary>
public sealed class HtmlTextNode : MathDomNode
{
    /// <summary>Initializes a new instance of the <see cref="HtmlTextNode"/> class.</summary>
    public HtmlTextNode(string text)
    {
        Text = text;
    }

    /// <summary>The text.</summary>
    public string Text { get; set; }

    internal override void AppendMarkup(StringBuilder markup) => markup.Append(Utils.Escape(Text));
}

/// <summary>An a element. Maps to AnchorNode in src/domTree.js.</summary>
public sealed class AnchorNode : MathDomNode
{
    /// <summary>Initializes a new instance of the <see cref="AnchorNode"/> class.</summary>
    public AnchorNode(string href, List<string> classes, List<MathDomNode>? children = null)
    {
        Href = href;
        Classes = classes;
        Children = children ?? [];
    }

    /// <summary>The link target.</summary>
    public string Href { get; set; }

    internal override void AppendMarkup(StringBuilder markup)
    {
        markup.Append("<a href='").Append(Utils.Escape(Href)).Append('\'');
        if (Classes.Count > 0)
        {
            markup.Append(" class=\"").Append(Utils.Escape(CreateClass(Classes))).Append('"');
        }

        markup.Append('>');
        AppendChildren(markup);
        markup.Append("</a>");
    }
}

/// <summary>An img element. Maps to Img in src/domTree.js.</summary>
public sealed class Img : MathDomNode
{
    /// <summary>Initializes a new instance of the <see cref="Img"/> class.</summary>
    public Img(string src, string alt, DomPropertyMap style)
    {
        Alt = alt;
        Src = src;
        Classes = ["mord"];
        Style = style;
    }

    /// <summary>The image source. In markup only its apostrophes are escaped, so that it stays in its attribute.</summary>
    public string Src { get; set; }

    /// <summary>The alternative text, written like <see cref="Src"/>.</summary>
    public string Alt { get; set; }

    internal override void AppendMarkup(StringBuilder markup)
    {
        markup
            .Append("<img src='")
            .Append(QuoteSafe(Src))
            .Append("' alt='")
            .Append(QuoteSafe(Alt))
            .Append('\'');
        var styles = StyleText(Style);
        if (styles.Length > 0)
        {
            markup.Append(" style=\"").Append(Utils.Escape(styles)).Append('"');
        }

        markup.Append('>');
    }

    // Upstream writes both values unescaped. An apostrophe would close the attribute and let TeX add event
    // handlers, even when a trust function checked the URL. Everything else is written as upstream writes it.
    private static string QuoteSafe(string value) => value.Replace("'", "&#x27;");
}
