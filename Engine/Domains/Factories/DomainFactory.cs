using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Abstractions.Domain.Factories;
using LinkLynx.Engine.Abstractions.Zones.Factories;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Domains.Factories
{
    internal class DomainFactory : IDomainFactory
    {
        private readonly DomainManager domainManager;

        internal DomainFactory(ILogger logger, IZoneFactory zoneFactory)
        {
            domainManager = new DomainManager(logger, zoneFactory);
        }

        DomainManager IDomainFactory.GetDomain()
        {
            return domainManager;
        }
    }
}
