// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>A list of nodes that has no markup of its own. Maps to DocumentFragment in src/tree.js.</summary>
public sealed class DocumentFragment : MathDomNode
{
    /// <summary>Initializes a new instance of the <see cref="DocumentFragment"/> class.</summary>
    public DocumentFragment(List<MathDomNode> children)
    {
        Children = children;
    }

    internal override void AppendMarkup(StringBuilder markup) => AppendChildren(markup);
}
