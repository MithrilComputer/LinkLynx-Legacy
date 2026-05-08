using LinkLynx.Core.CrestronWrappers;
using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.SignalRouting.Abstractions.Utility.Factories;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Contexts;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Logic;

namespace LinkLynx.SignalRouting.Implementations.Utility.Factories
{
    /// <summary>
    /// This class is responsible for creating logic groups.
    /// </summary>
    public class PanelScriptGroupFactory : IPanelScriptGroupFactory
    {
        private readonly ILogger logger;

        /// <summary>
        /// Constructor for PanelScriptGroupFactory.
        /// </summary>
        public PanelScriptGroupFactory(ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Creates a new PanelLogicGroup.
        /// </summary>
        public PanelScriptGroup CreateNewLogicGroup(TouchPanelDevice panel, Dictionary<ushort, PageLogicScript> pages)
        {
            return new PanelScriptGroup(panel, pages, logger);
        }
    }
}
