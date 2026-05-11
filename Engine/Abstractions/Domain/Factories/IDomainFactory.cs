using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Abstractions.Domain.Factories
{
    /// <summary>
    /// Used to create the <see cref="DomainManager"/>.
    /// </summary>
    internal interface IDomainFactory
    {
        /// <summary>
        /// Constructs or gets the singleton <see cref="DomainManager"/>
        /// </summary>
        internal DomainManager GetDomain();
    }
}
