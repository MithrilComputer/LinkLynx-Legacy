using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Domain.Factories;
using LinkLynx.Engine.Domains.Factories;
using LinkLynx.Engine.Domains.Logic;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Domains.Contexts
{
    /// <summary>
    /// A collection of DomainScript instances assigned to a specific Domain.
    /// </summary>
    public sealed class DomainScriptGroup : IDisposable
    {
        /// <summary>
        /// A list of the scripts assigned to the domain.
        /// </summary>
        private readonly List<DomainScript> scripts = new List<DomainScript>();

        /// <summary>
        /// A logger instance for logging purposes.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// A factory for creating DomainScript instances.
        /// </summary>
        private readonly IDomainScriptFactory scriptFactory;

        /// <summary>
        /// A constructor for a DomainScriptGroup.
        /// </summary>
        public DomainScriptGroup(ILogger logger, DomainManager domain)
        {
            this.logger = logger;
            
            scriptFactory = new DomainScriptFactory(domain);
        }

        /// <summary>
        /// Creates a new script of T that inherits from <see cref="DomainScript"/>, adds it to the DomainScriptGroup, and initializes it.
        /// </summary>
        public T AddScript<T>() where T : DomainScript
        {
            T script = scriptFactory.CreateScript<T>();

            scripts.Add(script);

            script.Initialize();

            return script;
        }

        /// <summary>
        /// Removes and disposes a <see cref="DomainScript"/> from the group.
        /// </summary>
        public void RemoveScript(DomainScript script)
        {
            if (script == null)
            {
                logger.Log($"[DomainScriptGroup] Warning: Attempted to remove null script from DomainScriptGroup:  {script.GetType().Name}");
                return;
            }

            if (!scripts.Contains(script))
            {
                logger.Log($"[DomainScriptGroup] Warning: Attempted to remove non-existent script of type {script.GetType().Name} from DomainScriptGroup.");
                return;
            }

            scripts.Remove(script);

            script.Dispose();
        }

        /// <summary>
        /// Gets the first script of the specified type T from the DomainScriptGroup, null if none are found.
        /// </summary>
        public T GetScriptFromType<T>() where T : DomainScript
        {
            foreach (DomainScript script in scripts)
            {
                if (script is T typedScript)
                {
                    return typedScript;
                }
            }

            logger.Log($"[DomainScriptGroup] Warning: No script of type {typeof(T).Name} found in DomainScriptGroup.");

            return null;
        }

        /// <summary>
        /// Gets all scripts of the specified type T from the DomainScriptGroup, empty list if none are found.
        /// </summary>
        public List<T> GetScriptsFromType<T>() where T : DomainScript
        {
            List<T> foundScripts = new List<T>();

            foreach (DomainScript script in scripts)
            {
                if (script is T typedScript)
                {
                    foundScripts.Add(typedScript);
                }
            }

            return foundScripts;
        }

        /// <inheritdoc/>
        public void Dispose()
        {
            foreach (DomainScript script in scripts)
            {
                script.Dispose();
            }

            scripts.Clear();
        }
    }
}
