// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;

namespace Temml;

/// <summary>Takes the parser's output and converts it to TeX. Maps to texify in mhchem.js.</summary>
internal static class MhchemTexify
{
    /// <summary>Maps to go.</summary>
    internal static string Go(List<MhchemOutput> input, bool isInner = false)
    {
        // (recursive, max 4 levels)
        RecursionGuard.EnsureStack();
        var res = new StringBuilder();
        var cee = false;
        foreach (var item in input)
        {
            if (item.Type is null)
            {
                res.Append(item.Literal);
            }
            else
            {
                res.Append(Go2(item));
                if (item.Type == "1st-level escape")
                {
                    cee = true;
                }
            }
        }

        return !isInner && !cee && res.Length > 0 ? "{" + res + "}" : res.ToString();
    }

    private static string GoInner(List<MhchemOutput> input) => Go(input, true);

    private static string Go2(MhchemOutput buf) =>
        buf.Type switch
        {
            "chemfive" => ChemFive(buf.ChemFive!),
            "rm" => @"\mathrm{" + buf.P1 + "}",
            "text" => Text(buf.P1!),
            "roman numeral" => @"\mathrm{" + buf.P1 + "}",
            "state of aggregation" => @"\mskip2mu " + GoInner(buf.Items1!),
            "state of aggregation subscript" => @"\mskip1mu " + GoInner(buf.Items1!),
            "bond" => GetBond(buf.P1!),
            "frac" => MathChoice(@"\frac{" + buf.P1 + "}{" + buf.P2 + "}"),
            "pu-frac" => MathChoice(
                @"\frac{" + GoInner(buf.Items1!) + "}{" + GoInner(buf.Items2!) + "}"
            ),
            "tex-math" => buf.P1 + " ",
            "frac-ce" => @"\frac{" + GoInner(buf.Items1!) + "}{" + GoInner(buf.Items2!) + "}",
            "overset" => @"\overset{" + GoInner(buf.Items1!) + "}{" + GoInner(buf.Items2!) + "}",
            "underset" => @"\underset{" + GoInner(buf.Items1!) + "}{" + GoInner(buf.Items2!) + "}",
            "underbrace" => @"\underbrace{"
                + GoInner(buf.Items1!)
                + "}_{"
                + GoInner(buf.Items2!)
                + "}",
            "color" => @"{\color{" + buf.P1 + "}{" + GoInner(buf.Items1!) + "}}",
            "color0" => @"\color{" + buf.P1 + "}",
            "arrow" => Arrow(buf),
            "operator" => GetOperator(buf.P1!),
            "1st-level escape" => buf.P1 + " ", // &, \\\\, \\hlin
            "space" => " ",
            "entitySkip" => "~",
            "pu-space-1" => "~",
            "pu-space-2" => @"\mkern3mu ",
            "1000 separator" => @"\mkern2mu ",
            "commaDecimal" => "{,}",
            "comma enumeration L" => "{" + buf.P1 + @"}\mkern6mu ",
            "comma enumeration M" => "{" + buf.P1 + @"}\mkern3mu ",
            "comma enumeration S" => "{" + buf.P1 + @"}\mkern1mu ",
            "hyphen" => @"\text{-}",
            "addition compound" => @"\,{\cdot}\,",
            "electron dot" => @"\mkern1mu \text{\textbullet}\mkern1mu ",
            "KV x" => @"{\times}",
            "prime" => @"\prime ",
            "cdot" => @"\cdot ",
            "tight cdot" => @"\mkern1mu{\cdot}\mkern1mu ",
            "times" => @"\times ",
            "circa" => @"{\sim}",
            "^" => "uparrow",
            "v" => "downarrow",
            "ellipsis" => @"\ldots ",
            "/" => "/",
            " / " => @"\,/\,",
            // Missing texify rule or unknown MhchemParser output
            _ => throw MhchemParser.Bug("MhchemBugT", "mhchem bug T. Please report."),
        };

    private static string MathChoice(string c) =>
        @"\mathchoice{\textstyle" + c + "}{" + c + "}{" + c + "}{" + c + "}";

    private static string Text(string p1)
    {
        if (p1.IndexOf('^') < 0 && p1.IndexOf('_') < 0)
        {
            return @"\text{" + p1 + "}";
        }

        return @"\mathrm{" + ReplaceFirst(ReplaceFirst(p1, ' ', "~"), '-', @"\text{-}") + "}";
    }

    private static string ReplaceFirst(string text, char find, string replacement)
    {
        var index = text.IndexOf(find);
        return index < 0
            ? text
            : text.Substring(0, index) + replacement + text.Substring(index + 1);
    }

    private static bool StartsWithSign(string text) =>
        text.Length > 0 && (text[0] == '+' || text[0] == '-');

    // The chemfive case of _go2.
    private static string ChemFive(MhchemChemFive buf)
    {
        var res = new StringBuilder();
        var a = GoInner(buf.A);
        var b = GoInner(buf.B);
        var p = GoInner(buf.P);
        var o = GoInner(buf.O);
        var q = GoInner(buf.Q);
        var d = GoInner(buf.D);
        //
        // a
        //
        if (a.Length > 0)
        {
            if (StartsWithSign(a))
            {
                a = "{" + a + "}";
            }

            res.Append(a).Append(@"\,");
        }

        //
        // b and p
        //
        if (b.Length > 0 || p.Length > 0)
        {
            res.Append(@"{\vphantom{X}}");
            res.Append(@"^{\hphantom{").Append(b).Append(@"}}_{\hphantom{").Append(p).Append("}}");
            res.Append(@"{\vphantom{X}}");
            // Upstream has removed \smash[t] from the next two lines.
            res.Append(@"^{\vphantom{2}\mathllap{").Append(b).Append("}}");
            res.Append(@"_{\vphantom{2}\mathllap{").Append(p).Append("}}");
        }

        //
        // o
        //
        if (o.Length > 0)
        {
            if (StartsWithSign(o))
            {
                o = "{" + o + "}";
            }

            res.Append(o);
        }

        //
        // q and d
        //
        if (buf.DType == "kv")
        {
            if (d.Length > 0 || q.Length > 0)
            {
                res.Append(@"{\vphantom{X}}");
            }

            if (d.Length > 0)
            {
                res.Append("^{").Append(d).Append('}');
            }

            if (q.Length > 0)
            {
                res.Append("_{").Append(q).Append('}');
            }
        }
        else if (buf.DType == "oxidation")
        {
            if (d.Length > 0)
            {
                res.Append(@"{\vphantom{X}}");
                res.Append("^{").Append(d).Append('}');
            }

            if (q.Length > 0)
            {
                // A Firefox bug adds a bogus depth to <mphantom>, so upstream changes \vphantom{X} to {}.
                res.Append("{{}}");
                res.Append("_{").Append(q).Append('}');
            }
        }
        else
        {
            if (q.Length > 0)
            {
                res.Append("{{}}");
                res.Append("_{").Append(q).Append('}');
            }

            if (d.Length > 0)
            {
                res.Append("{{}}");
                res.Append("^{").Append(d).Append('}');
            }
        }

        return res.ToString();
    }

    // The arrow case of _go2.
    private static string Arrow(MhchemOutput buf)
    {
        var rd = GoInner(buf.Items1!);
        var rq = GoInner(buf.Items2!);
        var arrow = GetArrow(buf.P1!);
        if (rq.Length > 0)
        {
            arrow += @"[{\rm " + rq + "}]";
        }

        return arrow + (rd.Length > 0 ? @"{\rm " + rd + "}" : "{}");
    }

    private static string GetArrow(string a) =>
        a switch
        {
            "->" or "\u2192" or "\u27F6" => @"\yields",
            "<-" => @"\yieldsLeft",
            "<->" => @"\mesomerism",
            "<-->" => @"\yieldsLeftRight",
            "<=>" or "\u21CC" => @"\chemequilibrium",
            "<=>>" => @"\equilibriumRight",
            "<<=>" => @"\equilibriumLeft",
            _ => throw MhchemParser.Bug("MhchemBugT", "mhchem bug T. Please report."),
        };

    // An unknown bond throws here, so upstream's MhchemErrorBond is never reached.
    private static string GetBond(string a) =>
        a switch
        {
            "-" or "1" => "{-}",
            "=" or "2" => "{=}",
            "#" or "3" => @"{\equiv}",
            "~" => @"{\tripleDash}",
            "~-" => @"{\tripleDashOverLine}",
            "~=" or "~--" => @"{\tripleDashOverDoubleLine}",
            "-~-" => @"{\tripleDashBetweenDoubleLine}",
            "..." => @"{{\cdot}{\cdot}{\cdot}}",
            "...." => @"{{\cdot}{\cdot}{\cdot}{\cdot}}",
            "->" => @"{\rightarrow}",
            "<-" => @"{\leftarrow}",
            "<" => "{<}",
            ">" => "{>}",
            _ => throw MhchemParser.Bug("MhchemBugT", "mhchem bug T. Please report."),
        };

    private static string GetOperator(string a) =>
        a switch
        {
            "+" => " {}+{} ",
            "-" => " {}-{} ",
            "=" => " {}={} ",
            "<" => " {}<{} ",
            ">" => " {}>{} ",
            "<<" => @" {}\ll{} ",
            ">>" => @" {}\gg{} ",
            @"\pm" => @" {}\pm{} ",
            @"\approx" or @"$\approx$" => @" {}\approx{} ",
            "v" or "(v)" => @" \downarrow{} ",
            "^" or "(^)" => @" \uparrow{} ",
            _ => throw MhchemParser.Bug("MhchemBugT", "mhchem bug T. Please report."),
        };
}
