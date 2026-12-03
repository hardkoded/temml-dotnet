// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace Temml.Tests.UnitTest;

/// <summary>
/// Reads parse nodes and MathML nodes by their upstream property names, as the JavaScript tests do. A name matches a
/// dictionary key, or a property or field of any visibility regardless of case.
/// </summary>
internal sealed class TreeValue
{
    private const BindingFlags Declared =
        BindingFlags.Instance
        | BindingFlags.Public
        | BindingFlags.NonPublic
        | BindingFlags.DeclaredOnly;

    public TreeValue(object? value) => Value = value;

    public object? Value { get; }

    public bool IsDefined => Value != null;

    public bool IsTruthy =>
        Value switch
        {
            null => false,
            bool flag => flag,
            string text => text.Length > 0,
            int number => number != 0,
            double number => number != 0 && !double.IsNaN(number),
            _ => true,
        };

    public string Text =>
        Value switch
        {
            string text => text,
            Enum member => member.ToString().ToLowerInvariant(),
            _ => throw new InvalidOperationException("Not a string: " + Describe(Value)),
        };

    public double Number => Convert.ToDouble(Value, CultureInfo.InvariantCulture);

    public bool Bool =>
        Value is bool flag
            ? flag
            : throw new InvalidOperationException("Not a boolean: " + Describe(Value));

    public int Length => Value is string text ? text.Length : Items.Count();

    public IEnumerable<TreeValue> Items =>
        Value is IEnumerable sequence and not string
            ? sequence.Cast<object?>().Select(item => new TreeValue(item))
            : throw new InvalidOperationException("Not a list: " + Describe(Value));

    public IEnumerable<string> Strings => Items.Select(item => item.Text);

    public TreeValue this[int index] => Items.ElementAt(index);

    public TreeValue this[string name] =>
        TryGet(name)
        ?? throw new InvalidOperationException(Describe(Value) + " has no member " + name);

    public TreeValue? TryGet(string name)
    {
        if (Value == null)
        {
            return null;
        }

        if (Value is IDictionary dictionary)
        {
            return dictionary.Contains(name) ? new TreeValue(dictionary[name]) : null;
        }

        for (var type = Value.GetType(); type != null; type = type.BaseType)
        {
            var property = type.GetProperties(Declared)
                .FirstOrDefault(p => p.GetIndexParameters().Length == 0 && Matches(p.Name, name));
            if (property != null)
            {
                return new TreeValue(property.GetValue(Value));
            }

            var field = type.GetFields(Declared).FirstOrDefault(f => Matches(f.Name, name));
            if (field != null)
            {
                return new TreeValue(field.GetValue(Value));
            }
        }

        // A string-keyed dictionary that only implements the generic interfaces.
        var contains = Value.GetType().GetMethod("ContainsKey", new[] { typeof(string) });
        if (contains != null && (bool)contains.Invoke(Value, new object[] { name })!)
        {
            return new TreeValue(
                Value
                    .GetType()
                    .GetProperty("Item", new[] { typeof(string) })!
                    .GetValue(Value, new object[] { name })
            );
        }

        return null;
    }

    /// <summary>
    /// The stand-in for <c>JSON.stringify</c>: the whole state of a tree, without the source positions that
    /// <c>stripPositions</c> removes.
    /// </summary>
    public static string Serialize(object? value)
    {
        var builder = new StringBuilder();
        Append(builder, value, 0);
        return builder.ToString();
    }

    private static void Append(StringBuilder builder, object? value, int depth)
    {
        if (depth > 500)
        {
            throw new InvalidOperationException("The tree is too deep or contains a cycle.");
        }

        switch (value)
        {
            case null:
                builder.Append("null");
                return;
            case string text:
                builder.Append('"').Append(text).Append('"');
                return;
            case IFormattable formattable:
                builder.Append(formattable.ToString(null, CultureInfo.InvariantCulture));
                return;
            case bool or char:
                builder.Append(value);
                return;
            case Delegate:
                builder.Append("function");
                return;
            case IDictionary dictionary:
                builder.Append('{');
                foreach (
                    var key in dictionary
                        .Keys.Cast<object>()
                        .OrderBy(k => k.ToString(), StringComparer.Ordinal)
                )
                {
                    builder.Append(key).Append(':');
                    Append(builder, dictionary[key], depth + 1);
                    builder.Append(',');
                }

                builder.Append('}');
                return;
            case IEnumerable sequence:
                builder.Append('[');
                foreach (var item in sequence)
                {
                    Append(builder, item, depth + 1);
                    builder.Append(',');
                }

                builder.Append(']');
                return;
        }

        var type = value.GetType();
        builder.Append(type.Name).Append('{');
        for (
            var current = type;
            current != null && current != typeof(object);
            current = current.BaseType
        )
        {
            foreach (
                var field in current
                    .GetFields(Declared)
                    .OrderBy(f => f.Name, StringComparer.Ordinal)
            )
            {
                var name = MemberName(field.Name);
                if (!name.Equals("loc", StringComparison.OrdinalIgnoreCase))
                {
                    builder.Append(name).Append(':');
                    Append(builder, field.GetValue(value), depth + 1);
                    builder.Append(',');
                }
            }
        }

        builder.Append('}');
    }

    // "<Name>k__BackingField" and "_name" both stand for "Name".
    private static string MemberName(string name) =>
        name.Length > 0 && name[0] == '<'
            ? name.Substring(1, name.IndexOf('>') - 1)
            : name.TrimStart('_');

    private static bool Matches(string member, string name) =>
        MemberName(member).Equals(name, StringComparison.OrdinalIgnoreCase);

    private static string Describe(object? value) => value?.GetType().Name ?? "undefined";
}
