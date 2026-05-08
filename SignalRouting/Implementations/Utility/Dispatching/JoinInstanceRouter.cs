using LinkLynx.Core.CrestronWrappers;
using LinkLynx.SignalRouting.Abstractions.Collections.Pools;
using LinkLynx.SignalRouting.Abstractions.Collections.Registries;
using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.SignalRouting.Abstractions.Utility.Dispatching;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Contexts;
using LinkLynx.SignalRouting.Implementations.Collections.Pages.Logic;

namespace LinkLynx.SignalRouting.Implementations.Utility.Dispatching
{
    /// <summary>
    /// This is a router that ensures that the right device logic is called for a given panel signal.
    /// </summary>
    public class JoinInstanceRouter : IJoinInstanceRouter
    {
        private readonly ILogger consoleLogger;
        private readonly IPanelScriptGroupPool logicGroupPool;
        private readonly ISimpleReversePanelScriptRegistry reversePanelScriptRegistry;
        private readonly IJoinDispatcher dispatcherHelper;

        /// <summary>
        /// The constructor for the Join Instance Router.
        /// </summary>
        public JoinInstanceRouter(ILogger consoleLogger, IPanelScriptGroupPool logicGroupPool, ISimpleReversePanelScriptRegistry reversePageRegistry, IJoinDispatcher dispatcherHelper)
        {
            this.consoleLogger = consoleLogger;
            this.logicGroupPool = logicGroupPool;
            reversePanelScriptRegistry = reversePageRegistry;
            this.dispatcherHelper = dispatcherHelper;
        }

        /// <summary>
        /// This attempts to run the method given to the correct device logic.
        /// </summary>
        /// <param name="panel">The device to run the method on.</param>
        /// <param name="signalData">The signal to be processed.</param>
        public void Route(TouchPanelDevice panel, SignalEventData signalData)
        {
            try
            {
                if (panel == null || signalData == null)
                {
                    consoleLogger.Log("[Signal Processor] Device or signal is null, cannot process signal change.");
                    return;
                }

                PanelScriptGroup logicGroup = panel.ScriptGroup;

                if (logicGroup == null)
                {
                    consoleLogger.Log($"[Signal Processor] No logic group found for device: {panel.Name}");
                    return;
                }

                if (panel == null || signalData == null)
                {
                    consoleLogger.Log("[SignalProcessor] Error: Device or signal is null.");
                    return;
                }

                consoleLogger.Log($"[JoinInstanceRouter] Device {panel.IPID}, Sig {signalData.SignalType.ToString()} #{signalData.SignalJoinID}");

                PanelScriptGroup group = logicGroupPool.GetPanelLogicGroup(panel);

                if (!reversePanelScriptRegistry.TryGet(signalData.SignalJoinID, signalData.SignalType, out ushort scriptID))
                {
                    consoleLogger.Log($"[JoinInstanceRouter] Warning: No page found for join {signalData.SignalJoinID} ({signalData.SignalType}) on device '{panel.IPID}'");

                    return;
                }

                consoleLogger.Log($"[JoinInstanceRouter] Resolved PageId={scriptID}");

                PageLogicScript page = group.GetScriptLogicFromId(scriptID);

                if (page == null)
                {
                    consoleLogger.Log($"[JoinInstanceRouter] Error: Page {scriptID} not found in panel group for device '{panel.IPID}'");
                    return;
                }

                Action<PageLogicScript, SignalEventData> action;

                action = dispatcherHelper.GetDispatcherActionFromKey(signalData.SignalType, signalData.SignalJoinID);

                if (action == null)
                {
                    consoleLogger.Log($"[JoinInstanceRouter] Warning: No action registered for join {signalData.SignalJoinID} ({signalData.SignalType})");
                    return;
                }

                action.Invoke(page, signalData);
            }
            catch (Exception ex)
            {
                consoleLogger.Log($"[JoinInstanceRouter] Route error: {ex.GetType().Name}: {ex.Message}");
                throw;
            }
        }
    }
}
