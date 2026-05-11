using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Zones.Factories;
using LinkLynx.Engine.Zones.Factories;
using LinkLynx.Engine.Zones.Logic;

namespace LinkLynx.Engine.Zones.Contexts
{
    /// <summary>
    /// The pool of <see cref="ZoneScript"/>s assigned to a specific <see cref="ZoneObject"/>.
    /// </summary>
    public sealed class ZoneScriptGroup : IDisposable
    {
        /// <summary>
        /// A list of all <see cref="ZoneScript"/>s in the pool.
        /// </summary>
        private readonly List<ZoneScript> scripts = new List<ZoneScript>();

        /// <summary>
        /// A logger instance for logging within the zone script group.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// A factory for creating <see cref="ZoneScript"/> instances within the zone script group.
        /// </summary>
        private readonly IZoneScriptFactory zoneScriptFactory;

        /// <summary>
        /// Constructor for a <see cref="ZoneScriptGroup"/>.
        /// </summary>
        public ZoneScriptGroup(ILogger logger, ZoneObject parentZone)
        {
            this.logger = logger;

            zoneScriptFactory = new ZoneScriptFactory(parentZone);
        }

        /// <summary>
        /// Initializes all <see cref="ZoneScript"/>s in the pool.
        /// </summary>
        public void InitializeRoomScripts()
        {
            foreach (ZoneScript script in scripts)
            {
                script.Initialize();
            }
        }

        /// <summary>
        /// Creates and adds a typed <see cref="ZoneScript"/> to the pool.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ZoneScript AddScript<T>() where T : ZoneScript
        {
            ZoneScript script = zoneScriptFactory.CreateScript<T>();

            scripts.Add(script);

            script.Initialize();

            return script;
        }

        /// <summary>
        /// Removes and disposes a <see cref="ZoneScript"/> from the group.
        /// </summary>
        public void RemoveScript(ZoneScript script)
        {
            if (script == null)
            {
                logger.Log($"[ZoneScriptGroup] Warning: Attempted to remove a null ZoneScript from the ZoneScriptGroup: {script.GetType().Name}");
                return;
            }

            if (!scripts.Contains(script))
            {
                logger.Log($"[ZoneScriptGroup] Warning: Attempted to remove a ZoneScript that does not exist in the ZoneScriptGroup: {script.GetType().Name}");
                return;
            }

            scripts.Remove(script);

            script.Dispose();
        }

        /// <summary>
        /// Gets the first typed <see cref="ZoneScript"/> from the pool given a type; Returns null if none found.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public T GetScriptFromType<T>() where T : ZoneScript
        {
            foreach (ZoneScript script in scripts)
            {
                if (script is T typedScript)
                    return typedScript;
            }

            return null;
        }

        /// <summary>
        /// Gets all typed <see cref="ZoneScript"/>s from the pool given a type; Returns empty list if none found.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public List<T> GetScriptsFromType<T>() where T : ZoneScript
        {
            List<T> values = new List<T>();

            foreach (ZoneScript script in scripts)
            {
                if (script is T typedScript)
                    values.Add(typedScript);
            }

            return values;
        }

        public void Dispose()
        {
            foreach (ZoneScript script in scripts)
            {
                script.Dispose();
            }

            scripts.Clear();
        }
    }
}
