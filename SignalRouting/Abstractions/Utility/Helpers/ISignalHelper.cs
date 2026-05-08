using Crestron.SimplSharpPro;
using LinkLynx.Core.CrestronWrappers;

namespace LinkLynx.SignalRouting.Abstractions.Utility.Helpers
{
    /// <summary>
    /// This interface defines helper methods for signal processing and manipulation within Crestron panel devices.
    /// </summary>
    public interface ISignalHelper
    {
        /// <summary>
        /// Sets a logic join on a specified panel device to a given value.
        /// </summary>
        void SetLogicJoin<T>(TouchPanelDevice panel, Enum join, T value);

        /// <summary>
        /// Detects if a signal event represents a rising edge transition.
        /// </summary>
        bool IsRisingEdge(SignalEventData args);

        /// <summary>
        /// Checks if the provided SigEventArgs indicates a rising edge transition.
        /// </summary>
        bool IsRisingEdge(SigEventArgs args);
    }
}
