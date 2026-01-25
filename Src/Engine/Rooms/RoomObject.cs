using LinkLynx.Core.CrestronWrappers;
using LinkLynx.Core.Interfaces.Utility.Debugging.Logging;
using LinkLynx.Implementations.Collections.Rooms.Contexts;
using LinkLynx.Implementations.Collections.Zones;

namespace LinkLynx.Implementations.Collections.Rooms
{
    /// <summary>
    /// The RoomObject class represents a room within a zone, containing properties and methods to manage its state, scripts, devices, and child rooms.
    /// </summary>
    public class RoomObject
    {
        /// <summary>
        /// The unique identifier for this room.
        /// </summary>
        public ushort RoomID { get; }

        /// <summary>
        /// The name of this room.
        /// </summary>
        public string RoomName { get; }

        /// <summary>
        /// The script group associated with this room.
        /// </summary>
        public RoomScriptGroup ScriptGroup { get; }

        /// <summary>
        /// A list of child rooms contained within this room.
        /// </summary>
        private readonly List<RoomObject> childRooms = new List<RoomObject>();

        /// <summary>
        /// The parent room of this room, null if this is a top-level room.
        /// </summary>
        public RoomObject ParentRoom { get; private set; }

        /// <summary>
        /// The parent zone that contains this room.
        /// </summary>
        public ZoneObject ParentZone { get; }

        /// <summary>
        /// A list of touch panel devices associated with this room.
        /// </summary>
        private readonly List<TouchPanelDevice> touchPanels = new List<TouchPanelDevice>();

        /// <summary>
        /// A list of device contexts associated with this room.
        /// </summary>
        private readonly List<object> devices = new List<object>(); //TODO Replace this with a Dictionary<Type, List<object>> Later.

        /// <summary>
        /// The logger instance for logging messages.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The constructor for the RoomObject class.
        /// </summary>
        public RoomObject(ushort roomId, string roomName, ZoneObject parentZone, RoomScriptGroup scriptGroup, ILogger logger, RoomObject parentRoom = null)
        {
            if (parentZone == null)
                throw new ArgumentNullException(nameof(parentZone));

            if (scriptGroup == null)
                throw new ArgumentNullException(nameof(scriptGroup));

            if (logger == null)
                throw new ArgumentNullException(nameof(logger));

            RoomID = roomId;
            RoomName = string.IsNullOrWhiteSpace(roomName) ? "Unnamed Room." : roomName;

            ParentZone = parentZone;
            ParentRoom = parentRoom;
            ScriptGroup = scriptGroup;

            this.logger = logger;
        }

        /// <summary>
        /// Initializes the room by invoking the Initialize method on each script in the ScriptGroup.
        /// </summary>
        public virtual void Initialize()
        {
            ScriptGroup.InitializeRoomScripts();
        }

        /// <summary>
        /// Adds a child room to this room.
        /// </summary>
        public RoomObject AddChildRoom(RoomObject room)
        {
            if (room == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't add null Child Room");
                return this;
            }

            childRooms.Add(room);

            return this;
        }

        /// <summary>
        /// Removes a child room from this room.
        /// </summary>
        public RoomObject RemoveChildRoom(RoomObject room)
        {
            if (room == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't remove null Child Room");
                return this;
            }

            childRooms.Remove(room);

            return this;
        }

        /// <summary>
        /// Adds a <see cref="TouchPanelDevice"/> to this room.
        /// </summary>
        public RoomObject AddTouchPanel(TouchPanelDevice panel)
        {
            if (panel == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't add null Touch Panel Device");
                return this;
            }

            touchPanels.Add(panel);

            return this;
        }

        /// <summary>
        /// Gets a <see cref="TouchPanelDevice"/> from it's IPID.
        /// </summary>
        /// <returns>The first panel found that matches the given IPID.</returns>
        public TouchPanelDevice GetTouchPanel(uint ipid)
        {
            foreach (TouchPanelDevice panel in touchPanels)
            {
                if (panel.IPID == ipid)
                {
                    return panel;
                }
            }

            logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: No Touch Panel with IPID: {ipid} found in room.");
            return null;
        }

        /// <summary>
        /// Gets a <see cref="TouchPanelDevice"/> of the specified type from this room.
        /// </summary>
        /// <typeparam name="T">The type of device to search for</typeparam>
        /// <returns>The first device found that matches the given Type.</returns>
        public TouchPanelDevice GetTouchPanel<T>() where T : class
        {
            foreach (TouchPanelDevice panel in touchPanels)
            {
                if (panel.BasicTriList is T)
                {
                    return panel;
                }
            }

            logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: No device of type {typeof(T).Name} found in room.");
            return null;
        }

        /// <summary>
        /// Gets a list of all <see cref="TouchPanelDevice"/> of the specified type from this room.
        /// </summary>
        /// <typeparam name="T">The type of panel to search for</typeparam>
        /// <returns>The first device found that matches the given Type.</returns>
        /// <remarks>Checks the BasicTriList stored inside the <see cref="TouchPanelDevice"/> for the type of Touch Panel, so it will always return a <see cref="TouchPanelDevice"/></remarks>
        public List<TouchPanelDevice> GetAllTouchPanels<T>() where T : class
        {
            List<TouchPanelDevice> panels = new List<TouchPanelDevice>();

            foreach (TouchPanelDevice panel in touchPanels)
            {
                if (panel.BasicTriList is T)
                {
                    panels.Add(panel);
                }
            }

            return panels;
        }

        /// <summary>
        /// Removes a touch panel device from this room.
        /// </summary>
        public RoomObject RemoveTouchPanel(TouchPanelDevice panel)
        {
            if (panel == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't remove null Touch Panel Device");
                return this;
            }

            touchPanels.Remove(panel);

            return this;
        }

        /// <summary>
        /// Adds a device context to this room.
        /// </summary>
        public RoomObject AddDevice(object device)
        {
            if (device == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't Add a null Device");
                return this;
            }

            devices.Add(device);

            return this;
        }

        /// <summary>
        /// Removes a device context from this room.
        /// </summary>
        public RoomObject RemoveDevice(object device)
        {
            if (device == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't Remove a null Device");
                return this;
            }

            devices.Remove(device);

            return this;
        }

        /// <summary>
        /// Gets a device of the specified type from this room.
        /// </summary>
        /// <typeparam name="T">The type of device to search for</typeparam>
        /// <returns>The first device found that matches the given Type.</returns>
        public T GetDevice<T>() where T : class
        {
            foreach (object device in devices)
            {
                if (device is T typedDevice)
                {
                    return typedDevice;
                }
            }

            logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: No device of type {typeof(T).Name} found in room.");
            return null;
        }

        /// <summary>
        /// Gets all devices of the specified type from this room.
        /// </summary>
        /// <typeparam name="T">The type of device to search for</typeparam>
        /// <returns>A list of all found devices. Empty if none were found.</returns>
        public List<T> GetAllDevices<T>() where T : class
        {
            List<T> foundDevices = new List<T>();

            foreach (object device in devices)
            {
                if (device is T typedDevice)
                {
                    foundDevices.Add(typedDevice);
                }
            }

            return foundDevices;
        }
    }
}
