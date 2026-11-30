namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests
{
    using System;
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Csag.Extensions.DataSeeding.Tests.Common.Fakes.Services;
    using Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes.RecordingSeeds;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Shouldly;
    using Xunit;
    using Xunit.Abstractions;

    /// <summary>
    /// Tests how the seeder handles scoped services.
    /// </summary>
    [Collection(SeederStateCollection.Name)]
    public sealed class ScopedServiceLifetimeTests : IDisposable
    {
        /// <summary>
        /// The test output helper.
        /// </summary>
        private readonly ITestOutputHelper testOutputHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="ScopedServiceLifetimeTests"/> class.
        /// </summary>
        /// <param name="testOutputHelper">The test output helper.</param>
        public ScopedServiceLifetimeTests(ITestOutputHelper testOutputHelper)
        {
            this.testOutputHelper = testOutputHelper;
            SeedRunLog.Clear();
        }

        /// <inheritdoc />
        public void Dispose()
        {
            SeedRunLog.Clear();
        }

        /// <summary>
        /// Tests that the seeder never resolves a seed with scoped services from the root provider.
        /// With scope validation, such a resolution throws an <see cref="InvalidOperationException"/>.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task SeedsWithScopedServicesRunWithScopeValidation()
        {
            // Arrange
            var services = this.CreateServiceCollection();
            services.AddDataSeeding(typeof(ScopedServiceLifetimeTests).Assembly);
            var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

            // Act & Assert
            var seeder = serviceProvider.GetRequiredService<ISeeder>();
            await Should.NotThrowAsync(() => seeder.SeedAsync(CancellationToken.None));
        }

        /// <summary>
        /// Tests that two seeds of one run receive the same instance of a scoped service.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task SeedsOfOneRunShareTheScopedServices()
        {
            // Arrange
            var services = this.CreateServiceCollection();
            services.AddDataSeeding(typeof(ScopedServiceLifetimeTests).Assembly);
            var seeder = services.BuildServiceProvider().GetRequiredService<ISeeder>();

            // Act
            await seeder.SeedAsync(CancellationToken.None);

            // Assert
            SeedRunLog.Entries.Count.ShouldBe(2);
            SeedRunLog.Entries.Select(run => run.ScopedServiceId).Distinct().Count().ShouldBe(1);
        }

        /// <summary>
        /// Creates the service collection with all required dependencies.
        /// </summary>
        /// <returns>The <see cref="IServiceCollection"/>.</returns>
        private IServiceCollection CreateServiceCollection()
        {
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.AddXUnit(this.testOutputHelper));

            // Register services with different lifetimes
            services.AddSingleton<IFakeSingletonService, FakeSingletonService>();
            services.AddScoped<IFakeScopedService, FakeScopedService>();
            services.AddTransient<IFakeTransientService, FakeTransientService>();
            services.AddScoped<IFakeScopedServiceWithDependency, FakeScopedServiceWithDependency>();

            return services;
        }
    }
}
