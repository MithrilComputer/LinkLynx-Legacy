using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Core.Src.Implementations.Collections.Domains.Contexts;
using LinkLynx.Core.Src.Implementations.Collections.Zones.Contexts;

namespace LinkLynx.Implementations.Service.Domains
{
    public class DomainManager
    {
        public DomainScriptGroup ScriptGroup { get; }

        public ZoneGroup ZoneGroup { get; }

        public DomainManager(ILogger logger)
        {
            ScriptGroup = new DomainScriptGroup(logger);

            ZoneGroup = new ZoneGroup(logger);
        }
    }
}
