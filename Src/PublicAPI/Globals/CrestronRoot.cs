using Crestron.SimplSharpPro;

namespace LinkLynx.PublicAPI.Globals
{
    // I hate this, but CrestronControlSystem is needed everywhere and passing it around is a nightmare. Why Crestron, why???
    // My only solace is that this is internal to LinkLynx and not exposed to end users.

    /// <summary>
    /// The CrestronRoot class provides global access to the main Crestron Control System instance.
    /// </summary>
    public static class CrestronRoot
    {
        /// <summary>
        /// A Reference to the main Crestron Control System instance.
        /// </summary>
        public static CrestronControlSystem ControlSystem { get; private set; }

        internal static void Initialize(CrestronControlSystem controlSystem)
        {
            ControlSystem = controlSystem;
        }
    }
}
