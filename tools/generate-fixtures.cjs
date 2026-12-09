#!/usr/bin/env node
// Generates the golden fixtures of tests/Temml.Tests from upstream Temml. Plain Node 20 or later, no npm packages.
//
//   node tools/generate-fixtures.cjs <upstream-checkout> [output-directory] [commit]
//
// The checkout is an upstream Temml commit after 0.14.0 (the version number stays 0.14.0 until the next
// release). Upstream commits utils/temml.cjs only now and then, so it can lag behind src/. Build it from
// the checkout's own sources first, in a copy so the clone stays clean. The build has two steps, the same
// two as upstream's `yarn build`: rollup, then insertPlugins.js, which embeds the extensions (mhchem, texvc,
// physics) into utils/temml.cjs. Without the second step \ce, \qotherwise and the \triDash family are
// missing from the fixtures.
//
//   mkdir temml-src && git -C <temml-clone> archive <commit> | tar -x -C temml-src
//   cd temml-src && npm i --no-save rollup@4 && npx rollup --config ./utils/rollupConfig.mjs
//   node utils/insertPlugins.js
//   node <this-repo>/tools/generate-fixtures.cjs temml-src
//
// Pass the commit you used as the third argument to record it in manifest.json.
//
// Baseline of the committed fixtures: upstream abf3a71 (0.14.1, main after 48ae605), with the version string
// 0.14.1 replaced by 0.14.0 in the build copy (sed -i 's/0\.14\.1/0.14.0/' utils/temml.cjs src/postProcess.js
// after insertPlugins.js), because the port stays at 0.14.0. Building it as above reproduces every .jsonl
// file byte for byte. Only buildSha256 differs, because it hashes the build output, which depends on the
// rollup version.

"use strict";

const fs = require("fs");
const path = require("path");
const crypto = require("crypto");
const Module = require("module");

const VERSION = "0.14.0";

if (process.argv.length < 3) {
  console.error("usage: node tools/generate-fixtures.cjs <upstream-checkout> [output-directory] [commit]");
  process.exit(2);
}
const upstream = path.resolve(process.argv[2]);
const output = path.resolve(
  process.argv[3] || path.join(__dirname, "..", "tests", "Temml.Tests", "Fixtures")
);

const read = (...parts) => fs.readFileSync(path.join(upstream, ...parts), "utf8").replace(/\r\n/g, "\n");
const distSource = read("utils", "temml.cjs");

// A private copy of utils/temml.cjs that also exposes its registries.
function loadTemml() {
  const filename = path.join(upstream, "utils", "temml.cjs");
  const instance = new Module(filename);
  instance.filename = filename;
  instance._compile(
    distSource +
      "\n;module.exports.__registries = { _functions, _environments, _macros, symbols };\n",
    filename
  );
  return instance.exports;
}

const temml = loadTemml();
if (temml.version !== VERSION) {
  throw new Error("utils/temml.cjs is version " + temml.version + ", expected " + VERSION);
}

// ---------------------------------------------------------------------------------------------
// Collecting expressions

const cases = new Map(); // key -> { source, tex, options }

function stable(value) {
  if (Array.isArray(value)) {
    return value.map(stable);
  }
  if (value !== null && typeof value === "object") {
    const result = {};
    for (const key of Object.keys(value).sort()) {
      result[key] = stable(value[key]);
    }
    return result;
  }
  return value;
}

// A lone surrogate cannot be read back by System.Text.Json.
const wellFormed = (text) => text.isWellFormed();

function addCase(source, tex, options = {}) {
  if (typeof tex !== "string" || !wellFormed(tex)) {
    return;
  }
  const normalized = stable(options);
  const key = JSON.stringify([tex, normalized]);
  if (!cases.has(key)) {
    const id = crypto.createHash("sha256").update(key).digest("hex").slice(0, 12);
    cases.set(key, { id, source, tex, options: normalized });
  }
}

// test/*-tests.md, converted with upstream's own Markdown converter. Every formula it renders is recorded.
function collectMarkdownTests() {
  const hurmet = require(path.join(upstream, "utils", "hurmet.cjs"));
  const names = ["katex", "mhchem", "mozilla", "wiki", "LaTeXML", "environment"];
  for (const name of names) {
    const recorder = loadTemml();
    const render = recorder.renderToString;
    let count = 0;
    recorder.renderToString = (tex, options) => {
      count += 1;
      addCase(name.toLowerCase(), tex.replace(/\r\n/g, "\n"));
      return render(tex, options);
    };
    globalThis.temml = recorder;
    hurmet.md2html(read("test", name + "-tests.md"), true);
    delete globalThis.temml;
    if (count === 0) {
      throw new Error("No formulas found in " + name + "-tests.md");
    }
  }
}

// The options of a unit-test call that differ from Temml's defaults. Returns null when they cannot be serialized.
function portableOptions(settings) {
  const options = {};
  if (!settings) {
    return options;
  }
  for (const name of ["displayMode", "annotate", "leqno", "xml", "colorIsTextColor", "strict"]) {
    if (settings[name]) {
      options[name] = true;
    }
  }
  if (typeof settings.trust === "function") {
    return null;
  }
  if (settings.trust) {
    options.trust = true;
  }
  if (settings.wrap === "tex" || settings.wrap === "=") {
    options.wrap = settings.wrap;
  }
  if (settings.errorColor !== undefined && settings.errorColor !== "#b22222") {
    options.errorColor = settings.errorColor;
  }
  if (Array.isArray(settings.maxSize) && settings.maxSize.some(Number.isFinite)) {
    if (!settings.maxSize.every(Number.isFinite)) {
      return null;
    }
    options.maxSize = [...settings.maxSize];
  }
  if (settings.maxExpand !== undefined && settings.maxExpand !== 1000) {
    if (!Number.isFinite(settings.maxExpand)) {
      return null;
    }
    options.maxExpand = settings.maxExpand;
  }
  const macros = Object.entries(settings.macros || {});
  if (macros.length > 0) {
    if (!macros.every(([, body]) => typeof body === "string")) {
      return null;
    }
    options.macros = Object.fromEntries(macros);
  }
  return options;
}

// Every expression that test/unit-test.cjs hands to Temml, recorded while the file runs.
function collectUnitTests() {
  const recorder = loadTemml();
  const record = (original) => (tex, settings) => {
    if (typeof tex === "string") {
      const options = portableOptions(settings);
      if (options !== null) {
        addCase("unit-test", tex, options);
      }
    }
    return original(tex, settings);
  };
  const wrapper = {
    ...recorder,
    renderToString: record(recorder.renderToString),
    __parse: record(recorder.__parse),
    __renderToMathMLTree: record(recorder.__renderToMathMLTree),
    definePreamble: record(recorder.definePreamble),
  };
  const log = [];
  const fakeConsole = { log: (...args) => log.push(args.join(" ")), warn() {}, error() {} };
  const run = new Function("require", "console", read("test", "unit-test.cjs"));
  run(() => wrapper, fakeConsole);
  if (!log.includes("Number of failures: 0")) {
    throw new Error("test/unit-test.cjs does not pass against utils/temml.cjs:\n" + log.join("\n"));
  }
}

const entities = { amp: "&", lt: "<", gt: ">", quot: '"', apos: "'" };
const decodeEntities = (text) =>
  text.replace(/&(#x[0-9a-fA-F]+|#[0-9]+|amp|lt|gt|quot|apos);/g, (match, name) => {
    if (name[0] !== "#") {
      return entities[name];
    }
    return String.fromCodePoint(
      name[1] === "x" ? parseInt(name.slice(2), 16) : parseInt(name.slice(1), 10)
    );
  });

// The examples of the supported-functions pages.
function collectDocs() {
  for (const [source, file] of [
    ["supported", "supported.html"],
    ["support-table", "support_table.html"],
  ]) {
    const html = read("site", "docs", "en", file);
    for (const match of html.matchAll(/data-entry=(?:"([^"]*)"|'([^']*)')/g)) {
      addCase(source, decodeEntities(match[1] !== undefined ? match[1] : match[2]));
    }
  }
}

// Every function, environment, macro and symbol of utils/temml.cjs that none of the expressions above uses.
function collectCoverage() {
  const { _functions, _environments, _macros, symbols } = loadTemml().__registries;
  const corpus = [...cases.values()].map((item) => item.tex).join("\n");

  const commands = new Set(corpus.match(/\\(?:[a-zA-Z@]+\*?|[^a-zA-Z@])/g));
  for (const command of [...commands]) {
    if (command.endsWith("*") && command.length > 2) {
      commands.add(command.slice(0, -1));
    }
  }
  const environments = new Set(
    [...corpus.matchAll(/\\begin\s*\{([^}]*)\}/g)].map((match) => match[1])
  );
  const used = (name) => (name.startsWith("\\") ? commands.has(name) : corpus.includes(name));

  // The first candidate that renders without an error.
  const addFirstWorking = (source, candidates) => {
    for (const options of [{}, { displayMode: true }, { trust: true }]) {
      for (const tex of candidates) {
        try {
          temml.renderToString(tex, { ...options, throwOnError: true });
        } catch (error) {
          continue;
        }
        addCase(source, tex, options);
        return;
      }
    }
    addCase(source, candidates[0]); // keeps the error markup covered
  };

  const shapes = (name) => {
    const space = /[a-zA-Z]$/.test(name) ? name + " " : name;
    return [
      name + "{a}{b}{c}",
      name + "{a}{b}",
      name + "{a}",
      "x " + space + "y",
      name,
      space + "x",
      name + "{red}{x}",
      name + "{1em}{x}",
      name + "{1em}",
      name + "[b]{a}",
      name + "{x}{1em}{2em}",
      name + "[1em]{2em}{3em}",
      name + "(a)",
      "\\left( a " + space + "| b \\right)",
      "\\sum" + space + "_1^2",
      "\\begin{array}{c} a \\\\ " + space + " b \\end{array}",
      name + "{a}{b}{c}{d}",
      name + "{}{}{1pt}{0}{a}{b}",
      "\\text{a " + space + "b}",
      "\\text{" + name + "{a}}",
      name + "{https://temml.org/}{x}",
      name + "{https://temml.org/}",
    ];
  };

  for (const name of [...Object.keys(_functions), ...Object.keys(_macros)].sort()) {
    if (name.startsWith("\\") && !used(name)) {
      addFirstWorking("coverage", shapes(name));
    }
  }

  for (const name of Object.keys(_environments).sort()) {
    if (!environments.has(name)) {
      const begin = "\\begin{" + name + "}";
      const end = "\\end{" + name + "}";
      addFirstWorking("coverage", [
        begin + " a & b \\\\ c & d " + end,
        begin + "{cc} a & b \\\\ c & d " + end,
        begin + "{2} a &= b & c &= d \\\\ e &= f & g &= h " + end,
        begin + " a &= b \\\\ c &= d " + end,
        begin + " a \\\\ b " + end,
        "\\sum_{" + begin + " a \\\\ b " + end + "}",
        begin + "{c} a \\\\ b " + end,
        begin + " a " + end,
      ]);
    }
  }

  for (const mode of ["math", "text"]) {
    for (const name of Object.keys(symbols[mode]).sort()) {
      if (!used(name) && wellFormed(name)) {
        const space = /[a-zA-Z]$/.test(name) ? name + " " : name;
        addFirstWorking(
          "symbols",
          mode === "math"
            ? ["a " + space + "b", name, name + "{a}", "\\left" + name + " a \\right."]
            : ["\\text{a " + space + "b}", "\\text{" + name + "{a}}"]
        );
      }
    }
  }
}

// Inputs that upstream rejects, or that need escaping.
function collectExtras() {
  const inputs = [
    "\\frac{a}",
    "x^",
    "x_",
    "x^a^b",
    "x_a_b",
    "{",
    "}",
    "\\left( x",
    "x \\right)",
    "\\begin{matrix} a",
    "\\begin{matrix} a \\end{pmatrix}",
    "\\begin{nonsense} a \\end{nonsense}",
    "\\notacommand",
    "\\sqrt",
    "\\color{notacolor}{x}",
    "\\rule{1xx}{2em}",
    "\\def\\x{\\x} \\x",
    "\\includegraphics{x.png}",
    "\\href{javascript:alert(1)}{x}",
    "\\url{https://temml.org/?a=1&b=<2>}",
    "\\text{<script>alert('x')</script> & \"quotes\"}",
    "a < b > c \\& d",
    "\\html@mathml{a}{b}",
    "\\class{a\" onload=\"x}{y}",
    "\\id{a<b}{y}",
    "\\style{color: red\" x=\"1}{y}",
    "\\data{a=1, b=\"2}{y}",
    "abcdefghijklmnopqrstuvwxyz \\notacommand abcdefghijklmnopqrstuvwxyz",
    "x + y \\frac",
    "\\tag{1} \\tag{2} x",
    "\\verb|a b|",
    "\\verb*|a b|",
    "\\char\"41",
    "\\@binrel",
    "$x$",
    "\\(x\\)",
    "",
    " ",
    "%comment",
  ];
  for (const tex of inputs) {
    addCase("extra", tex);
    addCase("extra", tex, { trust: true });
  }
}

collectMarkdownTests();
collectUnitTests();
collectDocs();
collectExtras();
collectCoverage();

// ---------------------------------------------------------------------------------------------
// Rendering

// Option sets rendered for every case.
const commonSets = {
  display: { displayMode: true },
  strict: { strict: true },
  trust: { trust: true },
  colorIsTextColor: { colorIsTextColor: true },
};

// Option sets rendered for a sample of the cases: [options, applies].
const sampledSets = {
  annotate: [{ annotate: true }, (item, index) => index % 10 === 0],
  xml: [{ xml: true }, (item, index) => index % 10 === 1],
  wrapTex: [{ wrap: "tex" }, (item, index) => index % 4 === 2 || item.source === "katex"],
  wrapEquals: [{ wrap: "=" }, (item, index) => index % 4 === 3 || item.source === "wiki"],
  leqno: [
    { displayMode: true, leqno: true },
    (item, index) =>
      index % 20 === 4 || /\\tag|\{(align|equation|gather|alignat|multline)\}/.test(item.tex),
  ],
  combined: [
    { annotate: true, displayMode: true, wrap: "tex", xml: true },
    (item, index) => index % 25 === 5,
  ],
  errorColor: [{ errorColor: "#123456" }, (item, index, failed) => failed],
  maxSize: [{ maxSize: [0.5, 0.5] }, (item) => /\d\s*(em|ex|pt|mu|pc|in|cm|mm|bp|px)/.test(item.tex)],
  maxExpand: [
    { maxExpand: 3 },
    (item, index) =>
      index % 20 === 6 || /\\([gex]?def|(re|provide)?newcommand|let)(?![a-zA-Z])/.test(item.tex),
  ],
};

function clone(options) {
  const copy = { ...options };
  if (options.macros) {
    copy.macros = { ...options.macros };
  }
  if (options.maxSize) {
    copy.maxSize = [...options.maxSize];
  }
  return copy;
}

// Upstream prints its strict-mode warnings.
console.log = console.warn = console.error = () => {};
const print = (line) => process.stdout.write(line + "\n");

function render(renderer, tex, options) {
  let result;
  try {
    result = { markup: renderer.renderToString(tex, clone(options)) };
  } catch (error) {
    if (error instanceof renderer.ParseError) {
      result = {
        error: error.message,
        position: error.position === undefined ? null : error.position,
      };
    } else {
      return { crash: error.constructor.name + ": " + error.message };
    }
  }
  return wellFormed(result.markup ?? result.error) ? result : { crash: "lone surrogate in output" };
}

function renderCase(renderer, item, index, skipped) {
  const base = { ...item.options };
  delete base.throwOnError;
  const name = item.source + "/" + item.id + " " + JSON.stringify(item.tex);

  const first = render(renderer, item.tex, base);
  if (first.markup === undefined) {
    skipped.push(name + ": " + (first.crash || first.error));
    return null;
  }

  const record = { id: item.id, tex: item.tex };
  if (Object.keys(base).length > 0) {
    record.options = base;
  }
  record.markup = first.markup;

  // null means "the same as markup".
  const sets = {};
  const add = (set, options) => {
    const result = render(renderer, item.tex, { ...base, ...options });
    if (result.markup === undefined) {
      skipped.push(name + " [" + set + "]: " + (result.crash || result.error));
    } else {
      sets[set] = result.markup === first.markup ? null : result.markup;
    }
  };
  for (const [set, options] of Object.entries(commonSets)) {
    add(set, options);
  }
  const failed = first.markup.includes('class="temml-error"');
  for (const [set, [options, applies]] of Object.entries(sampledSets)) {
    if (applies(item, index, failed)) {
      add(set, options);
    }
  }
  record.sets = sets;

  // throwOnError: true either throws a ParseError or changes nothing.
  const thrown = render(renderer, item.tex, { ...base, throwOnError: true });
  if (thrown.error !== undefined) {
    record.error = { message: thrown.error, position: thrown.position };
  } else if (thrown.markup !== first.markup) {
    throw new Error("throwOnError changed the markup of " + name);
  }
  return record;
}

const items = [...cases.values()];

function renderAll(order) {
  const renderer = loadTemml();
  const skipped = [];
  const records = new Array(items.length);
  for (const index of order) {
    records[index] = renderCase(renderer, items[index], index, skipped);
  }
  return { records, skipped: skipped.sort() };
}

const forward = renderAll([...items.keys()]);
// Rendering must not depend on what was rendered before, or the fixtures could not be checked one by one.
const backward = renderAll([...items.keys()].reverse());
if (JSON.stringify(forward) !== JSON.stringify(backward)) {
  const index = forward.records.findIndex(
    (record, i) => JSON.stringify(record) !== JSON.stringify(backward.records[i])
  );
  throw new Error("Output depends on rendering order: " + JSON.stringify(items[index]));
}

const setOptions = { ...commonSets };
for (const [set, [options]] of Object.entries(sampledSets)) {
  setOptions[set] = options;
}

const files = new Map();
let total = 0;
let renderings = 0;
items.forEach((item, index) => {
  const record = forward.records[index];
  if (record !== null) {
    if (!files.has(item.source)) {
      files.set(item.source, []);
    }
    files.get(item.source).push(JSON.stringify(record));
    total += 1;
    renderings += 2 + Object.keys(record.sets).length;
  }
});

fs.mkdirSync(output, { recursive: true });
for (const stale of fs.readdirSync(output)) {
  if (stale.endsWith(".jsonl") && !files.has(stale.slice(0, -".jsonl".length))) {
    fs.unlinkSync(path.join(output, stale));
  }
}
for (const [source, lines] of files) {
  fs.writeFileSync(path.join(output, source + ".jsonl"), lines.join("\n") + "\n");
  print(source.padEnd(16) + lines.length);
}
const manifest = {
  upstream: "https://github.com/ronkok/Temml",
  version: VERSION,
  commit: process.argv[4] || null,
  buildSha256: crypto.createHash("sha256").update(distSource).digest("hex"),
  cases: total,
  renderings,
  optionSets: setOptions,
  // Inputs on which upstream throws something other than a ParseError.
  skipped: forward.skipped,
};
fs.writeFileSync(path.join(output, "manifest.json"), JSON.stringify(manifest, null, 2) + "\n");
print("cases " + total + ", renderings " + renderings + ", skipped " + forward.skipped.length);
for (const line of forward.skipped.slice(0, 40)) {
  print("  skipped " + line.slice(0, 200));
}
