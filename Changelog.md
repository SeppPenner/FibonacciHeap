# Change history

* **Version 1.0.11.0 (2026-12-18)** : Updated the NuGet packages and added Net 11.0 as a target framework.

* **Version 1.0.10.0 (2026-08-12)** : Hardened the consolidation loop in the pop method against hanging, removed the shadowed type parameters of HeapNode.MakeNew together with the warning suppression, and reworded the decrease key error message, which also covers a node that was popped from this very heap.
* **Version 1.0.9.0 (2026-08-11)** : Fixed the decrease key method silently corrupting the heap when it was called with a higher priority, it now throws an ArgumentException, annotated the IsNullOrEmpty extension method for nullable input, documented the exceptions and the unordered enumerator.
* **Version 1.0.8.0 (2026-08-09)** : Updated Nuget packages, moved to Net 10.0, fixed the pop method throwing an exception on non-empty heaps, updated the readme to the actual API.
* **Version 1.0.7.0 (2025-01-07)** : Updated Nuget packages, added audit mode, moved to Net9.0.
* **Version 1.0.6.0 (2024-01-03)** : Updated nuget packages, moved to Net 8.0.
* **Version 1.0.5.0 (2022-11-21)** : Updated nuget packages, moved to Net 7.0.
* **Version 1.0.4.0 (2022-02-14)** : Added nullable checks, added editorconfig, added file scoped namespaces, added global usings.
* **Version 1.0.3.0 (2021-11-24)** : Updated nuget packages, moved to Net 6.0.
* **Version 1.0.2.0 (2020-12-26)** : Removed license year, moved changelog to extra file, adjusted folder structure, updated nuget packages, moved to Net 5.0.
* **Version 1.0.1.0 (2019-10-27)** : Updated nuget packages, added GitVersionTask.
* **Version 1.0.0.1 (2019-05-05)** : Updated .Net version to 4.8.
* **Version 1.0.0.0 (2017-01-07)** : 1.0 release.