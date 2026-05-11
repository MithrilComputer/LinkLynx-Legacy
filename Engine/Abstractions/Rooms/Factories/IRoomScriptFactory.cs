using LinkLynx.Engine.Rooms.Logic;

namespace LinkLynx.Engine.Abstractions.Rooms.Factories
{
    internal interface IRoomScriptFactory
    {
        T CreateRoomScript<T>() where T : RoomScript;
    }
}
