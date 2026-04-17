using LinkLynx.Implementations.Service.Domains;

namespace LinkLynx.Engine.Abstractions
{
    /// <summary>
    /// Used to create the <see cref="DomainManager"/>.
    /// </summary>
    internal interface IDomainFactory
    {
        /// <summary>
        /// Constructs or gets the singleton <see cref="DomainManager"/>
        /// </summary>
        DomainManager GetDomain();
    }
}
