using LinkLynx.Engine.Abstractions.Zones.Factories;
using LinkLynx.Engine.Zones.Logic;

namespace LinkLynx.Engine.Zones.Factories
{
    internal class ZoneScriptFactory : IZoneScriptFactory
    {
        private ZoneObject parentZone;

        public ZoneScriptFactory(ZoneObject parentZone)
        {
            this.parentZone = parentZone;
        }

        public T CreateScript<T>() where T : ZoneScript
        {
            object createdObject = (T)Activator.CreateInstance(typeof(T), parentZone);

            if(!(createdObject is T createdScript))
            {
                throw new InvalidOperationException(
                    $"[ZoneScriptFactory] Error: Created object was not a valid {typeof(T).FullName}.");
            }

            return createdScript;
        }
    }
}
