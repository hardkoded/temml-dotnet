import { createRequire } from "node:module";

// Upstream's own bundle, from the npm package of the ported release. The examples on this site are
// rendered by it, not by the .NET port.
const temml = createRequire(import.meta.url)("temml/dist/temml.cjs");

/** Renders a TeX example to MathML, and fails the build when upstream reports an error. */
export function renderTex(tex, displayMode = false) {
    const markup = temml.renderToString(tex, { displayMode });
    if (markup.includes('class="temml-error"')) throw new Error(`Temml cannot render the example: ${tex}`);
    return markup;
}
