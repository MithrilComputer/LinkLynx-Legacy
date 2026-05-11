using LinkLynx.Engine.Abstractions.Rooms.Factories;
using LinkLynx.Engine.Rooms.Logic;

namespace LinkLynx.Engine.Rooms.Factories
{
    internal class RoomScriptFactory : IRoomScriptFactory
    {

        private readonly RoomObject parentRoom;

        public RoomScriptFactory(RoomObject parentRoom)
        {
            this.parentRoom = parentRoom;
        }

        public T CreateRoomScript<T>() where T : RoomScript
        {
            object createdObject = Activator.CreateInstance(typeof(T), parentRoom);

            if (!(createdObject is T createdScript))
            {
                throw new InvalidOperationException(
                    $"[RoomScriptFactory] Error: Created object was not a valid {typeof(T).FullName}.");
            }

            return createdScript;
        }
    }
}
