using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Core.Src.Implementations.Collections.Domains.Contexts;
using LinkLynx.Core.Src.Implementations.Collections.Zones.Contexts;
using LinkLynx.Engine.Abstractions;

namespace LinkLynx.Implementations.Service.Domains
{
    public class DomainManager
    {
        public DomainScriptGroup ScriptGroup { get; }

        public ZoneGroup ZoneGroup { get; }

        private readonly IZoneFactory zoneFactory;

        internal DomainManager(ILogger logger, IZoneFactory zoneFactory)
        {
            ScriptGroup = new DomainScriptGroup(logger);

            ZoneGroup = new ZoneGroup(logger);

            this.zoneFactory = zoneFactory;
        }

    }
}
