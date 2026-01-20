using LinkLynx.Core.Attributes;
using LinkLynx.Core.CrestronWrappers;
using LinkLynx.Core.Interfaces.Collections.Dispatchers;
using LinkLynx.Core.Interfaces.Collections.Registries;
using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Core.Interfaces.Utility.Dispatching;
using LinkLynx.Implementations.Collections.Pages.Logic;
using System.Reflection;

namespace LinkLynx.Implementations.Utility.Dispatching
{
    /// <summary>
    /// Responsible for automatically registering all joins at runtime.
    /// Uses the [Join(Enum)] attribute to assign bindings to methods.
    /// </summary>
    public class AutoJoinRegistrar : IAutoJoinRegistrar
    {
        private readonly ILogger consoleLogger;
        private readonly IJoinDispatcher dispatcherHelper;
        private readonly IContractActionDispatcher contractDispatcherHelper;
        private readonly ISimpleReversePanelScriptRegistry simpleReversePageRegistry;
        private readonly IContractReversePanelScriptRegistry contractReversePageRegistry;
        private readonly IContractRegistry contractNameRegistry;

        /// <summary>
        /// The constructor for the AutoJoinRegistrar.
        /// </summary>
        public AutoJoinRegistrar(ILogger consoleLogger, IJoinDispatcher dispatcherHelper, ISimpleReversePanelScriptRegistry simpleReversePageRegistry, IContractReversePanelScriptRegistry contractReversePageRegistry)
        {
            this.consoleLogger = consoleLogger;
            this.dispatcherHelper = dispatcherHelper;
            this.simpleReversePageRegistry = simpleReversePageRegistry;
            this.contractReversePageRegistry = contractReversePageRegistry;
        }

        /// <summary>
        /// This registers all the joins on a page automatically by going through the page's method attributes.
        /// </summary>
        /// <param name="pageId">The id of the given page.</param>
        public void RegisterJoins<T>(ushort pageId) where T : PageLogicScript
        {
            Type logicType = typeof(T);

            try
            {
                foreach (MethodInfo method in logicType.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    JoinAttribute[] joinAttributes = method.GetCustomAttributes(typeof(JoinAttribute), false) as JoinAttribute[];

                    if (joinAttributes == null || joinAttributes.Length == 0)
                        continue;

                    consoleLogger.Log($"[AutoJoinRegistrar] Found {joinAttributes.Length} Join Attributes on method '{method.Name}'");

                    foreach (JoinAttribute joinAttr in joinAttributes)
                    {
                        if(joinAttr.LogicJoin is Enum joinEnum)
                        {
                            RegisterJoinBinding(joinEnum, method, pageId);
                        }
                    }
                }
            }
            catch
            (Exception ex)
            {
                consoleLogger.Log($"[AutoJoinRegistrar] Error while registering joins for page ID {pageId}: {ex.Message}");
            }
        }

        /// <summary>
        /// Registers a single join binding with the system.
        /// </summary>
        private void RegisterJoinBinding(Enum logicJoin, MethodInfo method, ushort pageId)
        {
            consoleLogger.Log($"[AutoJoinRegistrar] Registering Join '{logicJoin}' on method '{method.Name}'");

            if (!simpleReversePageRegistry.TryRegister(logicJoin, pageId))
            {
                consoleLogger.Log($"[AutoJoinRegistrar] Warning: Join '{logicJoin.ToString()}' is already registered to another page. Skipping registration on method '{method.Name}'. Skipping...");

                return;
            }

            dispatcherHelper.AddToDispatcher(logicJoin, BuildLambda(method));
        }

        /// <summary>
        /// A method that generates a Lambda Action to be added to the dispatcher.
        /// </summary>
        /// <param name="method">The method to be converted to the Lambda Action</param>
        private Action<PageLogicScript, SignalEventData> BuildLambda(MethodInfo method)
        {
            return (page, args) =>
            {
                if (page == null)
                {
                    consoleLogger.Log($"[AutoJoinRegistrar] Error: Page instance was null.");
                    return;
                }

                try
                {
                    method.Invoke(page, new object[] { args });
                }
                catch (TargetInvocationException ex)
                {
                    consoleLogger.Log($"[AutoJoinRegistrar] Error in method '{method.Name}': {ex.InnerException?.Message ?? "Unknown inner exception"}");
                    consoleLogger.Log(ex.InnerException?.StackTrace ?? "No stack trace");
                }
                catch (Exception ex)
                {
                    consoleLogger.Log($"[AutoJoinRegistrar] Error: {ex.Message}");
                }
            };
        }
    }
}