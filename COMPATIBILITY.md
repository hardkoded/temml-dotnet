# Compatibility

This port tracks [ronkok/Temml](https://github.com/ronkok/Temml).

| | |
| --- | --- |
| Upstream version | 0.14.1 |
| Upstream tag | `v0.14.1` |
| Upstream commit | `abf3a71` |

The release commit `abf3a71` ("Version 0.14.1") carries the tag, the sources, the tests, and `dist/`. Commits after the release are not ported, except these fixes:

- [`d25c50b`](https://github.com/ronkok/Temml/commit/d25c50b): an empty `\set`, `\Set`, or `\Braket` argument renders instead of failing.
- [`c34098f`](https://github.com/ronkok/Temml/commit/c34098f): in `Temml-Local.css`, `\overline` and `\underline` draw a border in Chromium and WebKit.
- [`bbc3a99`](https://github.com/ronkok/Temml/commit/bbc3a99): `MaxSize` limits `mm`, `cm`, `in`, and `px` sizes at their real length in points.
- [`e52a76f`](https://github.com/ronkok/Temml/commit/e52a76f): a base or script that builds several nodes, such as `\operatorname{ab}` in `2^\operatorname{ab}`, is wrapped in an `<mrow>`.
- [`a791f7e`](https://github.com/ronkok/Temml/commit/a791f7e): a horizontal brace or bracket with both a subscript and a superscript, such as `\overbrace{a}_2^3`, keeps one below and one above.
- [`eb93032`](https://github.com/ronkok/Temml/commit/eb93032): `\fcolorbox` with a color model, such as `\fcolorbox[rgb]{1,0,0}{0.8,1,0.8}{ab}`, takes the background color from the second argument.
- [`07a9ff1`](https://github.com/ronkok/Temml/commit/07a9ff1): an error in mhchem, such as in `\ce{A\bond{?}B}`, is a `ParseError`, so `ThrowOnError = false` shows it instead of throwing.
- [`6f26319`](https://github.com/ronkok/Temml/commit/6f26319): `\cancelto` colors the canceled content, and writes no `color:undefined` when there is no color.
- [`c4addc3`](https://github.com/ronkok/Temml/commit/c4addc3): `\mathrm` and `\mathit` keep all the digits of a number in a name, such as `\mathrm{IC50}`.
- [`36d5749`](https://github.com/ronkok/Temml/commit/36d5749): `Temml-Local.css` and `Temml-Libertinus.css` name the local fallback fonts by their CSS family names, `STIX Two Math` and `Noto Sans Math`.
- [`11c7ef9`](https://github.com/ronkok/Temml/commit/11c7ef9): `\overset` over an ordinary base, such as `\overset{x}{AB}`, builds a `<mover>` instead of a superscript.
- [`4bde470`](https://github.com/ronkok/Temml/commit/4bde470): bold `\varGamma`, `\varDelta`, etc., such as in `\mathbf{\varGamma}`, keep their letter.

## Scope

| Upstream | Here |
| --- | --- |
| Core (`renderToString`, parse and build trees, macros, symbols) | `Temml` |
| `render`, auto-render, `postProcess` | `Temml.AngleSharp` |
| `contrib/mhchem`, `contrib/physics`, `contrib/texvc` | Built into `Temml`, as in `dist/temml.cjs` |
| `dist` stylesheets and `Temml.woff2` | Embedded in `Temml`, read through `TemmlAssets` |
| `contrib/copy-tex` | Not ported. It only runs in a browser. |

The behavior and the markup follow upstream. The C# names are listed in [Migrating from upstream](docs/articles/migrating.md).

## Tests

Upstream's `test/unit-test.cjs` is ported, and golden fixtures compare the markup with upstream's `utils/temml.cjs`, built from the sources of upstream commit `4bde470`, the 0.14.1 release plus the fixes listed above (the manifest records it). Assertions that have no .NET equivalent are listed in [tests/parity/not-ported.md](tests/parity/not-ported.md). Fixtures that are expected to fail are listed in [tests/parity/known-failures.txt](tests/parity/known-failures.txt), which has no entries.

## Differences

- Where upstream fails with an error other than `ParseError` (for example `\char"`), the port throws an `InvalidOperationException`.
- Deeply nested input is rejected with `Maximum nesting depth exceeded`.
- `\includegraphics` escapes apostrophes in its URL and alternative text, and `\data` rejects characters that are not valid in an attribute name.
