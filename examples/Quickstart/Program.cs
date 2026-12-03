// Copyright (c) 2020 Ron Kok
// Copyright (c) 2026 Darío Kondratiuk
// SPDX-License-Identifier: MIT

using Temml;

#region render-to-string
var mathml = TemmlRenderer.RenderToString(@"c = \pm\sqrt{a^2 + b^2}");

Console.WriteLine(mathml); // <math>...</math>
#endregion

#region display-mode
var display = TemmlRenderer.RenderToString(
    @"\sum_{k=1}^{n} k = \frac{n(n+1)}{2}",
    new TemmlOptions { DisplayMode = true }
);

Console.WriteLine(display); // <math display="block" ...>...</math>
#endregion

#region mathml-tree
var tree = TemmlRenderer.RenderToMathMLTree(@"e^{i\pi} + 1 = 0");
tree.Classes.Add("euler");

Console.WriteLine(tree.ToMarkup()); // <math class="euler">...</math>
#endregion
