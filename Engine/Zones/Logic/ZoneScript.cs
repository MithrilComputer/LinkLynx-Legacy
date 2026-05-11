namespace LinkLynx.Engine.Zones.Logic
{
    /// <summary>
    /// A base class for creating custom zone scripts that define specific behaviors and logic for a ZoneObject.
    /// </summary>
    /// <remarks>Do not create a public constructor on child classes. Use <see cref="Initialize"/> Instead</remarks>
    public abstract class ZoneScript : IDisposable
    {
        /// <summary>
        /// The parent zone that this script is associated with.
        /// </summary>
        public ZoneObject ParentZone { get; }

        /// <summary>
        /// Initialization function called after the system is built.
        /// </summary>
        public abstract void Initialize();

        /// <summary>
        /// The constructor for a ZoneScript.
        /// </summary>
        protected ZoneScript(ZoneObject parentZone)
        {
            if (parentZone == null)
                throw new ArgumentNullException(nameof(parentZone), $"[ZoneScript] Error: Cant make new zone script without assigning a valid Parent Zone!!");

            ParentZone = parentZone;
        }

        /// <summary>
        /// Disposes of the ZoneScript, allowing for cleanup of resources and references.
        /// </summary>
        public void Dispose()
        {
            OnDispose();
        }

        /// <summary>
        /// Called when the ZoneScript is being disposed. Override this method to implement custom cleanup logic.
        /// </summary>
        protected abstract void OnDispose();
    }
}
