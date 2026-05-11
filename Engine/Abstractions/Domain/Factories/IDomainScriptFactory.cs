using LinkLynx.Engine.Domains.Logic;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Abstractions.Domain.Factories
{
    /// <summary>
    /// Used to create <see cref="DomainScript"/> instances for a <see cref="DomainManager"/>.
    /// </summary>
    internal interface IDomainScriptFactory
    {
        /// <summary>
        /// Creates a new instance of a <see cref="DomainScript"/> of type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type of the <see cref="DomainScript"/> to create.</typeparam>
        /// <returns>A new instance of the specified <see cref="DomainScript"/> type.</returns>
        T CreateScript<T>() where T : DomainScript;
    }
}
