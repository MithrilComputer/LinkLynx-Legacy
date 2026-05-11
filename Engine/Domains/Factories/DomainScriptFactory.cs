using LinkLynx.Engine.Abstractions.Domain.Factories;
using LinkLynx.Engine.Domains.Logic;
using LinkLynx.Engine.Service.Domains;

namespace LinkLynx.Engine.Domains.Factories
{
    internal class DomainScriptFactory : IDomainScriptFactory
    {

        private readonly DomainManager domain;

        internal DomainScriptFactory(DomainManager domain)
        {
            this.domain = domain;
        }

        public T CreateScript<T>() where T : DomainScript
        {
            object createdObject = Activator.CreateInstance(typeof(T), domain);

            if (!(createdObject is T createdScript))
            {
                throw new InvalidOperationException(
                    $"[DomainScriptGroup] Error: Created object was not a valid {typeof(T).FullName}.");
            }

            return createdScript;
        }
    }
}
