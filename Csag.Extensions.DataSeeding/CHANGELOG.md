# @collana-solutions/csag-extensions-dataseeding

## 3.0.0

### Major Changes

- [#20](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/20) [`acbc20b`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/acbc20bb59bec47c2de0d312bc28d6327a99a566) Thanks [@neoscie](https://github.com/neoscie)! - The package targets `net8.0` and `net10.0`. It no longer targets `net6.0`.
  
  **To migrate:**
  
  - An application on .NET 8 or later needs no change.
  - An application on .NET 6 or .NET 7 cannot use this version. Use v2 for that application, or move the application to .NET 8 or later.

- [#21](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/21) [`fc826f8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/fc826f8241067e3013a63655b3c1fdc8e9da483e) Thanks [@neoscie](https://github.com/neoscie)! - The public API changes. At each place in your code that you must change, the compiler shows an error. The fixes are mechanical.
  
  **To migrate:**
  
  1. The namespace `Csag.Extensions.DataSeeding.Abstractions` is removed. `ISeed`, `ISeeder` and `DependsOnAttribute` are now in `Csag.Extensions.DataSeeding`.
     - **Before:** `using Csag.Extensions.DataSeeding.Abstractions;`
     - **After:** `using Csag.Extensions.DataSeeding;`
     - **Why:** Application code uses these types, and such types belong in the namespace of the feature. The word "Abstractions" tells how the code is packaged, not what the types are. Microsoft does the same: `ILogger` is in the namespace `Microsoft.Extensions.Logging`, and its package is `Microsoft.Extensions.Logging.Abstractions`. Also, a seed file needs one `using` less.
  2. `AddDataSeeding()` without arguments is removed. A call without arguments no longer compiles. Give the assembly that contains your seeds.
     - **Before:** `services.AddDataSeeding();`
     - **After:** `services.AddDataSeeding(typeof(Program).Assembly);`
     - **Why:** The call without arguments scanned the assembly of its caller. In an optimized build, the runtime can merge a small method into its caller (inlining), so the scanned assembly can differ between Debug and Release, without an error. An explicit assembly registers the same seeds in every build.
  3. `AddDataSeeding` takes one assembly and, as an option, more assemblies. It registers the seeds of each of them. A call with one assembly does not change.
     - **Before:** `AddDataSeeding(this IServiceCollection services, Assembly assembly)`
     - **After:** `AddDataSeeding(this IServiceCollection services, Assembly assembly, params Assembly[] additionalAssemblies)`, for example `services.AddDataSeeding(typeof(Program).Assembly, typeof(SharedSeed).Assembly);`
     - **Why:** When your seeds are in more than one project, one call registers all of them. v2 needed one call for each assembly.
  4. `AddDataSeeding` returns the `IServiceCollection`, so you can chain more calls. Your source code does not change.
     - **Before:** `public static void AddDataSeeding(...)`
     - **After:** `public static IServiceCollection AddDataSeeding(...)`
     - **Why:** The `Add...` methods of Microsoft.Extensions return the `IServiceCollection`, so that registrations can be chained. `AddDataSeeding` now follows this convention.
  
  **Compile every project that calls `AddDataSeeding` again.** Items 3 and 4 change its signature. Source code compiles unchanged, but a DLL compiled against v2 fails with v3 with a `MissingMethodException` for `AddDataSeeding`. This hits, for example, a library of your own that was not compiled again. Compile each project that calls `AddDataSeeding` against v3.

- [#18](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/18) [`712229e`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/712229ed8c7673bb2784c9cf60c0e830c3244116) Thanks [@drebrez](https://github.com/drebrez)! - Added `CancellationToken` parameter to `ISeed.SeedAsync` and `ISeeder.SeedAsync` to support cooperative cancellation.
  
  **Migration:**
  Update any custom implementations of `ISeed` and `ISeeder` to accept `CancellationToken` in their `SeedAsync` method signatures:
  
  - **Before:** `Task SeedAsync();`
  - **After:** `Task SeedAsync(CancellationToken cancellationToken);`
  
  A call to `ISeeder.SeedAsync` passes the token of the caller. A caller without a token passes `CancellationToken.None`.
  
  **Why:** A seed calls async methods, for example of Entity Framework, and these take a `CancellationToken`. In v2 a seed had no token to pass to them. The seeder now gives each seed the token of its caller. There is no overload without the token: a call without it would give `CancellationToken.None` to every seed, and the run could never be cancelled.

- [#21](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/21) [`fc826f8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/fc826f8241067e3013a63655b3c1fdc8e9da483e) Thanks [@neoscie](https://github.com/neoscie)! - The contracts of the library (the interfaces `ISeed` and `ISeeder` and the attribute `DependsOnAttribute`) move to a new package, `Csag.Extensions.DataSeeding.Abstractions`. This package has no dependency on other packages. The two packages always have the same version.
  
  - A project that references `Csag.Extensions.DataSeeding` needs no change for this split. `Csag.Extensions.DataSeeding` depends on `Csag.Extensions.DataSeeding.Abstractions`, so NuGet installs both packages.
  - A project that only defines seeds, for example a domain or core library of your application, can reference `Csag.Extensions.DataSeeding.Abstractions` alone. That project then does not get the seeder and the packages that the seeder uses, such as Scrutor.
  
  The types stay in the namespace `Csag.Extensions.DataSeeding`, without `.Abstractions`. Application code uses these types, so they belong in the namespace of the feature. Only the package ID tells that the package holds the contracts. Microsoft does the same with `ILogger`: its namespace is `Microsoft.Extensions.Logging`, and its package is `Microsoft.Extensions.Logging.Abstractions`.
  
  **Why:** A project that only defines seeds can depend on the contracts without the seeder and its dependencies. Other libraries of collana solutions, for example `Csag.Extensions.Caching`, also have a separate Abstractions package for their contracts.

### Patch Changes

- [#24](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/24) [`ddced74`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/ddced7441f507e1ea6f30bb39d423aabefff7f75) Thanks [@neoscie](https://github.com/neoscie)! - `ISeeder.SeedAsync` checks the cancellation token before it does other work. A token that is already cancelled throws an `OperationCanceledException` immediately, also when no seed is registered. Before this change, the seeder first sorted the seeds and created a scope, and with no seeds it completed without an error.
  
  The documentation of the scopes is correct now: one call of `SeedAsync` creates one dependency injection scope, and all seeds of the run share it. Two seeds that use the same scoped service, for example a `DbContext`, get the same instance. The earlier documentation said that each seed gets its own scope. The behaviour of the library is the same.
  
  The documentation of `DependsOnAttribute` is correct now: the attribute keeps each type one time, also when you give it more than one time. The earlier documentation said that the attribute throws an `ArgumentException` for such a type. The behaviour of the library is the same.

- [#17](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/17) [`068bcf7`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/068bcf706cb8e61fed96be1fdd2edfc219eb7607) Thanks [@dependabot](https://github.com/apps/dependabot)! - Bump the nuget-ecosystem group with 5 updates
  
  Scrutor 7.0.0 needs Microsoft.Extensions.DependencyInjection.Abstractions 10.0.0 and Microsoft.Extensions.DependencyModel 10.0.0. This applies to `net8.0` too. On `net8.0`, the package now also brings System.Text.Json, System.Text.Encodings.Web and System.IO.Pipelines, all at 10.0.0.
  
  | Package | From | To | Bump |
  |---------|------|----|------|
  | coverlet.collector | 6.0.4 | 10.1.0 | 🔴 major |
  | MartinCostello.Logging.XUnit | 0.6.0 | 0.7.1 | 🟡 minor |
  | Microsoft.NET.Test.Sdk | 17.14.1 | 18.11.0 | 🔴 major |
  | Scrutor | 6.1.0 | 7.0.0 | 🔴 major |
  | xunit.runner.visualstudio | 3.1.3 | 4.0.1 | 🔴 major |

## 3.0.0-rc.0

### Major Changes

- [#20](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/20) [`acbc20b`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/acbc20bb59bec47c2de0d312bc28d6327a99a566) Thanks [@neoscie](https://github.com/neoscie)! - The package targets `net8.0` and `net10.0`. It no longer targets `net6.0`.
  
  **To migrate:**
  
  - An application on .NET 8 or later needs no change.
  - An application on .NET 6 or .NET 7 cannot use this version. Use v2 for that application, or move the application to .NET 8 or later.

- [#21](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/21) [`fc826f8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/fc826f8241067e3013a63655b3c1fdc8e9da483e) Thanks [@neoscie](https://github.com/neoscie)! - The public API changes. At each place in your code that you must change, the compiler shows an error. The fixes are mechanical.
  
  **To migrate:**
  
  1. The namespace `Csag.Extensions.DataSeeding.Abstractions` is removed. `ISeed`, `ISeeder` and `DependsOnAttribute` are now in `Csag.Extensions.DataSeeding`.
     - **Before:** `using Csag.Extensions.DataSeeding.Abstractions;`
     - **After:** `using Csag.Extensions.DataSeeding;`
     - **Why:** Application code uses these types, and such types belong in the namespace of the feature. The word "Abstractions" tells how the code is packaged, not what the types are. Microsoft does the same: `ILogger` is in the namespace `Microsoft.Extensions.Logging`, and its package is `Microsoft.Extensions.Logging.Abstractions`. Also, a seed file needs one `using` less.
  2. `AddDataSeeding()` without arguments is removed. A call without arguments no longer compiles. Give the assembly that contains your seeds.
     - **Before:** `services.AddDataSeeding();`
     - **After:** `services.AddDataSeeding(typeof(Program).Assembly);`
     - **Why:** The call without arguments scanned the assembly of its caller. In an optimized build, the runtime can merge a small method into its caller (inlining), so the scanned assembly can differ between Debug and Release, without an error. An explicit assembly registers the same seeds in every build.
  3. `AddDataSeeding` takes one assembly and, as an option, more assemblies. It registers the seeds of each of them. A call with one assembly does not change.
     - **Before:** `AddDataSeeding(this IServiceCollection services, Assembly assembly)`
     - **After:** `AddDataSeeding(this IServiceCollection services, Assembly assembly, params Assembly[] additionalAssemblies)`, for example `services.AddDataSeeding(typeof(Program).Assembly, typeof(SharedSeed).Assembly);`
     - **Why:** When your seeds are in more than one project, one call registers all of them. v2 needed one call for each assembly.
  4. `AddDataSeeding` returns the `IServiceCollection`, so you can chain more calls. Your source code does not change.
     - **Before:** `public static void AddDataSeeding(...)`
     - **After:** `public static IServiceCollection AddDataSeeding(...)`
     - **Why:** The `Add...` methods of Microsoft.Extensions return the `IServiceCollection`, so that registrations can be chained. `AddDataSeeding` now follows this convention.
  
  **Compile every project that calls `AddDataSeeding` again.** Items 3 and 4 change its signature. Source code compiles unchanged, but a DLL compiled against v2 fails with v3 with a `MissingMethodException` for `AddDataSeeding`. This hits, for example, a library of your own that was not compiled again. Compile each project that calls `AddDataSeeding` against v3.

- [#18](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/18) [`712229e`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/712229ed8c7673bb2784c9cf60c0e830c3244116) Thanks [@drebrez](https://github.com/drebrez)! - Added `CancellationToken` parameter to `ISeed.SeedAsync` and `ISeeder.SeedAsync` to support cooperative cancellation.
  
  **Migration:**
  Update any custom implementations of `ISeed` and `ISeeder` to accept `CancellationToken` in their `SeedAsync` method signatures:
  
  - **Before:** `Task SeedAsync();`
  - **After:** `Task SeedAsync(CancellationToken cancellationToken);`
  
  A call to `ISeeder.SeedAsync` passes the token of the caller. A caller without a token passes `CancellationToken.None`.
  
  **Why:** A seed calls async methods, for example of Entity Framework, and these take a `CancellationToken`. In v2 a seed had no token to pass to them. The seeder now gives each seed the token of its caller. There is no overload without the token: a call without it would give `CancellationToken.None` to every seed, and the run could never be cancelled.

- [#21](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/21) [`fc826f8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/fc826f8241067e3013a63655b3c1fdc8e9da483e) Thanks [@neoscie](https://github.com/neoscie)! - The contracts of the library (the interfaces `ISeed` and `ISeeder` and the attribute `DependsOnAttribute`) move to a new package, `Csag.Extensions.DataSeeding.Abstractions`. This package has no dependency on other packages. The two packages always have the same version.
  
  - A project that references `Csag.Extensions.DataSeeding` needs no change for this split. `Csag.Extensions.DataSeeding` depends on `Csag.Extensions.DataSeeding.Abstractions`, so NuGet installs both packages.
  - A project that only defines seeds, for example a domain or core library of your application, can reference `Csag.Extensions.DataSeeding.Abstractions` alone. That project then does not get the seeder and the packages that the seeder uses, such as Scrutor.
  
  The types stay in the namespace `Csag.Extensions.DataSeeding`, without `.Abstractions`. Application code uses these types, so they belong in the namespace of the feature. Only the package ID tells that the package holds the contracts. Microsoft does the same with `ILogger`: its namespace is `Microsoft.Extensions.Logging`, and its package is `Microsoft.Extensions.Logging.Abstractions`.
  
  **Why:** A project that only defines seeds can depend on the contracts without the seeder and its dependencies. Other libraries of collana solutions, for example `Csag.Extensions.Caching`, also have a separate Abstractions package for their contracts.

### Patch Changes

- [#24](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/24) [`ddced74`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/ddced7441f507e1ea6f30bb39d423aabefff7f75) Thanks [@neoscie](https://github.com/neoscie)! - `ISeeder.SeedAsync` checks the cancellation token before it does other work. A token that is already cancelled throws an `OperationCanceledException` immediately, also when no seed is registered. Before this change, the seeder first sorted the seeds and created a scope, and with no seeds it completed without an error.
  
  The documentation of the scopes is correct now: one call of `SeedAsync` creates one dependency injection scope, and all seeds of the run share it. Two seeds that use the same scoped service, for example a `DbContext`, get the same instance. The earlier documentation said that each seed gets its own scope. The behaviour of the library is the same.
  
  The documentation of `DependsOnAttribute` is correct now: the attribute keeps each type one time, also when you give it more than one time. The earlier documentation said that the attribute throws an `ArgumentException` for such a type. The behaviour of the library is the same.

- [#17](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/17) [`068bcf7`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/068bcf706cb8e61fed96be1fdd2edfc219eb7607) Thanks [@dependabot](https://github.com/apps/dependabot)! - Bump the nuget-ecosystem group with 5 updates
  
  Scrutor 7.0.0 needs Microsoft.Extensions.DependencyInjection.Abstractions 10.0.0 and Microsoft.Extensions.DependencyModel 10.0.0. This applies to `net8.0` too. On `net8.0`, the package now also brings System.Text.Json, System.Text.Encodings.Web and System.IO.Pipelines, all at 10.0.0.
  
  | Package | From | To | Bump |
  |---------|------|----|------|
  | coverlet.collector | 6.0.4 | 10.1.0 | 🔴 major |
  | MartinCostello.Logging.XUnit | 0.6.0 | 0.7.1 | 🟡 minor |
  | Microsoft.NET.Test.Sdk | 17.14.1 | 18.11.0 | 🔴 major |
  | Scrutor | 6.1.0 | 7.0.0 | 🔴 major |
  | xunit.runner.visualstudio | 3.1.3 | 4.0.1 | 🔴 major |

## 2.0.0

### Major Changes

- [#11](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/11) [`4caeef8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/4caeef82cce00344c26846d98819895e003e867e) Thanks [@neotrow](https://github.com/neotrow)! - The package moves to a new ID and new namespaces. The API and the behavior are the same as in 1.0.0.
  
  | Up to 1.0.0 | From 2.0.0 |
  | --- | --- |
  | `Neolution.Extensions.DataSeeding` | `Csag.Extensions.DataSeeding` |
  
  **To migrate:**
  
  1. Replace the `Neolution.Extensions.DataSeeding` package reference with `Csag.Extensions.DataSeeding`, at 2.0.0 or later.
  2. Change the namespaces: `using Neolution.Extensions.DataSeeding;` (for `AddDataSeeding`) becomes `using Csag.Extensions.DataSeeding;`, and `using Neolution.Extensions.DataSeeding.Abstractions;` (for `ISeed`, `ISeeder` and `DependsOn`) becomes `using Csag.Extensions.DataSeeding.Abstractions;`.
  
  The `Neolution.Extensions.DataSeeding` ID gets deprecated on nuget.org, with `Csag.Extensions.DataSeeding` as the alternate. Its existing versions stay available, but it gets no new releases.
