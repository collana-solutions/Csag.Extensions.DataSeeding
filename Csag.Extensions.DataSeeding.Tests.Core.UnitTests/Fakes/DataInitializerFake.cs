namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes
{
    using System.Threading;
    using System.Threading.Tasks;

    /// <summary>
    /// Fake data initializer.
    /// </summary>
    public class DataInitializerFake
    {
        /// <summary>
        /// The seeder
        /// </summary>
        private readonly ISeeder seeder;

        /// <summary>
        /// Initializes a new instance of the <see cref="DataInitializerFake" /> class.
        /// </summary>
        /// <param name="seeder">The seeder.</param>
        public DataInitializerFake(ISeeder seeder)
        {
            this.seeder = seeder;
        }

        /// <summary>
        /// Runs all seeds.
        /// </summary>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task RunAsync()
        {
            await this.seeder.SeedAsync(CancellationToken.None);
        }
    }
}
