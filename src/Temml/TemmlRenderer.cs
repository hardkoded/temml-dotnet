// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

namespace Temml;

/// <summary>Converts TeX math to MathML. Maps to temml.js, the main entry point of Temml.</summary>
public static class TemmlRenderer
{
    /// <summary>The version of Temml that this library ports.</summary>
    public const string Version = PostProcess.Version;

    /// <summary>Parses and builds an expression, and returns the markup. Maps to renderToString.</summary>
    /// <param name="expression">The TeX source.</param>
    /// <param name="options">The options, or null for the defaults.</param>
    /// <exception cref="ParseError">The source is invalid and ThrowOnError is set.</exception>
    public static string RenderToString(string expression, TemmlOptions? options = null) =>
        Render(expression, options, node => node.ToMarkup());

    /// <summary>
    /// Parses and builds an expression, and returns the build tree. Maps to __renderToMathMLTree.
    /// </summary>
    /// <param name="expression">The TeX source.</param>
    /// <param name="options">The options, or null for the defaults.</param>
    /// <exception cref="ParseError">The source is invalid and ThrowOnError is set.</exception>
    public static MathDomNode RenderToMathMLTree(string expression, TemmlOptions? options = null) =>
        Render(expression, options, node => node);

    /// <summary>
    /// Parses a preamble and returns its macros, to be passed to later calls as TemmlOptions.Macros. Maps
    /// to definePreamble.
    /// </summary>
    /// <param name="expression">The TeX source of the preamble.</param>
    /// <param name="options">The options, or null for the defaults. Its macros are not used.</param>
    /// <exception cref="ParseError">The source is invalid.</exception>
    public static TemmlMacroDictionary DefinePreamble(
        string expression,
        TemmlOptions? options = null
    )
    {
        if (expression is null)
        {
            throw new ArgumentNullException(
                nameof(expression),
                "Temml can only parse string typed expression"
            );
        }

        return LargeStack.Run(_ =>
        {
            // Made here so a retry does not see what the first attempt defined.
            var settings = new Settings(options) { Macros = new TemmlMacroDictionary() };
            var parser = new Parser(expression, settings, true);
            // Blank out any \df@tag to avoid spurious "Duplicate \tag" errors
            parser.Gullet.Macros.Current.Remove("\\df@tag");
            return parser.ParsePreamble();
        });
    }

    /// <summary>
    /// Adds or replaces a builtin macro, for every later call in the process. Maps to __defineMacro.
    /// </summary>
    /// <param name="name">The command, such as "\RR".</param>
    /// <param name="macro">The definition; a string converts implicitly.</param>
    public static void DefineMacro(string name, TemmlMacro macro)
    {
        if (name is null)
        {
            throw new ArgumentNullException(nameof(name));
        }

        if (macro is null)
        {
            throw new ArgumentNullException(nameof(macro));
        }

        BuiltinRegistry.Macros[name] = macro.Expansion is { } expansion
            ? new TemmlMacro(expansion.ToShared())
            : macro;
    }

    /// <summary>
    /// Adds or replaces a symbol, for every later call in the process. Maps to __defineSymbol.
    /// </summary>
    /// <param name="mode">The mode in which the symbol exists.</param>
    /// <param name="group">The parse node group, such as "mathord" or "rel".</param>
    /// <param name="replace">The character the symbol stands for, or null.</param>
    /// <param name="name">The command or character that makes the symbol.</param>
    /// <param name="acceptUnicodeChar">Also accept the replacement character as input.</param>
    public static void DefineSymbol(
        TemmlMode mode,
        string group,
        string? replace,
        string name,
        bool acceptUnicodeChar = false
    )
    {
        if (group is null)
        {
            throw new ArgumentNullException(nameof(group));
        }

        if (name is null)
        {
            throw new ArgumentNullException(nameof(name));
        }

        Symbols.DefineSymbol(mode, group, replace, name, acceptUnicodeChar);
    }

    /// <summary>Parses an expression into the internal parse tree. Maps to __parse.</summary>
    internal static List<ParseNode> GenerateParseTree(
        string expression,
        TemmlOptions? options = null
    ) => ParseTree.Parse(expression, new Settings(options));

    // finish runs under the same stack protection as the parse, since writing markup recurses too.
    private static T Render<T>(
        string expression,
        TemmlOptions? options,
        Func<MathDomNode, T> finish
    ) =>
        LargeStack.Run(
            canRetry =>
            {
                var settings = new Settings(options);
                MathDomNode node;
                try
                {
                    var tree = ParseTree.Parse(expression, settings);
                    var style = new Style(
                        settings.DisplayMode ? StyleLevel.Display : StyleLevel.Text,
                        settings.MaxSize,
                        settings.Strict
                    );
                    node = BuildMathML.Build(tree, expression, style, settings);
                }
                catch (ParseError error)
                    when (!settings.ThrowOnError && !(canRetry && error.IsStackExhausted))
                {
                    node = RenderError(error, expression, settings);
                }

                return finish(node);
            },
            options?.Macros
        );

    private static Span RenderError(ParseError error, string expression, Settings settings)
    {
        var node = new Span(
            ["temml-error"],
            [new HtmlTextNode(expression + "\n\n" + error.ToUpstreamString())]
        );
        node.Style["color"] = settings.ErrorColor;
        node.Style["whiteSpace"] = "pre-line";
        return node;
    }
}
