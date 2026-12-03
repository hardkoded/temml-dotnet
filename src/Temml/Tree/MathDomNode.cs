// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>
/// The base of the nodes of a build tree. Maps to the node classes of src/tree.js, src/domTree.js and
/// src/mathMLTree.js.
/// </summary>
public abstract class MathDomNode
{
    private protected MathDomNode() { }

    /// <summary>The tag name of a <see cref="MathNode"/>; null for other nodes.</summary>
    public string? Type { get; set; }

    /// <summary>The child nodes.</summary>
    public List<MathDomNode> Children { get; set; } = [];

    /// <summary>The CSS classes.</summary>
    public List<string> Classes { get; set; } = [];

    /// <summary>The attributes.</summary>
    public DomPropertyMap Attributes { get; set; } = new();

    /// <summary>The inline style, with camel case names.</summary>
    public DomPropertyMap Style { get; set; } = new();

    /// <summary>Sets an attribute.</summary>
    public virtual void SetAttribute(string name, string? value) =>
        throw new InvalidOperationException("setAttribute is not a function of " + GetType().Name);

    /// <summary>Gets an attribute, or null.</summary>
    public string? GetAttribute(string name) => Attributes[name];

    /// <summary>Whether the node has the CSS class.</summary>
    public bool HasClass(string className) => Classes.Contains(className);

    /// <summary>Converts the node and its children into markup.</summary>
    public string ToMarkup()
    {
        var markup = new StringBuilder();
        AppendMarkup(markup);
        return markup.ToString();
    }

    /// <summary>The text of the node and its children, similar to innerText.</summary>
    public virtual string ToText()
    {
        RecursionGuard.EnsureStack();
        return string.Concat(Children.Select(child => child.ToText()));
    }

    internal abstract void AppendMarkup(StringBuilder markup);

    internal void AppendChildren(StringBuilder markup)
    {
        RecursionGuard.EnsureStack();
        foreach (var child in Children)
        {
            child.AppendMarkup(markup);
        }
    }

    /// <summary>Maps to createClass: the classes joined, without the empty ones.</summary>
    internal static string CreateClass(List<string> classes) =>
        string.Join(" ", classes.Where(cls => !string.IsNullOrEmpty(cls)));

    internal static string StyleText(DomPropertyMap style)
    {
        var styles = new StringBuilder();
        foreach (var entry in style)
        {
            styles
                .Append(Utils.Hyphenate(entry.Key))
                .Append(':')
                .Append(entry.Value ?? "undefined")
                .Append(';');
        }

        return styles.ToString();
    }
}
