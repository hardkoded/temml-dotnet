// @ts-check
import { defineConfig } from "astro/config";
import starlight from "@astrojs/starlight";
import { satteri } from "@astrojs/markdown-satteri";
import { baseLinksPlugin } from "./src/base-links.mjs";
import { siteBase, siteOrigin } from "./site.mjs";
import apiSidebar from "./src/generated/api-sidebar.json";

// https://astro.build/config
export default defineConfig({
    site: siteOrigin,
    base: siteBase,
    trailingSlash: "always",
    markdown: {
        processor: satteri({
            mdastPlugins: [baseLinksPlugin()],
        }),
    },
    integrations: [
        starlight({
            title: "Temml for .NET",
            description:
                "Convert TeX math to MathML in .NET. Unofficial community .NET port of Temml.",
            logo: {
                src: "./src/assets/logo.png",
                alt: "Hardkoded",
            },
            favicon: "/favicon.png",
            customCss: [
                "@fontsource/inter/400.css",
                "@fontsource/inter/500.css",
                "@fontsource/inter/600.css",
                "@fontsource/inter/700.css",
                "@fontsource/dm-mono/400.css",
                // Upstream's stylesheet and font, as the package embeds them, for the rendered examples.
                "../src/Temml/Assets/Temml-Local.css",
                "./src/styles/custom.css",
            ],
            expressiveCode: {
                themes: ["github-light", "github-dark"],
                useStarlightDarkModeSwitch: true,
                useStarlightUiThemeColors: true,
            },
            social: [
                { icon: "github", label: "GitHub", href: "https://github.com/hardkoded/temml-dotnet" },
            ],
            editLink: {
                baseUrl: "https://github.com/hardkoded/temml-dotnet/edit/main/docs-site/src/content/docs/",
            },
            credits: false,
            components: {
                Footer: "./src/components/Footer.astro",
                Head: "./src/components/Head.astro",
            },
            sidebar: [
                { label: "Docs", slug: "docs" },
                {
                    label: "Guides",
                    items: [
                        { label: "Quickstart", slug: "quickstart" },
                        { label: "Options", slug: "options" },
                        { label: "Errors", slug: "errors" },
                        { label: "Macros and extensions", slug: "macros-and-extensions" },
                        { label: "DOM and auto-render", slug: "dom" },
                        { label: "Styles and fonts", slug: "styles-and-fonts" },
                        { label: "Security", slug: "security" },
                        { label: "Migrating from upstream", slug: "migrating" },
                    ],
                },
                {
                    label: "Releases",
                    items: [
                        { label: "Overview", slug: "releases" },
                        { label: "v0.1.0", slug: "releases/v0-1-0" },
                    ],
                },
                {
                    label: "API",
                    collapsed: true,
                    items: apiSidebar,
                },
            ],
        }),
    ],
});
