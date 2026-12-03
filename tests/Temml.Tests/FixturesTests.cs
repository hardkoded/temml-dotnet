// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Text;
using System.Text.Json;

namespace Temml.Tests;

/// <summary>
/// Compares <see cref="TemmlRenderer.RenderToString"/> byte for byte with upstream Temml. The cases in
/// <c>Fixtures</c> come from <c>tools/generate-fixtures.cjs</c>. Cases listed in
/// <c>tests/parity/known-failures.txt</c> must still fail.
/// </summary>
public sealed class FixturesTests
{
    private static readonly string s_directory = Path.Combine(AppContext.BaseDirectory, "Fixtures");

    private static readonly Dictionary<string, FixtureCase> s_cases = ReadCases();

    private static readonly Dictionary<string, string> s_knownFailures = ReadKnownFailures();

    private static readonly JsonElement s_manifest = ReadJson(
        File.ReadAllText(Path.Combine(s_directory, "manifest.json"))
    );

    public static TheoryData<string, string> Cases()
    {
        var data = new TheoryData<string, string>();
        foreach (var fixture in s_cases)
        {
            data.Add(fixture.Key, fixture.Value.Expression);
        }

        return data;
    }

    [Fact]
    public void ShouldHaveEveryFixtureOfTheManifest()
    {
        Assert.Equal(TemmlRenderer.Version, s_manifest.GetProperty("version").GetString());
        Assert.Equal(s_manifest.GetProperty("cases").GetInt32(), s_cases.Count);
    }

    [Fact]
    public void KnownFailuresNameExistingFixtures() =>
        Assert.All(s_knownFailures.Keys, key => Assert.True(s_cases.ContainsKey(key), key));

    [Theory]
    [MemberData(nameof(Cases))]
    public void ShouldRenderLikeUpstream(string key, string expression)
    {
        var failures = Compare(s_cases[key]);
        if (s_knownFailures.ContainsKey(key))
        {
            Assert.True(
                failures.Length > 0,
                key + " passes now: remove it from tests/parity/known-failures.txt"
            );
            return;
        }

        Assert.True(
            failures.Length == 0,
            key + " differs from upstream for " + Quote(expression) + "\n" + failures
        );
    }

    private static string Compare(FixtureCase fixture)
    {
        var failures = new StringBuilder();
        var record = fixture.Record;

        CompareMarkup(failures, fixture, "default", null, fixture.Markup);
        var optionSets = s_manifest.GetProperty("optionSets");
        foreach (var set in record.GetProperty("sets").EnumerateObject())
        {
            // null stands for the markup of the default options.
            CompareMarkup(
                failures,
                fixture,
                set.Name,
                optionSets.GetProperty(set.Name),
                set.Value.GetString() ?? fixture.Markup
            );
        }

        var options = CreateOptions(record, null);
        options.ThrowOnError = true;
        if (record.TryGetProperty("error", out var error))
        {
            CompareError(failures, fixture.Expression, options, error);
        }
        else
        {
            Check(failures, "throwOnError", fixture.Markup, () =>
                TemmlRenderer.RenderToString(fixture.Expression, options)
            );
        }

        return failures.ToString();
    }

    private static void CompareMarkup(
        StringBuilder failures,
        FixtureCase fixture,
        string name,
        JsonElement? set,
        string expected
    ) =>
        Check(failures, name, expected, () =>
            TemmlRenderer.RenderToString(fixture.Expression, CreateOptions(fixture.Record, set))
        );

    private static void Check(
        StringBuilder failures,
        string name,
        string expected,
        Func<string> render
    )
    {
        string actual;
        try
        {
            actual = render();
        }
        catch (Exception exception)
        {
            failures.Append('[').Append(name).Append("] threw ").AppendLine(exception.ToString());
            return;
        }

        if (!string.Equals(expected, actual, StringComparison.Ordinal))
        {
            Describe(failures, name, expected, actual);
        }
    }

    private static void CompareError(
        StringBuilder failures,
        string expression,
        TemmlOptions options,
        JsonElement error
    )
    {
        var message = error.GetProperty("message").GetString()!;
        var position = error.GetProperty("position");
        int? expectedPosition =
            position.ValueKind == JsonValueKind.Null ? null : position.GetInt32();
        try
        {
            var markup = TemmlRenderer.RenderToString(expression, options);
            failures
                .Append("[throwOnError] expected ParseError ")
                .Append(Quote(message))
                .Append(" but rendered ")
                .AppendLine(markup);
        }
        catch (ParseError exception)
        {
            if (!string.Equals(message, exception.Message, StringComparison.Ordinal))
            {
                Describe(failures, "throwOnError message", message, exception.Message);
            }

            if (expectedPosition != exception.Position)
            {
                failures
                    .Append("[throwOnError position] expected ")
                    .Append(expectedPosition?.ToString() ?? "null")
                    .Append(" but was ")
                    .AppendLine(exception.Position?.ToString() ?? "null");
            }
        }
        catch (Exception exception)
        {
            failures
                .Append("[throwOnError] expected ParseError ")
                .Append(Quote(message))
                .Append(" but threw ")
                .AppendLine(exception.ToString());
        }
    }

    private static void Describe(
        StringBuilder failures,
        string name,
        string expected,
        string actual
    )
    {
        var index = 0;
        while (index < expected.Length && index < actual.Length && expected[index] == actual[index])
        {
            index++;
        }

        failures
            .Append('[')
            .Append(name)
            .Append("] first difference at ")
            .Append(index)
            .AppendLine();
        failures.Append("  expected: ").AppendLine(Excerpt(expected, index));
        failures.Append("  actual:   ").AppendLine(Excerpt(actual, index));
        failures.Append("  expected in full: ").AppendLine(Quote(expected));
        failures.Append("  actual in full:   ").AppendLine(Quote(actual));
    }

    private static string Excerpt(string text, int index)
    {
        var start = Math.Max(0, index - 40);
        var end = Math.Min(text.Length, index + 60);
        return (start > 0 ? "..." : string.Empty)
            + Quote(text.Substring(start, end - start))
            + (end < text.Length ? "..." : string.Empty);
    }

    private static string Quote(string text) =>
        "\"" + text.Replace("\r", "\\r").Replace("\n", "\\n").Replace("\t", "\\t") + "\"";

    // The options of the case, overridden by those of an option set.
    private static TemmlOptions CreateOptions(JsonElement record, JsonElement? set)
    {
        var options = new TemmlOptions();
        if (record.TryGetProperty("options", out var own))
        {
            Apply(options, own);
        }

        if (set is { } overrides)
        {
            Apply(options, overrides);
        }

        return options;
    }

    private static void Apply(TemmlOptions options, JsonElement values)
    {
        foreach (var property in values.EnumerateObject())
        {
            var value = property.Value;
            switch (property.Name)
            {
                case "displayMode":
                    options.DisplayMode = value.GetBoolean();
                    break;
                case "annotate":
                    options.Annotate = value.GetBoolean();
                    break;
                case "leqno":
                    options.Leqno = value.GetBoolean();
                    break;
                case "xml":
                    options.Xml = value.GetBoolean();
                    break;
                case "colorIsTextColor":
                    options.ColorIsTextColor = value.GetBoolean();
                    break;
                case "strict":
                    options.Strict = value.GetBoolean();
                    break;
                case "trust":
                    options.Trust = value.GetBoolean();
                    break;
                case "errorColor":
                    options.ErrorColor = value.GetString()!;
                    break;
                case "maxExpand":
                    options.MaxExpand = value.GetInt32();
                    break;
                case "maxSize":
                    options.MaxSize = (value[0].GetDouble(), value[1].GetDouble());
                    break;
                case "wrap":
                    options.Wrap = value.GetString() switch
                    {
                        "tex" => TemmlWrap.Tex,
                        "=" => TemmlWrap.Equals,
                        var other => throw new InvalidDataException("Unknown wrap " + other),
                    };
                    break;
                case "macros":
                    var macros = new TemmlMacroDictionary();
                    foreach (var macro in value.EnumerateObject())
                    {
                        macros[macro.Name] = macro.Value.GetString()!;
                    }

                    options.Macros = macros;
                    break;
                default:
                    throw new InvalidDataException("Unknown option " + property.Name);
            }
        }
    }

    private static Dictionary<string, FixtureCase> ReadCases()
    {
        var cases = new Dictionary<string, FixtureCase>(StringComparer.Ordinal);
        foreach (
            var path in Directory
                .GetFiles(s_directory, "*.jsonl")
                .OrderBy(p => p, StringComparer.Ordinal)
        )
        {
            var source = Path.GetFileNameWithoutExtension(path);
            foreach (var line in File.ReadLines(path))
            {
                var record = ReadJson(line);
                cases.Add(
                    source + "/" + record.GetProperty("id").GetString(),
                    new FixtureCase(
                        record.GetProperty("tex").GetString()!,
                        record.GetProperty("markup").GetString()!,
                        record
                    )
                );
            }
        }

        return cases;
    }

    private static JsonElement ReadJson(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    // Format: <fixture file>/<id>: <reason>
    private static Dictionary<string, string> ReadKnownFailures()
    {
        var failures = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (
            var line in File.ReadLines(
                Path.Combine(AppContext.BaseDirectory, "parity", "known-failures.txt")
            )
        )
        {
            if (line.Trim().Length == 0 || line[0] == '#')
            {
                continue;
            }

            var separator = line.IndexOf(':');
            Assert.True(separator > 0, "No reason in known-failures.txt: " + line);
            failures.Add(line.Substring(0, separator).Trim(), line.Substring(separator + 1).Trim());
        }

        return failures;
    }

    private sealed record FixtureCase(string Expression, string Markup, JsonElement Record);
}
