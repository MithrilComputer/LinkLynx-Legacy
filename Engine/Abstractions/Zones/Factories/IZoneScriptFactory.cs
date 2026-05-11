using LinkLynx.Engine.Zones.Logic;

namespace LinkLynx.Engine.Abstractions.Zones.Factories
{
    internal interface IZoneScriptFactory
    {
        T CreateScript<T>() where T : ZoneScript;
    }
}
