using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Engine.Abstractions;
using LinkLynx.Implementations.Service.Domains;

namespace LinkLynx.Engine.Factories
{
    internal class DomainFactory : IDomainFactory
    {

        private readonly DomainManager domainManager;

        public DomainFactory(ILogger logger, IZoneFactory zoneFactory)
        {
            domainManager = new DomainManager(logger, zoneFactory);
        }

        public DomainManager GetDomain()
        {
            return domainManager;
        }
    }
}
