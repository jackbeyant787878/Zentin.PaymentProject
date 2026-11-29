using System.Collections.Concurrent;
using StackExchange.Redis;

namespace Zentin.Payment.Common.Utils
{
    public class RedisUtil
    {
        // Connection string
        private readonly string _connectionString;
        // Instance name
        private readonly string _instanceName;
        // Default database
        private readonly int _defaultDB;
        private readonly ConcurrentDictionary<string, ConnectionMultiplexer> _connections;
        public RedisUtil(string connectionString, string instanceName, int defaultDB = 0)
        {
            _connectionString = connectionString;
            _instanceName = instanceName;
            _defaultDB = defaultDB;
            _connections = new ConcurrentDictionary<string, ConnectionMultiplexer>();
        }

        /// <summary>
        /// Get the ConnectionMultiplexer
        /// </summary>
        /// <returns></returns>
        private ConnectionMultiplexer GetConnect()
        {
            return _connections.GetOrAdd(_instanceName, p => ConnectionMultiplexer.Connect(_connectionString));
        }

        public int GetDefaultDB()
        {
            return _defaultDB;
        }

        /// <summary>
        /// Get the database
        /// </summary>
        /// <param name="configName"></param>
        /// <param name="db">defaults to 0: the db configured in code takes priority, then the one in config</param>
        /// <returns></returns>
        public IDatabase GetDatabase()
        {
            return GetConnect().GetDatabase(_defaultDB);
        }

        public IServer GetServer(string configName = null, int endPointsIndex = 0)
        {
            var confOption = ConfigurationOptions.Parse(_connectionString);
            return GetConnect().GetServer(confOption.EndPoints[endPointsIndex]);
        }

        public ISubscriber GetSubscriber(string configName = null)
        {
            return GetConnect().GetSubscriber();
        }

        /// <summary>
        /// Get RedisKeys by a match pattern
        /// </summary>
        /// <param name="pattern">the match pattern</param>
        /// <returns></returns>
        public IEnumerable<RedisKey> GetRedisKeysByPattern(string pattern)
        {
            var multiplexer = GetConnect();
            var database = multiplexer.GetDatabase();
            foreach (var endPoint in multiplexer.GetEndPoints())
            {
                var _server = multiplexer.GetServer(endPoint);
                IEnumerable<RedisKey> keys = _server.Keys(database.Database, pattern);
                return keys;
            }
            multiplexer.Close();
            return null;
        }

        /// <summary>
        /// Asynchronous distributed lock
        /// </summary>
        /// <param name="lockKey">the lock name; must be unique</param>
        /// <param name="lockFunc">the task</param>
        /// <returns>bool</returns>
        public async Task<bool> LockTakeAsync(string lockKey, Func<Task> lockFunc)
        {
            var result = false;

            var database = GetDatabase();
            // The token identifies who owns the lock and is used to release it.
            RedisValue token = Environment.MachineName;
            // TimeSpan is the lock's validity period. Auto-released after 10 seconds to avoid deadlock.
            if (database.LockTake(lockKey, token, TimeSpan.FromSeconds(10)))
            {
                try
                {
                    await lockFunc();
                    result = true;
                }
                finally
                {
                    database.LockRelease(lockKey, token);// release the lock
                    Dispose();
                }
            }

            return result;
        }

        /// <summary>
        /// Distributed lock
        /// </summary>
        /// <param name="lockKey">the lock name; must be unique</param>
        /// <param name="action">the delegate</param>
        /// <returns>bool</returns>
        public bool LockTake(string lockKey, Action action)
        {
            var result = false;

            var database = GetDatabase();
            // The token identifies who owns the lock and is used to release it.
            RedisValue token = Environment.MachineName;
            // TimeSpan is the lock's validity period. Auto-released after 10 seconds to avoid deadlock.
            if (database.LockTake(lockKey, token, TimeSpan.FromSeconds(10)))
            {
                try
                {
                    action();
                    result = true;
                }
                finally
                {
                    database.LockRelease(lockKey, token);// release the lock
                    Dispose();
                }
            }

            return result;
        }

        public void Dispose()
        {
            if (_connections != null && !_connections.IsEmpty)
            {
                foreach (var item in _connections.Values)
                {
                    item.Close();
                }
            }
        }
    }
}
