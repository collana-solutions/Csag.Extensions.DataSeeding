# @collana-solutions/csag-extensions-dataseeding-abstractions

## 3.0.0

### Major Changes

- [#21](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/21) [`fc826f8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/fc826f8241067e3013a63655b3c1fdc8e9da483e) Thanks [@neoscie](https://github.com/neoscie)! - The contracts of the library (the interfaces `ISeed` and `ISeeder` and the attribute `DependsOnAttribute`) move to a new package, `Csag.Extensions.DataSeeding.Abstractions`. This package has no dependency on other packages. The two packages always have the same version.
  
  - A project that references `Csag.Extensions.DataSeeding` needs no change for this split. `Csag.Extensions.DataSeeding` depends on `Csag.Extensions.DataSeeding.Abstractions`, so NuGet installs both packages.
  - A project that only defines seeds, for example a domain or core library of your application, can reference `Csag.Extensions.DataSeeding.Abstractions` alone. That project then does not get the seeder and the packages that the seeder uses, such as Scrutor.
  
  The types stay in the namespace `Csag.Extensions.DataSeeding`, without `.Abstractions`. Application code uses these types, so they belong in the namespace of the feature. Only the package ID tells that the package holds the contracts. Microsoft does the same with `ILogger`: its namespace is `Microsoft.Extensions.Logging`, and its package is `Microsoft.Extensions.Logging.Abstractions`.
  
  **Why:** A project that only defines seeds can depend on the contracts without the seeder and its dependencies. Other libraries of collana solutions, for example `Csag.Extensions.Caching`, also have a separate Abstractions package for their contracts.

### Patch Changes

- [#24](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/24) [`ddced74`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/ddced7441f507e1ea6f30bb39d423aabefff7f75) Thanks [@neoscie](https://github.com/neoscie)! - `ISeeder.SeedAsync` checks the cancellation token before it does other work. A token that is already cancelled throws an `OperationCanceledException` immediately, also when no seed is registered. Before this change, the seeder first sorted the seeds and created a scope, and with no seeds it completed without an error.
  
  The documentation of the scopes is correct now: one call of `SeedAsync` creates one dependency injection scope, and all seeds of the run share it. Two seeds that use the same scoped service, for example a `DbContext`, get the same instance. The earlier documentation said that each seed gets its own scope. The behaviour of the library is the same.
  
  The documentation of `DependsOnAttribute` is correct now: the attribute keeps each type one time, also when you give it more than one time. The earlier documentation said that the attribute throws an `ArgumentException` for such a type. The behaviour of the library is the same.

## 3.0.0-rc.0

### Major Changes

- [#21](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/21) [`fc826f8`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/fc826f8241067e3013a63655b3c1fdc8e9da483e) Thanks [@neoscie](https://github.com/neoscie)! - The contracts of the library (the interfaces `ISeed` and `ISeeder` and the attribute `DependsOnAttribute`) move to a new package, `Csag.Extensions.DataSeeding.Abstractions`. This package has no dependency on other packages. The two packages always have the same version.
  
  - A project that references `Csag.Extensions.DataSeeding` needs no change for this split. `Csag.Extensions.DataSeeding` depends on `Csag.Extensions.DataSeeding.Abstractions`, so NuGet installs both packages.
  - A project that only defines seeds, for example a domain or core library of your application, can reference `Csag.Extensions.DataSeeding.Abstractions` alone. That project then does not get the seeder and the packages that the seeder uses, such as Scrutor.
  
  The types stay in the namespace `Csag.Extensions.DataSeeding`, without `.Abstractions`. Application code uses these types, so they belong in the namespace of the feature. Only the package ID tells that the package holds the contracts. Microsoft does the same with `ILogger`: its namespace is `Microsoft.Extensions.Logging`, and its package is `Microsoft.Extensions.Logging.Abstractions`.
  
  **Why:** A project that only defines seeds can depend on the contracts without the seeder and its dependencies. Other libraries of collana solutions, for example `Csag.Extensions.Caching`, also have a separate Abstractions package for their contracts.

### Patch Changes

- [#24](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/pull/24) [`ddced74`](https://github.com/collana-solutions/Csag.Extensions.DataSeeding/commit/ddced7441f507e1ea6f30bb39d423aabefff7f75) Thanks [@neoscie](https://github.com/neoscie)! - `ISeeder.SeedAsync` checks the cancellation token before it does other work. A token that is already cancelled throws an `OperationCanceledException` immediately, also when no seed is registered. Before this change, the seeder first sorted the seeds and created a scope, and with no seeds it completed without an error.
  
  The documentation of the scopes is correct now: one call of `SeedAsync` creates one dependency injection scope, and all seeds of the run share it. Two seeds that use the same scoped service, for example a `DbContext`, get the same instance. The earlier documentation said that each seed gets its own scope. The behaviour of the library is the same.
  
  The documentation of `DependsOnAttribute` is correct now: the attribute keeps each type one time, also when you give it more than one time. The earlier documentation said that the attribute throws an `ArgumentException` for such a type. The behaviour of the library is the same.
