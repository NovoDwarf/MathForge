# Writing and building documentation

The documentation serves developers who need to select an algorithm, integrate an API and understand its numerical and runtime contract.

## Content structure

| Content | Location | Purpose |
| --- | --- | --- |
| Getting started | `Documentation/getting-started/` | Installation, prerequisites and a minimal runnable example. |
| Concepts | `Documentation/concepts/` | Mathematical definitions, conventions, assumptions and distinctions between algorithms. |
| How-to guides | `Documentation/guides/` | One practical task per article, with required package, input contract, example and expected result. |
| Package guides | `Sources/MathForge.*/README.md` | Package responsibility, selected APIs, constraints and examples; shared with NuGet. |
| API reference | XML comments in the C# source | Exact member behavior, parameter meaning, return values and documented exceptions. |
| Contributor documentation | `Documentation/Architecture/` | Repository organization and documentation conventions. |

Register new conceptual articles in the corresponding `toc.yml`. Use a relative Markdown link for another article and a DocFX `xref` UID for a reference type. Keep package README links valid on both GitHub and the staged DocFX site.

## Write API contracts

Use XML comments on public types and members. Describe the observable contract, not the implementation line by line.

- `summary`: state the operation or represented mathematical object precisely.
- `typeparam`: explain the role of each generic parameter and any relevant domain.
- `param`: document units, accepted ranges, shapes, aliasing and whether the argument is mutated.
- `returns`: describe the returned value or ownership; specify sentinel values when applicable.
- `exception`: list actual exception types and triggering conditions verified in the implementation.
- `remarks`: describe assumptions, numerical stability, complexity or limitations where known.
- `see cref`: use compiler-resolved links to related API members.

For example, the summary of a lower-bound search should explain what boundary it returns, including its behavior when the input contains duplicate values. The name alone is not a contract.

Use present tense for behavior and imperative headings for procedures. Avoid broad claims about performance, precision, supported mathematical domains or security unless the implementation and tests support them.

## Examples

Keep runnable guide examples in `Documentation/examples/`. Use named regions in the guide verification program; the quickstart has its own entry point. Reference these sources from Markdown with DocFX code snippets instead of copying the same example.

Each example should illustrate a single operation and check an observable result where possible. Explain the required inputs and mathematical significance of the result in the article. Package README examples are short illustrations; update them when the relevant API changes.

## Local verification

From the repository root, with the .NET 10 and 11 SDKs and Python 3 installed:

```sh
dotnet build MathForge.CI.slnx -c Release -p:GenerateDocumentationFile=true
cd Documentation
dotnet tool restore
python build.py --verify-examples
python -m http.server 8080 --bind 127.0.0.1 --directory _site
```

Open [http://127.0.0.1:8080/](http://127.0.0.1:8080/).

The tool manifest pins the DocFX version. The build stages the runtime DLL and XML files for `net11.0` from the release project list (`.github/scripts/release-projects.txt`), together with the Markdown articles and compiler references. Compiler tools and deferred projects are represented by package guides instead of generated runtime member pages. The CI solution still validates unchanged and deferred libraries.

Verify that new links resolve, examples execute and the generated pages accurately describe the current API. Do not commit generated `_site` files.

## Further reading

- [DocFX: C# XML documentation](https://dotnet.github.io/docfx/spec/triple_slash_comments_spec.html)
- [DocFX: Markdown and code snippets](https://dotnet.github.io/docfx/docs/markdown.html)
- [DocFX: Links and cross-references](https://dotnet.github.io/docfx/docs/links-and-cross-references.html)
- [Microsoft Learn technical writing guide](https://learn.microsoft.com/en-us/contribute/content/style-quick-start)
- [Microsoft reference documentation guide](https://learn.microsoft.com/en-us/style-guide/developer-content/reference-documentation)

The release workflow publishes the site to GitHub Pages following package publication on stable release tags only. Local builds do not deploy the site.
