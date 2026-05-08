using LinkLynx.Core.CrestronWrappers;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Contexts;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Logic;

namespace LinkLynx.SignalRouting.Abstractions.Utility.Factories
{
    /// <summary>
    /// This interface is responsible for creating logic groups.
    /// </summary>
    public interface IPanelScriptGroupFactory
    {
        /// <summary>
        /// Creates a new PanelLogicGroup.
        /// </summary>
        PanelScriptGroup CreateNewLogicGroup(TouchPanelDevice panel, Dictionary<ushort, PageLogicScript> pages);
    }
}
