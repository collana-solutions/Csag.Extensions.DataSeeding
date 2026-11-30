---
"@collana-solutions/csag-extensions-dataseeding": patch
"@collana-solutions/csag-extensions-dataseeding-abstractions": patch
---

`ISeeder.SeedAsync` checks the cancellation token before it does other work. A token that is already cancelled throws an `OperationCanceledException` immediately, also when no seed is registered. Before this change, the seeder first sorted the seeds and created a scope, and with no seeds it completed without an error.

The documentation of the scopes is correct now: one call of `SeedAsync` creates one dependency injection scope, and all seeds of the run share it. Two seeds that use the same scoped service, for example a `DbContext`, get the same instance. The earlier documentation said that each seed gets its own scope. The behaviour of the library is the same.

The documentation of `DependsOnAttribute` is correct now: the attribute keeps each type one time, also when you give it more than one time. The earlier documentation said that the attribute throws an `ArgumentException` for such a type. The behaviour of the library is the same.
