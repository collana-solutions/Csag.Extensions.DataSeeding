namespace Csag.Extensions.DataSeeding.Tests.Core.UnitTests
{
    using Csag.Extensions.DataSeeding.Tests.Core.UnitTests.Fakes.RecordingSeeds;
    using Xunit;

    /// <summary>
    /// The collection of the tests that run the seeder or read the <see cref="SeedRunLog"/>.
    /// </summary>
    /// <remarks>
    /// The seeder keeps its seeds and its service provider in one static instance for the whole process, and the recording seeds write to a static log.
    /// A test that runs in parallel would change both while another test reads them. Thus the tests of this collection do not run in parallel with other tests.
    /// </remarks>
    [CollectionDefinition(Name, DisableParallelization = true)]
    public class SeederStateCollection
    {
        /// <summary>
        /// The name of the collection.
        /// </summary>
        internal const string Name = "Seeder state";

        /// <summary>
        /// Initializes a new instance of the <see cref="SeederStateCollection"/> class.
        /// </summary>
        protected SeederStateCollection()
        {
        }
    }
}
