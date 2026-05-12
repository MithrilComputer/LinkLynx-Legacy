using LinkLynx.Engine.Zones;
using LinkLynx.Engine.Zones.Logic;

namespace LinkLynx.Tests.Engine.Mocks
{
    internal class TestZoneScript : ZoneScript
    {
        public bool TestRun { get; private set; } = false;
        public bool Initialized { get; private set; } = false;
        public bool Disposed { get; private set; } = false;

        public TestZoneScript(ZoneObject parentZone) : base(parentZone) { }

        public override void Initialize()
        {
            Initialized = true;
        }

        protected override void OnDispose()
        {
            Disposed = true;
        }

        public void RunTest()
        {
            TestRun = true;
        }
    }
}
