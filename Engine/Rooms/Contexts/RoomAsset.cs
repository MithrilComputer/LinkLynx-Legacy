namespace LinkLynx.Engine.Rooms.Contexts
{
    /// <summary>
    /// Represents an object, device, driver, service, or other asset assigned to a room.
    /// </summary>
    public sealed class RoomAsset : IDisposable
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
        /// The IDisposable instance of the stored object, if it implements IDisposable. This will be disposed when the RoomAsset is disposed.
        /// </summary>
        private readonly IDisposable disposableInstance;

        /// <summary>
        /// if the RoomAsset has been disposed. Used to prevent multiple disposals and to check if the asset is still valid.
        /// </summary>
        public bool IsDisposed { get; private set; } = false;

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

            if (instance is IDisposable disposable)
                disposableInstance = disposable;
        }

        /// <summary>
        /// Disposes the RoomAsset, disposing the stored instance if it implements IDisposable and marking the asset as disposed to prevent further use.
        /// </summary>
        public void Dispose()
        {
            if (IsDisposed)
                return;

            IsDisposed = true;

            disposableInstance?.Dispose();
        }
    }
}
