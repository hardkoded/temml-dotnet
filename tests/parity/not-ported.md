# Upstream tests that are not ported

Upstream is [ronkok/Temml](https://github.com/ronkok/Temml) 0.14.0 (commit `ac68f15`). The tag holds only `contrib/` and
`dist/`, so the tests come from its parent commit `4ffdf0e`, which has the same `dist/`. The golden fixtures are the exception: `tools/generate-fixtures.cjs` builds upstream's `utils/temml.cjs` from the sources of commit `123a830` with `aa22ee8`, `ee22647` and `12b516b` cherry-picked, then embeds the extensions with `insertPlugins.js`. See the header of that script.

Every assertion title of `test/unit-test.cjs` is a test method under `tests/Temml.Tests/UnitTest`. The file has no
`describe` blocks, so the classes group neighboring titles by subject.

## Whole files

| Upstream file | Reason |
| --- | --- |
| `test/*-tests.md` | Pages for visual inspection. Their formulas are golden fixtures, compared with upstream's markup. |
| `test/Investigate.html`, `test/repl.html`, `test/main.css` | Browser pages without assertions. |
| `test/processTests.js`, `test/temml.js`, `test/temmlPostProcess.js` | Build output and helpers of those pages. |
| `contrib/copy-tex` | Browser only, not part of the port. |

## Single assertions

| Upstream test | Assertion | Reason |
| --- | --- | --- |
| A parser should throw an error when the expression is of the wrong type | an array, an object and a number do not parse | The C# parameter is a `string`. `undefined` and `null` are one `null` test. |
| __defineSymbol should accept dangerous-looking keys without polluting Object.prototype | the three checks of `Object.prototype` | .NET objects have no prototype. The `DefineSymbol` calls run. |
| Settings should strip prototype-polluting keys from user-supplied macros | `__proto__` and `constructor` are removed from the macros, which get a `null` prototype, and `Object.prototype` is unchanged | They are ordinary dictionary keys. The render with those macros is checked. |

## Assertions that are checked differently

| Upstream test | Difference |
| --- | --- |
| Symbol lookup should ignore Object.prototype properties; \\newcommand/\\renewcommand should not mistake a polluted Object.prototype key for an existing symbol; Settings should not inherit settings from a polluted Object.prototype | Nothing is polluted. The same inputs and expected results are checked. |
| Symbol lookup should ignore Object.prototype properties (`\\text{\\temmlProtoPollutionTest}` does not parse) | Upstream fails only because the polluted key is found in its table of functions. The port parses the input with `ThrowOnError`. |
| An invalid function name should throw when throwOnError is true | Upstream passes a function to `toNotParse`, which fails whatever the input. The port parses the input with `ThrowOnError`. |
| A parser taking String objects should ... | .NET has no `String` objects; plain strings are used. |
| Tests that read parse nodes or MathML nodes | `TreeValue` reads members by their upstream names with reflection. |
| `toParseLike`, `toBuildLike` | Instead of `JSON.stringify`, the whole state of both trees is compared, without source positions. |

## Fixtures

`tests/Temml.Tests/Fixtures/manifest.json` lists under `skipped` the inputs on which upstream itself fails with an error
other than `ParseError` (for example `\char"` when rendered). They have no fixture.

`definePreamble`, `render`, `renderMathInElement` and `postProcess` have no golden fixtures.
