using LinkLynx.Engine.Rooms;
using LinkLynx.Engine.Rooms.Logic;

namespace LinkLynx.Tests.Engine.Mocks
{
    internal class TestRoomScript : RoomScript
    {
        public bool TestRun { get; private set; } = false;
        public bool Initialized { get; private set; } = false;
        public bool Disposed { get; private set; } = false;

        public TestRoomScript(RoomObject parentRoom) : base(parentRoom) { }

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
