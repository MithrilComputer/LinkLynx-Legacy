using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Rooms.Factories;
using LinkLynx.Engine.Rooms.Factories;
using LinkLynx.Engine.Rooms.Logic;

namespace LinkLynx.Engine.Rooms.Contexts
{
    /// <summary>
    /// A collection of RoomScript instances assigned to a specific RoomObject.
    /// </summary>
    public sealed class RoomScriptGroup : IDisposable
    {
        /// <summary>
        /// The scripts assigned to the room.
        /// </summary>
        private readonly List<RoomScript> scripts = new List<RoomScript>();

        /// <summary>
        /// Logger instance for logging purposes. :D
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// For creating RoomScript instances for the RoomScriptGroup.
        /// </summary>
        private readonly IRoomScriptFactory scriptFactory;

        /// <summary>
        /// The RoomScriptGroup Constructor.
        /// </summary>
        public RoomScriptGroup(ILogger logger, RoomObject parentRoom)
        {
            this.logger = logger;

            scriptFactory = new RoomScriptFactory(parentRoom);
        }

        /// <summary>
        /// Creates, adds, and initializes a <see cref="RoomScript"/> of the specified type to the group.
        /// </summary>
        public T AddScript<T>() where T : RoomScript
        {
            T newScript = scriptFactory.CreateRoomScript<T>();

            scripts.Add(newScript);

            newScript.Initialize();

            return newScript;
        }

        /// <summary>
        /// Removes and disposes a <see cref="RoomScript"/> from the group.
        /// </summary>
        public void RemoveScript(RoomScript script)
        {
            if (script == null)
            {
                logger.Log($"[RoomScriptGroup] Warning: Attempted to remove null RoomScript from RoomScriptGroup.");
                return;
            }

            if (!scripts.Contains(script))
            {
                logger.Log($"[RoomScriptGroup] Warning: Attempted to remove RoomScript that does not exist in RoomScriptGroup.");
                return;
            }

            scripts.Remove(script);

            script.Dispose();
        }

        /// <summary>
        /// Gets the first typed <see cref="RoomScript"/> from the pool given a type; Returns null if none found.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public T GetScriptFromType<T>() where T : RoomScript
        {
            foreach (RoomScript script in scripts)
            {
                if (script is T typedScript)
                    return typedScript;
            }

            return null;
        }

        /// <summary>
        /// Gets all typed <see cref="RoomScript"/>s from the pool given a type; Returns empty list if none found.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public List<T> GetScriptsFromType<T>() where T : RoomScript
        {
            List<T> values = new List<T>();

            foreach (RoomScript script in scripts)
            {
                if (script is T typedScript)
                    values.Add(typedScript);
            }

            return values;
        }

        public void Dispose()
        {
            foreach (RoomScript script in scripts)
            {
                script.Dispose();
            }

            scripts.Clear();
        }
    }
}
