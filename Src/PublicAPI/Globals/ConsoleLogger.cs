using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;

namespace LinkLynx.PublicAPI.Globals
{
    /// <summary>
    /// A public static logger for logging messages to the Crestron Console.
    /// </summary>
    public static class ConsoleLogger
    {
        private static ILogger logger;

        /// <summary>
        /// Logs a message to the Crestron Console.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public static void Log(string message)
        {
            logger?.Log(message);
        }

        /// <summary>
        /// Initializes the DebugLogger with a console logger.
        /// </summary>
        internal static void Initialize(ILogger consoleLogger)
        {
            logger = consoleLogger;
        }
    }
}
