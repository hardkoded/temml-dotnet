// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using System.Collections.Concurrent;

namespace Temml;

/// <summary>
/// The builtin functions, environments, builders and macros, built once. Maps to src/functions.js,
/// src/environments.js and the registries of the define files.
/// </summary>
internal static class BuiltinRegistry
{
    static BuiltinRegistry()
    {
        var registrar = Register();
        Functions = registrar.Functions;
        Environments = registrar.Environments;
        GroupBuilders = registrar.GroupBuilders;
        Macros = new ConcurrentDictionary<string, TemmlMacro>(
            registrar.Macros,
            StringComparer.Ordinal
        );
    }

    internal static IReadOnlyDictionary<string, FunctionDefinition> Functions { get; }

    internal static IReadOnlyDictionary<string, EnvironmentDefinition> Environments { get; }

    internal static IReadOnlyDictionary<string, MathMLBuilder> GroupBuilders { get; }

    /// <summary>The global macros. TemmlRenderer.DefineMacro adds to it; rendering never writes to it.</summary>
    internal static ConcurrentDictionary<string, TemmlMacro> Macros { get; }

    // Later definitions replace earlier ones, so this is the order of the definitions in upstream's
    // dist/temml.cjs. tip.js and toggle.js are not imported by upstream 0.14.0.
    private static BuiltinRegistrar Register()
    {
        var registrar = new BuiltinRegistrar();
        AccentFunction.Register(registrar);
        AccentUnderFunction.Register(registrar);
        ArrowFunction.Register(registrar);
        CdEnvironment.Register(registrar);
        MacroDefinitions.Register(registrar);
        Mhchem.Register(registrar);
        Texvc.Register(registrar);
        Physics.Register(registrar);
        ArrayEnvironment.Register(registrar);
        BordermatrixFunction.Register(registrar);
        CancelToFunction.Register(registrar);
        CharFunction.Register(registrar);
        ColorFunction.Register(registrar);
        CrFunction.Register(registrar);
        DefFunction.Register(registrar);
        DelimiterFunction.Register(registrar);
        EncloseFunction.Register(registrar);
        EnvironmentFunction.Register(registrar);
        EnvTagFunction.Register(registrar);
        FontFunction.Register(registrar);
        GenfracFunction.Register(registrar);
        HBoxFunction.Register(registrar);
        HorizBracketFunction.Register(registrar);
        HtmlFunction.Register(registrar);
        IncludeGraphicsFunction.Register(registrar);
        KernFunction.Register(registrar);
        LabelFunction.Register(registrar);
        LapFunction.Register(registrar);
        MathFunction.Register(registrar);
        MathChoiceFunction.Register(registrar);
        MclassFunction.Register(registrar);
        MultiscriptFunction.Register(registrar);
        NotFunction.Register(registrar);
        OpFunction.Register(registrar);
        OperatorNameFunction.Register(registrar);
        OrdGroupFunction.Register(registrar);
        PhantomFunction.Register(registrar);
        PmbFunction.Register(registrar);
        RaiseFunction.Register(registrar);
        RefFunction.Register(registrar);
        ReflectFunction.Register(registrar);
        RelaxFunction.Register(registrar);
        RuleFunction.Register(registrar);
        SfracFunction.Register(registrar);
        SizingFunction.Register(registrar);
        SmashFunction.Register(registrar);
        SqrtFunction.Register(registrar);
        StylingFunction.Register(registrar);
        SupSubFunction.Register(registrar);
        SymbolsOpFunction.Register(registrar);
        SymbolsOrdFunction.Register(registrar);
        SymbolsSpacingFunction.Register(registrar);
        TagFunction.Register(registrar);
        TextFunction.Register(registrar);
        VCenterFunction.Register(registrar);
        VerbFunction.Register(registrar);
        return registrar;
    }
}
