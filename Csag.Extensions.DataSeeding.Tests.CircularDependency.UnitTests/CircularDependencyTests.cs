namespace Csag.Extensions.DataSeeding.Tests.CircularDependency.UnitTests
{
    using System;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Shouldly;
    using Xunit;
    using Xunit.Abstractions;

    /// <summary>
    /// Tests for circular dependency detection.
    /// </summary>
    public class CircularDependencyTests
    {
        /// <summary>
        /// The test output helper
        /// </summary>
        private readonly ITestOutputHelper testOutputHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="CircularDependencyTests"/> class.
        /// </summary>
        /// <param name="testOutputHelper">The test output helper.</param>
        public CircularDependencyTests(ITestOutputHelper testOutputHelper)
        {
            this.testOutputHelper = testOutputHelper;
        }

        /// <summary>
        /// Tests that a cycle of three seeds (A → B → C → A) is reported with the names of the three seeds, before any seed runs.
        /// </summary>
        /// <returns>A task representing the asynchronous test operation.</returns>
        [Fact]
        public async Task ThreeNodeCircularDependencyDetected()
        {
            // Arrange
            AnotherSeed.ResetRunCount();
            var services = this.CreateServiceCollection();
            services.AddDataSeeding(typeof(CircularDependencyTests).Assembly);
            var serviceProvider = services.BuildServiceProvider();
            var seeder = serviceProvider.GetRequiredService<ISeeder>();

            // Act
            var exception = await Should.ThrowAsync<InvalidOperationException>(() => seeder.SeedAsync(CancellationToken.None));

            // Assert: the message names only the seeds of the cycle, and no seed runs
            exception.Message.ShouldSatisfyAllConditions(
                () => exception.Message.ShouldStartWith("Circular dependency detected among seeds:"),
                () => exception.Message.ShouldContain(nameof(CircularDependencyA)),
                () => exception.Message.ShouldContain(nameof(CircularDependencyB)),
                () => exception.Message.ShouldContain(nameof(CircularDependencyC)),
                () => exception.Message.ShouldNotContain(nameof(AnotherSeed)),
                () => exception.Message.ShouldNotContain(nameof(SimpleDependencySeed)));
            AnotherSeed.RunCount.ShouldBe(0);
        }

        /// <summary>
        /// Creates the service collection.
        /// </summary>
        /// <returns>The <see cref="IServiceCollection"/>.</returns>
        private IServiceCollection CreateServiceCollection()
        {
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.AddXUnit(this.testOutputHelper));

            // Don't register any fake services for circular dependency tests
            // The circular dependency seeds should be self-contained
            return services;
        }
    }
}
