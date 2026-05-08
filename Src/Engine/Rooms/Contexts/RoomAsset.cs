namespace LinkLynx.Implementations.Collections.Rooms.Contexts
{
    /// <summary>
    /// Represents an object, device, driver, service, or other asset assigned to a room.
    /// </summary>
    public sealed class RoomAsset
    {
        /// <summary>
        /// The readable name assigned to the asset.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// The numeric ID assigned to the asset.
        /// </summary>
        public ushort Id { get; private set; }

        /// <summary>
        /// The stored object instance.
        /// </summary>
        public object Instance { get; private set; }

        /// <summary>
        /// The real type of the stored object instance.
        /// </summary>
        public Type AssetType { get; private set; }

        /// <summary>
        /// Creates a new RoomAsset.
        /// </summary>
        public RoomAsset(string name, ushort id, object instance)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("[RoomAsset] Error: Attempted to create RoomAsset with null or empty name.", nameof(name));

            if (instance == null)
                throw new ArgumentNullException(nameof(instance), "[RoomAsset] Error: Attempted to create RoomAsset with null instance.");

            Name = name;
            Id = id;
            Instance = instance;
            AssetType = instance.GetType();
        }
    }
}
