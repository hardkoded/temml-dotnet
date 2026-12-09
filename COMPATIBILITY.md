# Compatibility

This port tracks [ronkok/Temml](https://github.com/ronkok/Temml).

| | |
| --- | --- |
| Upstream version | 0.14.0 |
| Upstream tag | `v0.14.0` |
| Upstream commit | `ac68f15` |

The release commit that carries the tag holds only `dist/` and `contrib/`. The sources, tests, and documentation of the release are in its parent, `4ffdf0e` ("Version 0.14.0"). Commits after the release are not ported.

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

Upstream's `test/unit-test.cjs` is ported, and golden fixtures compare the markup with upstream's `utils/temml.cjs`, built from the sources of upstream commit `abf3a71` (the manifest records it; its version number is patched back to 0.14.0). The fixtures are the only thing that follows a post-0.14.0 upstream commit: they carry its new test cases, such as the `\bordermatrix` top-left case, and the port's rendering matches them. Assertions that have no .NET equivalent are listed in [tests/parity/not-ported.md](tests/parity/not-ported.md). Fixtures that are expected to fail are listed in [tests/parity/known-failures.txt](tests/parity/known-failures.txt), which has no entries.

## Differences

- Where upstream fails with an error other than `ParseError` (for example `\char"`), the port throws an `InvalidOperationException`.
- Deeply nested input is rejected with `Maximum nesting depth exceeded`.
- `\includegraphics` escapes apostrophes in its URL and alternative text, and `\data` rejects characters that are not valid in an attribute name.
