# DataSeeding Demo

This demo shows how to use the `Csag.Extensions.DataSeeding` library. It seeds a fictional content management system (CMS) with 13 seeds that depend on each other.

## Overview

The seeds do not write to a database. Each seed writes log messages and waits a short time with `Task.Delay`, so that you can follow the run in the console. The demo shows the order in which the seeder runs the seeds. It does not show how to write seeding code for a real database: the [package README](../Csag.Extensions.DataSeeding/README.md) does that.

## What Gets Seeded

An arrow goes from a seed to each seed that depends on it:

```mermaid
flowchart TD
    A[DatabaseMigrationSeed] --> D[SystemConfigurationSeed]
    B[MediaFilesSeed] --> E[MediaProcessingSeed]
    C[ContentMetadataSeed]

    D --> F[CategoriesSeed]
    D --> G[UserRolesSeed]
    G --> H[ContentTemplatesSeed]
    G --> I[UsersSeed]
    I --> J[UserProfilesSeed]

    F --> K[ContentSeed]
    I --> K
    H --> K
    C --> K

    H --> L[MenusSeed]
    L --> M[SettingsSeed]

    classDef independent fill:#e8f4fd
    classDef single fill:#fff2e8
    classDef multiple fill:#ffeaa7

    class A,B,C independent
    class D,E,F,G,H,I,J,L,M single
    class K multiple
```

- **No dependencies** (light blue): these seeds do not use the `[DependsOn]` attribute.
- **One dependency** (light orange): these seeds depend on one other seed.
- **More than one dependency** (light yellow): `ContentSeed` depends on four seeds.

## What the Demo Shows

### A seed with more than one dependency

`ContentSeed` runs after four other seeds:

```csharp
[DependsOn(typeof(CategoriesSeed), typeof(UsersSeed), typeof(ContentTemplatesSeed), typeof(ContentMetadataSeed))]
public class ContentSeed : ISeed
```

### A shared dependency

`ContentSeed` and `MenusSeed` both depend on `ContentTemplatesSeed`. The seeder runs `ContentTemplatesSeed` one time, before both of them.

### Chains of dependencies

`SettingsSeed` depends on `MenusSeed`. `MenusSeed` depends on `ContentTemplatesSeed`. The chain continues through `UserRolesSeed` and `SystemConfigurationSeed` to `DatabaseMigrationSeed`. The seeder runs the seeds of the chain from `DatabaseMigrationSeed` to `SettingsSeed`.

### One seed at a time

The seeder runs the seeds one after the other, never at the same time. The seeds that have no dependencies (`DatabaseMigrationSeed`, `MediaFilesSeed` and `ContentMetadataSeed`) also run one after the other.

## Running the Demo

### Prerequisites

- The .NET 10.0 SDK. The repository README lists the exact version.

### Quick Start

```bash
cd Csag.Extensions.DataSeeding.Demo
dotnet run init
```

`dotnet run` uses the `Development` environment of `Properties/launchSettings.json`. In that environment, the demo logs at the `Trace` level, so the console shows the order that the seeder found and then each seed when it runs.

## Code Structure

### Seed Implementation Pattern

Each seed of the demo has this form:

```csharp
[DependsOn(typeof(DependencySeed))]
public class ExampleSeed : ISeed
{
    private readonly ILogger<ExampleSeed> logger;

    public ExampleSeed(ILogger<ExampleSeed> logger)
    {
        this.logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        this.logger.LogInformation("Starting seed operation...");
        await Task.Delay(200, cancellationToken); // Simulate work
        this.logger.LogInformation("Seed operation completed");
    }
}
```

### Dependency Injection Setup

`Startup.cs` registers the seeds of the demo assembly:

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddDataSeeding(typeof(Startup).Assembly);
}
```

`AddDataSeeding` registers the seeds of the assemblies that you give to it. If your seeds are in more than one assembly, give all of them.

## What You Learn

1. **Dependencies**: how to declare the seeds that must run before a seed.
2. **Order**: how the seeder finds the order of the seeds from their dependencies.

## Extending the Demo

To add a seed:

1. Create a public class that implements `ISeed` in the `Commands/Init/Seeds/` folder.
2. Add the `[DependsOn(typeof(...))]` attribute when the seed depends on other seeds.
3. Implement the `SeedAsync(CancellationToken cancellationToken)` method.
4. Run the demo. The log shows your seed in the order of the run.

`AddDataSeeding` finds the new seed, so you do not have to register it.
