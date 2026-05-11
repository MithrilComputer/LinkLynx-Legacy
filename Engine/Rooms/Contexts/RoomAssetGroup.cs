using LinkLynx.Debuging.Abstractions.Logging;

namespace LinkLynx.Engine.Rooms.Contexts
{
    /// <summary>
    /// A collection of RoomAsset instances assigned to a specific RoomObject.
    /// </summary>
    public sealed class RoomAssetGroup : IDisposable
    {
        /// <summary>
        /// The assets assigned to the room.
        /// </summary>
        private readonly List<RoomAsset> assets = new List<RoomAsset>();

        /// <summary>
        /// Logger instance for logging purposes. :D
        /// </summary>
        private readonly ILogger logger;

        /// <summary>
        /// The RoomAssetGroup Constructor.
        /// </summary>
        public RoomAssetGroup(ILogger logger)
        {
            this.logger = logger;
        }

        /// <summary>
        /// Creates and adds a RoomAsset to the pool.
        /// </summary>
        public void CreateAsset(string name, ushort id, object instance)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to add RoomAsset with null or empty name.");
                return;
            }

            if (instance == null)
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to add RoomAsset with null instance.");
                return;
            }

            foreach (RoomAsset asset in assets)
            {
                if (asset.Name == name)
                {
                    logger.Log($"[RoomAssetGroup] Warning: Attempted to add RoomAsset with duplicate name '{name}'.");
                    return;
                }

                if (asset.Id == id)
                {
                    logger.Log($"[RoomAssetGroup] Warning: Attempted to add RoomAsset with duplicate id '{id}'.");
                    return;
                }

                if (ReferenceEquals(asset.Instance, instance))
                {
                    logger.Log($"[RoomAssetGroup] Warning: Attempted to add RoomAsset with instance that already exists in RoomAssetGroup.");
                    return;
                }
            }

            RoomAsset roomAsset = new RoomAsset(name, id, instance);

            assets.Add(roomAsset);
        }

        /// <summary>
        /// Removes a RoomAsset from the pool by asset reference.
        /// </summary>
        public void RemoveAsset(RoomAsset asset)
        {
            if (asset == null)
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to remove null RoomAsset from RoomAssetGroup.");
                return;
            }

            if (!assets.Contains(asset))
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to remove RoomAsset that does not exist in RoomAssetGroup.");
                return;
            }

            assets.Remove(asset);

            asset.Dispose();
        }

        /// <summary>
        /// Removes a RoomAsset from the pool by name.
        /// </summary>
        public void RemoveAsset(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to remove RoomAsset with null or empty name.");
                return;
            }

            RoomAsset asset = GetAsset(name);

            if (asset == null)
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to remove RoomAsset with name '{name}', but no asset was found.");
                return;
            }

            assets.Remove(asset);

            asset.Dispose();
        }

        /// <summary>
        /// Removes a RoomAsset from the pool by id.
        /// </summary>
        public void RemoveAsset(ushort id)
        {
            RoomAsset asset = GetAsset(id);

            if (asset == null)
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to remove RoomAsset with id '{id}', but no asset was found.");
                return;
            }

            assets.Remove(asset);

            asset.Dispose();
        }

        /// <summary>
        /// Gets the first RoomAsset with the given name; Returns null if none found.
        /// </summary>
        public RoomAsset GetAsset(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                logger.Log($"[RoomAssetGroup] Warning: Attempted to get RoomAsset with null or empty name.");
                return null;
            }

            foreach (RoomAsset asset in assets)
            {
                if (asset.Name == name)
                    return asset;
            }

            return null;
        }

        /// <summary>
        /// Gets the first RoomAsset with the given id; Returns null if none found.
        /// </summary>
        public RoomAsset GetAsset(ushort id)
        {
            foreach (RoomAsset asset in assets)
            {
                if (asset.Id == id)
                    return asset;
            }

            return null;
        }

        /// <summary>
        /// Gets the first typed asset instance from the pool given a type; Returns null if none found.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public T GetAsset<T>() where T : class
        {
            foreach (RoomAsset asset in assets)
            {
                if (asset.Instance is T typedAsset)
                    return typedAsset;
            }

            return null;
        }

        /// <summary>
        /// Gets all typed asset instances from the pool given a type; Returns empty list if none found.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public List<T> GetAssets<T>() where T : class
        {
            List<T> values = new List<T>();

            foreach (RoomAsset asset in assets)
            {
                if (asset.Instance is T typedAsset)
                    values.Add(typedAsset);
            }

            return values;
        }

        /// <summary>
        /// Gets a typed asset instance by name; Returns null if none found or if the asset is not the requested type.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public T GetAsset<T>(string name) where T : class
        {
            RoomAsset asset = GetAsset(name);

            if (asset == null)
                return null;

            if (asset.Instance is T typedAsset)
                return typedAsset;

            logger.Log($"[RoomAssetGroup] Warning: RoomAsset with name '{name}' exists, but is not of type '{typeof(T).Name}'.");

            return null;
        }

        /// <summary>
        /// Gets a typed asset instance by id; Returns null if none found or if the asset is not the requested type.
        /// </summary>
        /// <typeparam name="T">The type you're attempting to get.</typeparam>
        public T GetAsset<T>(ushort id) where T : class
        {
            RoomAsset asset = GetAsset(id);

            if (asset == null)
                return null;

            if (asset.Instance is T typedAsset)
                return typedAsset;

            logger.Log($"[RoomAssetGroup] Warning: RoomAsset with id '{id}' exists, but is not of type '{typeof(T).Name}'.");

            return null;
        }

        public void Dispose()
        {
            foreach (RoomAsset asset in assets)
            {
                asset.Dispose();
            }

            assets.Clear();
        }
    }
}