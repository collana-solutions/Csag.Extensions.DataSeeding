namespace Csag.Extensions.DataSeeding.Tests.MultiDependency.UnitTests
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Logging;
    using Shouldly;
    using Xunit;
    using Xunit.Abstractions;

    /// <summary>
    /// Tests for the multi-dependency functionality.
    /// </summary>
    public class MultiDependencyTests
    {
        /// <summary>
        /// The test output helper
        /// </summary>
        private readonly ITestOutputHelper testOutputHelper;

        /// <summary>
        /// Initializes a new instance of the <see cref="MultiDependencyTests"/> class.
        /// </summary>
        /// <param name="testOutputHelper">The test output helper.</param>
        public MultiDependencyTests(ITestOutputHelper testOutputHelper)
        {
            this.testOutputHelper = testOutputHelper;
        }

        /// <summary>
        /// Tests that seeds with multiple dependencies are executed in correct order.
        /// </summary>
        /// <returns>A <see cref="Task"/> representing the asynchronous unit test.</returns>
        [Fact]
        public async Task SeedsWithMultipleDependenciesExecuteInCorrectOrder()
        {
            // Arrange
            RunOrder.Clear();
            var services = this.CreateServiceCollection();
            services.AddDataSeeding(typeof(MultiDependencyTests).Assembly);
            var serviceProvider = services.BuildServiceProvider();
            var seeder = serviceProvider.GetRequiredService<ISeeder>();

            // Act
            await seeder.SeedAsync(CancellationToken.None);

            // Assert
            var seedTypes = RunOrder.SeedTypes.ToList();
            seedTypes.ShouldBe(new[] { typeof(FoundationSeedA), typeof(FoundationSeedB), typeof(ComplexSeed) }, ignoreOrder: true);
            seedTypes.IndexOf(typeof(ComplexSeed)).ShouldBeGreaterThan(seedTypes.IndexOf(typeof(FoundationSeedA)));
            seedTypes.IndexOf(typeof(ComplexSeed)).ShouldBeGreaterThan(seedTypes.IndexOf(typeof(FoundationSeedB)));
        }

        /// <summary>
        /// Creates the service collection.
        /// </summary>
        /// <returns>The <see cref="IServiceCollection"/>.</returns>
        private IServiceCollection CreateServiceCollection()
        {
            var services = new ServiceCollection();
            services.AddLogging(builder => builder.AddXUnit(this.testOutputHelper));

            // Don't register any fake services for multi-dependency tests
            // The multi-dependency seeds should be self-contained
            return services;
        }
    }
}
