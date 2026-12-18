# Project rules for Claude

## What this repository is

`FibonacciHeap` is a small C# class library (NuGet package) that implements a Fibonacci heap.
There is no application, no service and no UI, just the library plus its unit tests.

Layout:

- `src/FibonacciHeap/` - the library itself
  - `FibonacciHeap.cs` - the heap (push, pop, decrease key, private `Cut` and `Merge`)
  - `IFibonacciHeap.cs` - the public interface
  - `HeapNode.cs` - the node type, created only through `HeapNode.MakeNew`
  - `EmptyHeapException.cs`, `EnumerableExtensions.cs` - supporting public types
  - `GlobalUsings.cs` - global usings, on top of `ImplicitUsings`
- `src/FibonacciHeap.Tests/` - MSTest test project (`FibonacciHeapTests`, `ReversedIntComparer`)
- `src/FibonacciHeap.sln`, `src/FibonacciHeap.sln.DotSettings`, `src/.editorconfig` - solution and
  formatting rules
- `Changelog.md`, `README.md`, `License.txt` - repository documentation

## Build and test

Target frameworks are `net10.0` and `net11.0`, `TreatWarningsAsErrors` is on, so every warning breaks the build.

```powershell
dotnet restore src/FibonacciHeap.sln --source https://api.nuget.org/v3/index.json
dotnet build src/FibonacciHeap.sln --no-restore
dotnet test src/FibonacciHeap.sln --no-restore
```

The explicit `--source` matters: this machine has additional NuGet feeds registered globally
(Telerik, DevExpress, an internal feed, GitHub packages), and the repository has no `nuget.config`
of its own. A plain `dotnet restore` fails with `NU1301` on those feeds. `dotnet test` does not
accept `--source`, so restore once with the source and then run build and test with `--no-restore`.

## Code conventions

Follow the style that is already in the files, it is applied consistently everywhere:

- Every file starts with the `// ---...` copyright header block (`company="Hämmer Electronics"`,
  `<copyright file="...">` and a `<summary>` matching the type summary).
- File scoped namespaces, four spaces, CRLF, UTF-8 (see `src/.editorconfig`).
- XML documentation on every type and member, including private ones and test methods.
  Interface implementations additionally carry `<inheritdoc cref="..."/>` and `<seealso cref="..."/>`.
- Members are always qualified with `this.` (enforced as a warning by the editorconfig).
- Nullable reference types are enabled, so guard or annotate instead of switching the feature off.
- Usings belong in `GlobalUsings.cs`, not at the top of individual files.
- Test methods are named after what they check, for example `PopIntegersReturnsProperMinimum`,
  and use MSTest (`[TestClass]`, `[TestMethod]`, `Assert`, `CollectionAssert`).

The public API is a shipped NuGet package: adding or renaming public members is a breaking change
and belongs in the changelog, not in a drive-by edit.

## Known quirks

- **No packaging and no CI in this repository.** There is no `GeneratePackageOnBuild`, no `.nuspec`,
  no `.github` folder and no `appveyor.yml`, although the README carries an AppVeyor badge and the
  library ships as a NuGet package. The package is built somewhere else, so do not expect a release
  pipeline here.
- **`GetEnumerator` is unordered.** It enumerates the internal `HashSet` of nodes, so the values come
  in no particular order, not in heap order.
- **`MinimumValue` throws instead of returning a default.** An empty heap raises `EmptyHeapException`
  from the property getter.
- **`DecreaseKey` compares with `<= 0`.** An entry with a priority equal to the current minimum
  becomes the new minimum.
- **Priorities are judged by the comparer**, never by the natural order of `TPriority`. With
  `ReversedIntComparer` the numerically larger value is the lower priority.
- **The consolidation loop in `Pop` must always make progress.** Each pass either stores the current
  root and breaks, or it links two roots of the same degree and continues with the merged root. Do
  not reintroduce a branch that leaves `current` untouched, that turns the `while (true)` into a
  hang. `RandomOperationSequenceKeepsProperMinimum` carries a timeout so such a hang fails the test
  run instead of blocking it.

## Changelog and versioning

Versioning runs through `GitVersion.MsBuild`. Every released change gets a new entry at the top of
`Changelog.md` in the existing format:

```
* **Version 1.0.11.0 (2026-08-12)** : Short description of the change.
```

Releases are tagged with lightweight tags named after the version (`1.0.9`), matching the existing
tags `1.0.1` to `1.0.8`. Set the tag before building anything that carries the version, otherwise
GitVersion bakes a prerelease version into the output.

## Commits

- Commit messages are written **in English only**.
- Short, precise summary in the subject line, plus an explanatory body when needed.

## Git

- **Never use `git commit --amend`**, not even for purely local commits that were not pushed yet.
  Write a follow up commit instead. Versions come from GitVersion, which resolves them from tags on
  exact commits, so rewriting a commit moves the ground under an already computed version.
- Do not push unless it was asked for.

## Punctuation

- **No em dashes or en dashes** (`—`, `–`), neither in prose, commit messages, code comments
  nor documentation.
- Use a regular hyphen, comma, colon, parentheses or a separate sentence instead.

## Code comments

- Comments in code (and in project files such as `.csproj`) are **always written in English**,
  regardless of the language used in the rest of the communication.

## German texts

- In German texts (documentation, chat replies) always use **real umlauts and ß**, never ASCII
  transliterations.
- Rewrite where needed:
  - `ae` -> `ä`
  - `oe` -> `ö`
  - `ue` -> `ü`
  - `Ae` -> `Ä`, `Oe` -> `Ö`, `Ue` -> `Ü`
  - `ss` -> `ß` (only where orthographically correct, e.g. `Strasse` -> `Straße`; `dass` stays
    `dass`)
- This applies to documentation files and chat, **not** to code comments (those are English,
  see above).
- Exception: identifiers, file names, configuration keys and similar stay unchanged when umlauts
  are technically undesirable there.
