using Independentsoft.Exchange;
using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Rooms;
using LinkLynx.Engine.Service.Domains;
using LinkLynx.Engine.Zones;
using LinkLynx.Engine.Zones.Contexts;
using LinkLynx.Options;
using LinkLynx.PublicAPI.Interfaces;
using LinkLynx.Tests.GeneralFixtures;
using LinkLynx.Tests.SystemTests.Fixtures;
using LinkLynx.Wiring.DI;
using NUnit.Framework;

namespace LinkLynx.Tests.UnitTests.Engine.Scenarios
{
    [TestFixture]
    public class GeneralTests
    {
        private ILinkLynx? linkLynx;

        private readonly System.Diagnostics.Stopwatch stopwatch = new();

        private readonly ILogger logger = new TestLogger();

        [Test, Category("Unit Tests")]
        public void FullCreationTest()
        {
            LinkLynxBuildOptions options = new LinkLynxBuildOptions() { AutoRegisterPanelsToControlSystem = false };

            TestBootStrap bootstrapper = new TestBootStrap();

            ServiceProvider serviceProvider = bootstrapper.CreateDefault(options);

            linkLynx = serviceProvider.GetRequired<ILinkLynx>();

            ILogger logger = serviceProvider.GetRequired<ILogger>();

            if (linkLynx == null)
                Assert.Fail("LinkLynx Was null");

            linkLynx?.Initialize(null);

            DomainManager domainManager = linkLynx.Domain;

            ZoneObject testZone = domainManager.ZoneGroup.CreateNewZone(0, "TestZone");

            RoomObject testRoom = testZone.RoomGroup.CreateNewRoom(0, "TestRoom");

            testZone.RoomGroup.RemoveRoom(testRoom);

            domainManager.ZoneGroup.RemoveZone(testZone);

            linkLynx.Cleanup();
        }

        internal class TestAsset(int id) { }
    }
}
