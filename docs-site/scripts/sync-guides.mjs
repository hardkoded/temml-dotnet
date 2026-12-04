import { readFile, writeFile } from "node:fs/promises";
import path from "node:path";
import { fileURLToPath } from "node:url";
import { renderTex } from "./render-tex.mjs";

const docsSite = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..");
const repoRoot = path.resolve(docsSite, "..");
const contentDir = path.join(docsSite, "src/content/docs");
const repo = "https://github.com/hardkoded/temml-dotnet";

const pages = [
    {
        source: "docs/articles/quickstart.md",
        output: "quickstart.md",
        title: "Quickstart",
        label: "Quickstart",
        target: "/quickstart/",
    },
    {
        source: "docs/articles/options.md",
        output: "options.md",
        title: "Options",
        label: "Options",
        target: "/options/",
    },
    {
        source: "docs/articles/errors.md",
        output: "errors.md",
        title: "Errors",
        label: "Errors",
        target: "/errors/",
    },
    {
        source: "docs/articles/macros-and-extensions.md",
        output: "macros-and-extensions.md",
        title: "Macros and extensions",
        label: "Macros and extensions",
        target: "/macros-and-extensions/",
    },
    {
        source: "docs/articles/dom.md",
        output: "dom.md",
        title: "DOM and auto-render",
        label: "DOM and auto-render",
        target: "/dom/",
    },
    {
        source: "docs/articles/styles-and-fonts.md",
        output: "styles-and-fonts.md",
        title: "Styles and fonts",
        label: "Styles and fonts",
        target: "/styles-and-fonts/",
    },
    {
        source: "docs/articles/security.md",
        output: "security.md",
        title: "Security",
        label: "Security",
        target: "/security/",
    },
    {
        source: "docs/articles/migrating.md",
        output: "migrating.md",
        title: "Migrating from upstream",
        label: "Migrating from upstream",
        target: "/migrating/",
    },
];

const pageTargets = new Map(pages.map((page) => [path.posix.basename(page.source), page.target]));

for (const page of pages) {
    const raw = await readFile(path.join(repoRoot, page.source), "utf8");
    const body = rewriteLinks(stripTitle(raw.replace(/^\uFEFF/, "").replace(/\r\n/g, "\n")));
    const description = describe(body);
    const frontmatter = [
        "---",
        `title: ${JSON.stringify(page.title)}`,
        `description: ${JSON.stringify(description)}`,
        `editUrl: ${JSON.stringify(`${repo}/edit/main/${page.source}`)}`,
        "sidebar:",
        `  label: ${JSON.stringify(page.label)}`,
        "---",
        "",
    ].join("\n");
    await writeFile(path.join(contentDir, page.output), `${frontmatter}${renderMathExamples(body, page.source).trim()}\n`);
}

console.log(`Synced ${pages.length} guide pages into ${path.relative(repoRoot, contentDir)}`);

/**
 * A `<!-- math: inline -->` or `<!-- math: display -->` comment in front of a `tex` block adds the
 * rendered MathML after the block. The markup comes from upstream Temml.
 */
function renderMathExamples(markdown, source) {
    const marker = /<!-- math: (inline|display) -->\n(```tex\n([\s\S]*?)\n```)/g;
    const result = markdown.replace(marker, (_, mode, block, tex) => {
        const markup = renderTex(tex, mode === "display");
        return `${block}\n\n<div class="math-output not-content">${markup}</div>`;
    });
    if (result.includes("<!-- math:")) throw new Error(`${source}: a math marker is not followed by a tex block.`);
    return result;
}

function stripTitle(markdown) {
    return markdown.replace(/^#\s+[^\n]*\n+/, "");
}

function describe(markdown) {
    const paragraph = markdown
        .split(/\n\s*\n/)
        .map((block) => block.trim())
        .find((block) => block && !block.startsWith("#") && !block.startsWith("```") && !block.startsWith("|") && !block.startsWith("<") && !block.startsWith("<!--"));
    const text = (paragraph ?? "Temml for .NET")
        .replace(/\[([^\]]+)\]\([^)]+\)/g, "$1")
        .replace(/[`*_]/g, "")
        .replace(/\s+/g, " ")
        .trim();
    return text.length > 160 ? `${text.slice(0, 157).trimEnd()}...` : text;
}

function rewriteLinks(markdown) {
    const withGuides = markdown.replace(/\[([^\]]+)\]\(([^)\s]+)\)/g, (full, text, href) => {
        if (/^[a-z][a-z0-9+.-]*:/i.test(href) || href.startsWith("#") || href.startsWith("/")) return full;
        const hashAt = href.indexOf("#");
        const file = hashAt >= 0 ? href.slice(0, hashAt) : href;
        const hash = hashAt >= 0 ? href.slice(hashAt) : "";
        const target = pageTargets.get(path.posix.basename(file));
        if (!target) return full;
        return `[${text}](${target}${hash})`;
    });
    return withGuides.replace(
        /href=(['"])\/examples\//g,
        `href=$1${repo}/blob/main/examples/`,
    );
}
