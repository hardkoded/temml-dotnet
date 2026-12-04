// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>
/// The \ce and \pu commands: a Temml version of mhchem 3.3.0. Maps to contrib/mhchem/mhchem.js.
/// </summary>
/// <remarks>
/// Where upstream throws an array such as ["MhchemBugT", "..."], which is not a ParseError and so escapes
/// even when ThrowOnError is false, the port throws an <see cref="InvalidOperationException"/>.
/// </remarks>
internal static class Mhchem
{
    internal static void Register(BuiltinRegistrar registrar)
    {
        // Add \ce, \pu, and \tripleDash to the Temml macros.
        registrar.DefineMacro("\\ce", context => new TemmlMacro(
            ChemParse(context.ConsumeArgs(1)[0], "ce")
        ));

        registrar.DefineMacro("\\pu", context => new TemmlMacro(
            ChemParse(context.ConsumeArgs(1)[0], "pu")
        ));

        // Math fonts do not include glyphs for the ~ form of bonds. So we'll send path geometry
        // So we'll compose characters built from \rule elements.
        registrar.DefineMacro("\\uniDash", @"{\rule{0.672em}{0.06em}}");
        registrar.DefineMacro(
            "\\triDash",
            @"{\rule{0.15em}{0.06em}\kern2mu\rule{0.15em}{0.06em}\kern2mu\rule{0.15em}{0.06em}}"
        );
        registrar.DefineMacro("\\tripleDash", @"\kern0.075em\raise0.25em{\triDash}\kern0.075em");
        registrar.DefineMacro(
            "\\tripleDashOverLine",
            @"\kern0.075em\mathrlap{\raise0.125em{\uniDash}}\raise0.34em{\triDash}\kern0.075em"
        );
        registrar.DefineMacro(
            "\\tripleDashOverDoubleLine",
            @"\kern0.075em\mathrlap{\mathrlap{\raise0.48em{\triDash}}\raise0.27em{\uniDash}}{\raise0.05em{\uniDash}}\kern0.075em"
        );
        registrar.DefineMacro(
            "\\tripleDashBetweenDoubleLine",
            @"\kern0.075em\mathrlap{\mathrlap{\raise0.48em{\uniDash}}\raise0.27em{\triDash}}{\raise0.05em{\uniDash}}\kern0.075em"
        );
    }

    /// <summary>
    /// This is the main function for handing the \ce and \pu commands. It takes the argument to \ce or \pu
    /// and returns the corresponding TeX string. Maps to chemParse.
    /// </summary>
    /// <param name="tokens">The argument, in reverse order.</param>
    /// <param name="stateMachine">"ce" or "pu".</param>
    internal static string ChemParse(IReadOnlyList<TemmlToken> tokens, string stateMachine)
    {
        // Recreate the argument string from Temml's array of tokens.
        var str = new StringBuilder();
        var expectedLoc = tokens.Count > 0 ? Start(tokens[tokens.Count - 1]) : 0;
        for (var i = tokens.Count - 1; i >= 0; i--)
        {
            var start = Start(tokens[i]);
            if (start > expectedLoc)
            {
                // context.consumeArgs has eaten a space.
                str.Append(' ');
                expectedLoc = start;
            }

            str.Append(tokens[i].Text);
            expectedLoc += tokens[i].Text.Length;
        }

        // Call the mhchem core parser.
        return MhchemTexify.Go(MhchemParser.Go(str.ToString(), stateMachine));
    }

    // Upstream throws a TypeError for a token without a location.
    private static int Start(TemmlToken token) =>
        token.Loc?.Start
        ?? throw new InvalidOperationException(
            "Cannot read the location of the token " + token.Text
        );
}
