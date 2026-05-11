using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Domains.Logic
{
    /// <summary>
    /// The base class for all domain level scripts.
    /// </summary>
    public abstract class DomainScript : IDisposable
    {
        /// <summary>
        /// The <see cref="DomainManager"/> that this script is associated with.
        /// </summary>
        public DomainManager HomeDomain { get; }
        
        /// <summary>
        /// Initialization function called after the system is built.
        /// </summary>
        public abstract void Initialize();

        /// <summary>
        /// The constructor for the <see cref="DomainScript"/>.
        /// </summary>
        protected DomainScript(DomainManager parentDomain)
        {
            if (parentDomain == null)
                throw new ArgumentNullException(nameof(parentDomain), $"[DomainScript] Error: Cant make new domain script without assigning a valid Parent Domain!!");

            HomeDomain = parentDomain;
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
