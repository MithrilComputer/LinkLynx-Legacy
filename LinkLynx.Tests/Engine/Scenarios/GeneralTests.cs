using Independentsoft.Exchange;
using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Service;
using LinkLynx.Engine.Rooms;
using LinkLynx.Engine.Zones;
using LinkLynx.Options;
using LinkLynx.PublicAPI.Interfaces;
using LinkLynx.Tests.GeneralFixtures;
using LinkLynx.Tests.Engine.Mocks;
using LinkLynx.Wiring.DI;
using NUnit.Framework;

namespace LinkLynx.Tests.Engine.Scenarios
{
    [TestFixture]
    public class GeneralTests
    {
        private ILinkLynx? linkLynx;

        private readonly System.Diagnostics.Stopwatch stopwatch = new();

        private readonly ILogger logger = new TestLogger();

        [Test, Category("Scenario Tests")]
        public void FullCreationTest()
        {
            // Test LinkLynx Creation and Initialization ----------------------

            LinkLynxBuildOptions options = new LinkLynxBuildOptions() { AutoRegisterPanelsToControlSystem = false };

            TestBootStrap bootstrapper = new TestBootStrap();

            ServiceProvider serviceProvider = bootstrapper.CreateDefault(options);

            ILinkLynx linkLynx = serviceProvider.GetRequired<ILinkLynx>();

            Assert.That(linkLynx, Is.Not.Null);

            linkLynx.Initialize(null);

            // Test Domain, Zone, and Room Creation and Script Attachment ----

            IDomainManager domainManager = TestDomain(linkLynx);

            ZoneObject testZone = TestZone(domainManager);

            RoomObject testRoom = TestRoom(testZone);

            // Script Retrieval ------------------------------------------------

            TestDomainScript retrievedDomainScript = domainManager.ScriptGroup.GetScriptFromType<TestDomainScript>();
            TestZoneScript retrievedZoneScript = testZone.ScriptGroup.GetScriptFromType<TestZoneScript>();
            TestRoomScript retrievedRoomScript = testRoom.ScriptGroup.GetScriptFromType<TestRoomScript>();

            Assert.That(retrievedDomainScript, Is.Not.Null);
            Assert.That(retrievedZoneScript, Is.Not.Null);
            Assert.That(retrievedRoomScript, Is.Not.Null);

            // Room asset creation and retrieval ------------------------------

            TestAsset testAsset = new TestAsset(1);
            TestAsset testAssetTwo = new TestAsset(2);

            testRoom.AssetGroup.CreateAsset("testAsset", 1, testAsset);
            testRoom.AssetGroup.CreateAsset("testAssetTwo", 2, testAssetTwo);

            TestAsset retrievedAssetOne = testRoom.AssetGroup.GetAsset<TestAsset>();
            TestAsset retrievedAssetTwo = testRoom.AssetGroup.GetAsset<TestAsset>("testAsset");
            TestAsset retrievedAssetThree = testRoom.AssetGroup.GetAsset<TestAsset>(1);
            TestAsset retrievedAssetsFour = testRoom.AssetGroup.GetAssets<TestAsset>().First();

            Assert.That(retrievedAssetOne, Is.EqualTo(testAsset));
            Assert.That(retrievedAssetTwo, Is.EqualTo(testAsset));
            Assert.That(retrievedAssetThree, Is.EqualTo(testAsset));
            Assert.That(retrievedAssetsFour, Is.EqualTo(testAsset));

            // Test Cleanup and Disposal --------------------------------------

            linkLynx.Cleanup();

            Assert.That(retrievedDomainScript.Disposed, Is.True);
            Assert.That(retrievedZoneScript.Disposed, Is.True);
            Assert.That(retrievedRoomScript.Disposed, Is.True);
        }

        private IDomainManager TestDomain(ILinkLynx linkLynx)
        {
            IDomainManager domainManager = linkLynx.Domain;

            TestDomainScript testDomainScript = domainManager.ScriptGroup.AddScript<TestDomainScript>();
            
            testDomainScript.RunTest();

            Assert.That(testDomainScript.TestRun, Is.True);
            Assert.That(testDomainScript.Initialized, Is.True);

            return domainManager;
        }

        private ZoneObject TestZone(IDomainManager domainManager)
        {
            ZoneObject testZone = domainManager.ZoneGroup.CreateNewZone(0, "TestZone");

            TestZoneScript testZoneScript = testZone.ScriptGroup.AddScript<TestZoneScript>();

            testZoneScript.RunTest();

            Assert.That(testZoneScript.TestRun, Is.True);
            Assert.That(testZoneScript.Initialized, Is.True);

            return testZone;
        }

        private RoomObject TestRoom(ZoneObject zone)
        {
            RoomObject testRoom = zone.RoomGroup.CreateNewRoom(0, "TestRoom");

            TestRoomScript testRoomScript = testRoom.ScriptGroup.AddScript<TestRoomScript>();

            testRoomScript.RunTest();

            Assert.That(testRoomScript.TestRun, Is.True);
            Assert.That(testRoomScript.Initialized, Is.True);

            return testRoom;
        }

        internal class TestAsset(int id) { }
    }
}
