// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>The rendering options. Maps to the options object of upstream's Settings.</summary>
public class TemmlOptions
{
    /// <summary>Render in display style.</summary>
    public bool DisplayMode { get; set; }

    /// <summary>Include the TeX source in an annotation element.</summary>
    public bool Annotate { get; set; }

    /// <summary>Put equation tags on the left.</summary>
    public bool Leqno { get; set; }

    /// <summary>Throw a <see cref="ParseError"/> instead of rendering the error.</summary>
    public bool ThrowOnError { get; set; }

    /// <summary>The color of rendered errors.</summary>
    public string ErrorColor { get; set; } = "#b22222";

    /// <summary>
    /// Custom macros. Rendering writes to this dictionary: \gdef, and also \def at the top level, as
    /// upstream does. So do not share one between threads, and give untrusted input a dictionary of its own.
    /// </summary>
    public TemmlMacroDictionary? Macros { get; set; }

    /// <summary>Soft line breaking in inline math.</summary>
    public TemmlWrap Wrap { get; set; }

    /// <summary>Add the MathML xmlns attribute.</summary>
    public bool Xml { get; set; }

    /// <summary>Make \color behave like \textcolor.</summary>
    public bool ColorIsTextColor { get; set; }

    /// <summary>Throw on input that LaTeX would reject.</summary>
    public bool Strict { get; set; }

    /// <summary>Trust every command that needs trust.</summary>
    public bool Trust { get; set; }

    /// <summary>Decides trust per command. When set, <see cref="Trust"/> is ignored.</summary>
    public Func<TemmlTrustContext, bool>? TrustHandler { get; set; }

    /// <summary>The largest user-specified size, in ems and in points. Unlimited when null.</summary>
    public (double Em, double Pt)? MaxSize { get; set; }

    /// <summary>The largest number of macro expansions.</summary>
    public int MaxExpand { get; set; } = 1000;

    /// <summary>A shallow copy of the same type, for the callers that override a setting.</summary>
    internal TemmlOptions Clone() => (TemmlOptions)MemberwiseClone();
}
