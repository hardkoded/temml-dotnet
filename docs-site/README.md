# Temml for .NET docs

The documentation site is [Astro Starlight](https://starlight.astro.build/). The published site is [https://www.hardkoded.com/temml-dotnet/](https://www.hardkoded.com/temml-dotnet/).

## Preview locally

From this directory:

```bash
npm ci
npm run api
npm run dev
```

Open http://localhost:4321/temml-dotnet/ . The path includes `/temml-dotnet/` because that is the base path on hardkoded.com.

The site root is a marketing page (`src/pages/index.astro`), not the Starlight home. Documentation starts at `/docs/`.

`npm run dev` and `npm run build` copy `docs/articles/` into the site before Astro starts. Edit the articles in `docs/articles/`. The copies under `src/content/docs/` are generated. The documentation index at `src/content/docs/docs/index.mdx` and the release notes under `src/content/docs/releases/` are edited by hand. A new guide needs an entry in `scripts/sync-guides.mjs`, in the sidebar in `astro.config.mjs`, and in `.gitignore`.

The rendered examples come from upstream Temml, from the `temml` npm package pinned to the ported release. In a guide, a `<!-- math: inline -->` or `<!-- math: display -->` comment in front of a `tex` block adds the MathML after the block. In an `.mdx` page and on the landing page, use `src/components/Tex.astro` or `scripts/render-tex.mjs`. The stylesheet and font are the ones in `src/Temml/Assets`.

Search is built with the production output:

```bash
npm run build
npm run preview
```

## Regenerate the API reference

The API pages are generated. They are not edited by hand.

```bash
npm run api
```

That needs the .NET 10 SDK. It restores the local DocFX tool (`dotnet-tools.json`, DocFX 2.80.1), runs `docfx metadata` on `src/Temml` and `src/Temml.AngleSharp` (`net10.0`), and writes Markdown into `src/content/docs/api/`. Commit the generated pages and `src/generated/api-sidebar.json`. Vercel builds the site from the committed pages.

`npm run api -- --skip-metadata` rebuilds the Markdown from `docs-site/.api-yaml` without running DocFX again.

## Hosting

`.github/workflows/docs.yml` only builds and checks this site. It runs on every pull request and on every push to `main`, and uploads the build as a workflow artifact. It does not deploy. Vercel is the host: a project at `temml-dotnet.vercel.app` with `docs-site` as its root directory, which the Vercel Git integration publishes on push to `main`. The main hardkoded.com site rewrites `/temml-dotnet` to that project. `vercel.json` maps those paths back to the build output.
