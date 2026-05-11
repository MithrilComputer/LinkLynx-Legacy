using LinkLynx.Core.CrestronWrappers;
using LinkLynx.Debuging.Abstractions.Logging;
using LinkLynx.Engine.Rooms.Contexts;
using LinkLynx.Engine.Zones;

namespace LinkLynx.Engine.Rooms
{
    /// <summary>
    /// The RoomObject class represents a room within a zone, containing properties and methods to manage its state, scripts, devices, and child rooms.
    /// </summary>
    public sealed class RoomObject : IDisposable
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
        /// A list of device contexts associated with this room. This can include any type of device, such as audio processors, lighting controllers, etc.
        /// </summary>
        public RoomAssetGroup AssetGroup { get; }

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
        /// The logger instance for logging messages.
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The constructor for the RoomObject class.
        /// </summary>
        public RoomObject(ushort roomId, string roomName, ZoneObject parentZone, ILogger logger, RoomObject parentRoom = null)
        {
            if (parentZone == null)
                throw new ArgumentNullException(nameof(parentZone));

            if (logger == null)
                throw new ArgumentNullException(nameof(logger));

            RoomID = roomId;
            RoomName = string.IsNullOrWhiteSpace(roomName) ? "Unnamed Room." : roomName;

            ParentZone = parentZone;
            ParentRoom = parentRoom;
            ScriptGroup = new RoomScriptGroup(logger, this);

            this.logger = logger;

            AssetGroup = new RoomAssetGroup(logger);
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

            if (childRooms.Contains(room))
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: Child Room already exists.");
                return this;
            }

            room.ParentRoom = this;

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

            if (!childRooms.Contains(room))
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: Child Room does not exist.");
                return this;
            }

            room.ParentRoom = null;

            childRooms.Remove(room);

            return this;
        }

        /// <summary>
        /// A read-only list of child rooms contained within this room.
        /// </summary>
        public IReadOnlyList<RoomObject> ChildRooms
        {
            get { return childRooms; }
        }

        /// <summary>
        /// A read-only list of touch panel devices associated with this room.
        /// </summary>
        public IReadOnlyList<TouchPanelDevice> TouchPanels
        {
            get { return touchPanels; }
        }

        /// <summary>
        /// Adds a <see cref="TouchPanelDevice"/> to this room.
        /// </summary>
        public TouchPanelDevice AddTouchPanel(TouchPanelDevice panel)
        {
            if (panel == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't add null Touch Panel Device");
                return null;
            }

            if (touchPanels.Contains(panel))
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: Touch Panel Device already exists in room.");
                return panel;
            }

            foreach (TouchPanelDevice existingPanel in touchPanels)
            {
                if (existingPanel.IPID == panel.IPID)
                {
                    logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: Touch Panel with IPID {panel.IPID} already exists in room.");
                    return existingPanel;
                }
            }

            touchPanels.Add(panel);

            return panel;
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
        public TouchPanelDevice GetTouchPanelByWrappedType<T>() where T : class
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
        /// <returns>All touch panel devices whose wrapped BasicTriList matches the given type.</returns>
        /// <remarks>Checks the BasicTriList stored inside the <see cref="TouchPanelDevice"/> for the type of Touch Panel, so it will always return a <see cref="TouchPanelDevice"/></remarks>
        public List<TouchPanelDevice> GetAllTouchPanelsByWrappedType<T>() where T : class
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
        public void RemoveTouchPanel(TouchPanelDevice panel)
        {
            if (panel == null)
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Error: Can't remove null Touch Panel Device");
                return;
            }

            if (!touchPanels.Contains(panel))
            {
                logger.Log($"[RoomObject, Name: {RoomName}, ID: {RoomID}] Warning: Touch Panel Device does not exist in room.");
                return;
            }

            touchPanels.Remove(panel);
        }

        /// <summary>
        /// Disposes of this room and all of its child rooms, touch panel devices, and associated resources.
        /// </summary>
        public void Dispose()
        {
            foreach (RoomObject child in childRooms)
            {
                child.Dispose();
            }

            /* TODO, figure out Touchpanel stuff
            foreach (TouchPanelDevice panel in touchPanels)
            {
                panel.Dispose();
            }
            */

            ScriptGroup.Dispose();
            AssetGroup.Dispose();

            touchPanels.Clear();
            childRooms.Clear();
        }
    }
}
